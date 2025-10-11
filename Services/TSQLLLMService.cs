using System;
using DataExplorerAPI.Data;
using DataExplorerAPI.Templates;
using DataExplorerAPI.Utility;
using Microsoft.Extensions.Options;

namespace DataExplorerAPI.Services
{
    public class TSQLLLMService : LLMService
 
    {
        private readonly string _patientSchema;
        private readonly HealthDbContext _dbContext;

        private readonly int _maxRetryAttempts;
        public TSQLLLMService(IOptions<AppSettings> appSettings, HealthDbContext dbContext) : base(appSettings)
        {
            _patientSchema = SchemaHelper.GetPatientSchema(dbContext);
            _dbContext = dbContext;
            _maxRetryAttempts = appSettings.Value.MaxTSQLRetryAttempts;
            Console.WriteLine("Patient Schema: " + _patientSchema);
        }

        /// <summary>
        /// Asynchronously completes a chat query by interpreting it as a T-SQL command.
        /// </summary>
        /// <param name="query">The chat query to be interpreted.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result of the T-SQL interpretation.</returns>
        /// <remarks>
        /// This method formats the provided chat query into a T-SQL command using the patient schema,
        /// validates the command, and then calls the base class implementation to complete the chat.
        /// </remarks>
        public override async Task<string> CompleteChatAsync(string query, CancellationToken cancellationToken = default)
        {
            string llmQuery = string.Format(TSQLTemplates.LLMTSQLIntrepetationTemplate, _patientSchema, query);
            int attempt = 0;
            while (attempt < _maxRetryAttempts)
            {
                try
                {
                    string tSqlQuery = await base.CompleteChatAsync(llmQuery, cancellationToken);
                    return await TSQLHelper.TrimAndValidate(tSqlQuery, _dbContext);
                }
                catch (InvalidOperationException ex)
                {
                    attempt++;
                    if (attempt >= _maxRetryAttempts)
                    {
                        // Optionally log or handle the repeated failure here
                        throw;
                    }
                    // Optionally: modify llmQuery or add logic to improve next attempt
                }
            }
            throw new InvalidOperationException("Failed to generate a valid TSQL query after multiple attempts.");
        }
    }
}