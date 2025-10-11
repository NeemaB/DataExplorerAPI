using System;
using DataExplorerAPI.Templates;
using Microsoft.EntityFrameworkCore;

namespace DataExplorerAPI.Utility
{
    public static class TSQLHelper
    {
        static string[] forbidden = ["DROP", "DELETE", "TRUNCATE", "ALTER", "UPDATE", "INSERT", "EXEC", "MERGE"];

        /// <summary>
        /// Trims and validates a SQL query to ensure it does not contain forbidden operations.
        /// </summary>
        /// <param name="tSqlQuery">The SQL query string to be validated.</param>
        /// <param name="dbContext">The DbContext instance used to execute the SQL command.</param>
        /// <returns>A trimmed and validated SQL query string.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the SQL query contains forbidden operations or is not valid.
        /// </exception>
        /// <remarks>
        /// This method checks for the presence of forbidden SQL operations such as DROP, DELETE, 
        /// TRUNCATE, ALTER, UPDATE, INSERT, EXEC, and MERGE. If any of these operations are found, 
        /// an exception is thrown. The method also ensures that the query starts with SELECT and 
        /// trims any trailing semicolons before executing a parse-only command to validate the SQL syntax.
        /// </remarks>
        public static async Task<string> TrimAndValidate(string tSqlQuery, DbContext dbContext)
        {   
            Console.WriteLine("Original Query: " + tSqlQuery);
            if (forbidden.Any(word => tSqlQuery.Contains(word, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("The generated SQL query contains forbidden operations.");
            }
            if (tSqlQuery.Contains("ERROR", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(ExceptionTemplates.PatientSearchInvalidInputTemplate);
            }
            try
            {
                string trimmedQuery = tSqlQuery.Trim();
                if (!trimmedQuery.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                {
                    trimmedQuery = tSqlQuery[tSqlQuery.IndexOf("SELECT", StringComparison.OrdinalIgnoreCase)..];
                }

                trimmedQuery = trimmedQuery[..(trimmedQuery.LastIndexOf(';') + 1)];
                Console.WriteLine("trimmedQuery: " + trimmedQuery);
                await dbContext.Database.ExecuteSqlRawAsync($"SET PARSEONLY ON; {trimmedQuery} SET PARSEONLY OFF"); // Prevent extra result sets
                return trimmedQuery;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("The generated SQL query is not valid.", ex);
            } 
        }
    }
}