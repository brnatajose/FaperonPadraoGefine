using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public interface IMetadataService
    {
        List<EntityInfo> GetAllEntities();
        List<PropertyInfo> GetEntityProperties(string entityName);
    }

    public class MetadataService : IMetadataService
    {
        private readonly DbContext _context;

        public MetadataService(DbContext context)
        {
            _context = context;
        }

        public List<EntityInfo> GetAllEntities()
        {
            return _context.Model.GetEntityTypes()
                .Select(et => new EntityInfo
                {
                    Name = et.ClrType.Name,
                    DisplayName = et.GetTableName() ?? et.ClrType.Name,
                    FullName = et.ClrType.FullName
                })
                .OrderBy(e => e.DisplayName)
                .ToList();
        }

        public List<PropertyInfo> GetEntityProperties(string entityName)
        {
            var entityType = _context.Model.GetEntityTypes()
                .FirstOrDefault(et => et.ClrType.Name == entityName || et.GetTableName() == entityName);

            if (entityType == null)
                throw new ArgumentException($"Entidade '{entityName}' não encontrada");

            return entityType.ClrType.GetProperties()
                .Where(p => !p.PropertyType.IsClass || p.PropertyType == typeof(string))
                .OrderBy(p => p.Name)
                .ToList();
        }
    }

    public class EntityInfo
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string FullName { get; set; }
    }
}