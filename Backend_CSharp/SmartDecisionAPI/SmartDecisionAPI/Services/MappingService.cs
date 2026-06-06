namespace SmartDecisionAPI.Services
{
    public class MappingService : IMappingService
    {
        private readonly IConfiguration _config;

        public MappingService(IConfiguration config)
        {
            _config = config;
        }

        public string GetTableName(string internalName)
            => _config[$"ExternalSystemMapping:Tables:{internalName}"];

        public string GetColumnName(string internalName)
            => _config[$"ExternalSystemMapping:Columns:{internalName}"];
    }
}
