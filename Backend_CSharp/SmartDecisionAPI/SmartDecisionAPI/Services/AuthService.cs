using Dapper;
using Microsoft.Data.SqlClient;
using SmartDecisionAPI.Models;
using BCrypt.Net;

namespace SmartDecisionAPI.Services
{
    public class AuthService
    {
        private readonly IMappingService _mapping;
        private readonly string _conn;

        public AuthService(IMappingService mapping, IConfiguration config)
        {
            _mapping = mapping;
            _conn = config.GetConnectionString("DefaultConnection");
        }

        // دالة التحقق من كلمة المرور (Verify)
        public bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword)) return false;

            try
            {
                // تنظيف الهاش من أي مسافات مخفية قد تأتي من SQL (خاصة لو كان النوع nchar)
                string cleanHash = hashedPassword.Trim();

                // التحقق
                return BCrypt.Net.BCrypt.Verify(password, cleanHash);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"BCrypt Error: {ex.Message}");
                return false;
            }
        }

        // دالة لإنشاء هاش جديد (تستخدم عند إنشاء مستخدم جديد)
        public string HashPassword(string password)
        {
            // توليد هاش قوي مع ملح تلقائي
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        public async Task<User> GetUserWithPermissions(string username)
        {
            using var db = new SqlConnection(_conn);

            // جلب أسماء الجداول والأعمدة من الـ Mapping
            var userTable = _mapping.GetTableName("UsersTable");
            var userRolesTable = _mapping.GetTableName("UserRolesTable");
            var rolePermsTable = _mapping.GetTableName("RolePermissionsTable");
            var permsTable = _mapping.GetTableName("PermissionsTable");

            var colId = _mapping.GetColumnName("UserID");
            var colUser = _mapping.GetColumnName("Username");
            var colPass = _mapping.GetColumnName("PasswordHash");
            var colPermKey = "PermissionKey"; // هذا ثابت في جداولنا نحن

            var sql = $@"
        SELECT 
            u.{colId} as UserID, 
            u.{colUser} as Username, 
            u.{colPass} as PasswordHash, 
            p.{colPermKey}
        FROM {userTable} u
        LEFT JOIN {userRolesTable} ur ON u.{colId} = ur.UserID
        LEFT JOIN {rolePermsTable} rp ON ur.RoleID = rp.RoleID
        LEFT JOIN {permsTable} p ON rp.PermissionID = p.PermissionID
        WHERE u.{colUser} = @username";

            var userMap = new Dictionary<int, User>();

            await db.QueryAsync<User, string, User>(sql, (user, permission) => {
                if (!userMap.TryGetValue(user.UserID, out var currentUser))
                {
                    currentUser = user;
                    userMap.Add(currentUser.UserID, currentUser);
                }
                if (!string.IsNullOrEmpty(permission))
                    currentUser.Permissions.Add(permission);
                return currentUser;
            }, new { username }, splitOn: colPermKey);

            return userMap.Values.FirstOrDefault();
        }

        // البحث عن مستخدم في جدول العميل الأصلي
        public async Task<User> FindUserByEmail(string email)
        {
            using var db = new SqlConnection(_conn);
            var userTable = _mapping.GetTableName("UsersTable");
            var colEmail = "Email"; // تأكد من اسمه في الـ Mapping إذا كان مختلفاً
            var colId = _mapping.GetColumnName("UserID");
            var colUser = _mapping.GetColumnName("Username");

            var sql = $@"SELECT {colId} AS UserID, {colUser} AS Username, {colEmail} AS Email 
                 FROM {userTable} WHERE {colEmail} = @email";

            return await db.QueryFirstOrDefaultAsync<User>(sql, new { email });
        }

        // تعيين الدور (إدراج أو تحديث)
        public async Task<bool> AssignRoleToUser(int userId, int roleId)
        {
            using var db = new SqlConnection(_conn);
            var userRolesTable = _mapping.GetTableName("UserRolesTable");

            var sql = $@"
        IF EXISTS (SELECT 1 FROM {userRolesTable} WHERE UserID = @userId)
            UPDATE {userRolesTable} SET RoleID = @roleId WHERE UserID = @userId
        ELSE
            INSERT INTO {userRolesTable} (UserID, RoleID) VALUES (@userId, @roleId)";

            await db.ExecuteAsync(sql, new { userId, roleId });
            return true;
        }

        // سحب الصلاحيات (حذف السجل من جدول الربط)
        public async Task<bool> RevokeUserAccess(int userId)
        {
            using var db = new SqlConnection(_conn);
            var userRolesTable = _mapping.GetTableName("UserRolesTable");

            var sql = $"DELETE FROM {userRolesTable} WHERE UserID = @userId";
            await db.ExecuteAsync(sql, new { userId });
            return true;
        }
    }
}
