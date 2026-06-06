using System.Data;
using Microsoft.Data.SqlClient;
using Hangfire;
using SmartDecisionAPI.Services;
using Hangfire.SqlServer;
using SmartDecisionAPI.Controllers;

var builder = WebApplication.CreateBuilder(args);

// 1. إضافة الخدمات الأساسية
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. تأمين الـ CORS (تحديد المصادر الموثوقة فقط)
// قمنا بإلغاء AllowAnyOrigin واستبدالها بالرابط الفعلي لـ React لحمايتك من هجمات التصيد
builder.Services.AddCors(options =>
{
    options.AddPolicy("SecureReactPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:5173") // رابط مشروعك فقط
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // ضروري إذا كنت ستستخدم الكوكيز مستقبلاً
    });
});

// 3. جلب سلسلة الاتصال بأمان
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddHangfireServer();

// 4. تسجيل خدمات قاعدة البيانات والمنطق البرمجي
builder.Services.AddScoped<IDbConnection>((sp) => new SqlConnection(connectionString));
builder.Services.AddScoped<ForecastService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IMappingService, MappingService>();
builder.Services.AddScoped<AuthService>();

// 5. تأمين وحماية Hangfire
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString));

//builder.Services.AddHangfireServer();

builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true,
        // أضف هذا السطر لضمان إنشاء الجداول
        PrepareSchemaIfNecessary = true
    }));

var app = builder.Build();

app.UseHangfireDashboard();

// 4. هنا نقوم بجدولة المهمة الأسبوعية (بعد Build)
using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    // استبدل "AIOrchestratorController" بالخدمة المناسبة إذا كنت لا تستدعي الكنترولر مباشرة
    recurringJobManager.AddOrUpdate("Weekly_AI_Update",
        () => Console.WriteLine("AI Engine Heartbeat..."),
        Cron.Weekly);
}

// --- بداية خط أنابيب الحماية (Security Middleware Pipeline) ---

// 6. إضافة Security Headers (رؤوس الأمان العالمية)
// هذا الكود يحمي موقعك من Clickjacking و XSS وهجمات تخمين الملفات
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");

    // تعديل سياسة الـ CSP للسماح بـ Swagger وأدوات التطوير
    // أضفنا 'unsafe-inline' للسماح بالسكريبتات الداخلية و 'unsafe-eval'
    context.Response.Headers.Add("Content-Security-Policy",
        "default-src 'self'; " +
        "script-src 'self' 'unsafe-inline' 'unsafe-eval'; " + // السماح بـ Swagger scripts
        "style-src 'self' 'unsafe-inline'; " +              // السماح بـ Swagger styles
        "connect-src 'self' https://localhost:* wss://localhost:* http://localhost:*;"); // السماح بالاتصال بأدوات التطوير

    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Smart Decision API V1");
        c.DisplayOperationId(); // لإظهار المعرفات
    });
}

// 7. تفعيل الحماية والترتيب الصحيح للميدل وير
app.UseHttpsRedirection(); // إجبار جميع الاتصالات على التشفير (SSL)

app.UseRouting();

// تفعيل سياسة CORS المؤمنة التي عرفناها بالأعلى
app.UseCors("SecureReactPolicy");

app.UseAuthorization();

// 8. جدولة المهام (Hangfire)
// يفضل حماية لوحة التحكم بـ Authorization لاحقاً
// app.UseHangfireDashboard(); 

app.MapControllers();

//// إعداد المهمة المجدولة بشكل نظيف
//using (var scope = app.Services.CreateScope())
//{
//    var hangfire = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
//    hangfire.AddOrUpdate<ForecastService>("UpdateAI", service => service.RunAiEngine(), Cron.Daily);
//}

app.Run();