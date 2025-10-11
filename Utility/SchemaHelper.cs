using System.ComponentModel.DataAnnotations;
using System.Text;
using DataExplorerAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

public static class SchemaHelper
{
    public static string GetPatientSchema(DbContext dbContext)
    {
        var model = dbContext.GetService<IDesignTimeModel>().Model;
        var schemaBuilder = new StringBuilder();
        var patientEntity = model.FindEntityType(typeof(Patient)) ?? throw new InvalidOperationException("Patient entity type not found in the DbContext model.");

        schemaBuilder.AppendLine("Table: Patients");
        // Columns
        foreach (var property in patientEntity.GetProperties())
        {
            var columnName = property.GetColumnName();
            var columnType = property.GetColumnType() ?? property.ClrType.Name;
            var columnComment = property.GetComment();

            var commentString = columnComment != null ? $"({columnComment})" : string.Empty;
            schemaBuilder.AppendLine($"{columnName}: ({columnType}) {commentString}");
        }
        // Relationships
        foreach (var fk in patientEntity.GetForeignKeys())
        {
            schemaBuilder.AppendLine($"  FK: {fk.PrincipalEntityType.GetTableName()} via {string.Join(", ", fk.Properties.Select(p => p.Name))}");
        }
        return schemaBuilder.ToString();
    }
}