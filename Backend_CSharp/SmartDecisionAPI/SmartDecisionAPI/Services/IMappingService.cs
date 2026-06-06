namespace SmartDecisionAPI.Services
{
    public interface IMappingService
    {
        string GetTableName(string internalName);
        string GetColumnName(string internalName);
    }
}
