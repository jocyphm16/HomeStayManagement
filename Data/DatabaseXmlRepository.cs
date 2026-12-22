using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Data
{
    public class DatabaseXmlRepository : IXmlRepository
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public DatabaseXmlRepository(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public IReadOnlyCollection<XElement> GetAllElements()
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return db.DataProtectionKeys
                .Select(k => k.Xml)
                .ToList()
                .Select(XElement.Parse)
                .ToList();
        }

        public void StoreElement(XElement element, string friendlyName)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.DataProtectionKeys.Add(new DataProtectionKey
            {
                FriendlyName = friendlyName,
                Xml = element.ToString(SaveOptions.DisableFormatting)
            });
            db.SaveChanges();
        }
    }
}
