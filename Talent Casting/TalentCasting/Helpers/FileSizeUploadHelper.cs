using TalentCasting.Core;
using TalentCasting.Shared.Models;

namespace TalentCasting.Helpers
{
    public class FileUploadHelper
    {
        private readonly AppDbContext _context;

        public FileUploadHelper(AppDbContext context)
        {
            _context = context;
        }

        public MasterFileTypeModels GetConfig(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return null;

            return _context.SysFileUploadConfig
                .AsEnumerable()
                .FirstOrDefault(x =>
                    string.Equals(x.TypeName, typeName, StringComparison.OrdinalIgnoreCase)
                );
        }

        public ConfigModels GetCount(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return _context.ConfigCount
                .AsEnumerable()
                .FirstOrDefault(x =>
                    string.Equals(x.UploadType, name, StringComparison.OrdinalIgnoreCase)
                );
        }

        public int GetCountFile(string name)
        {
            var count = GetCount(name);
            return count?.Count ?? 0;
        }

        public long GetMaxSize(string typeName)
        {
            var config = GetConfig(typeName);
            return config?.FileSize ?? 0;
        }


    }

}
