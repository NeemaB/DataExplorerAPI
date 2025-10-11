namespace DataExplorerAPI.Templates;

public static class TSQLTemplates
{
    public const string LLMTSQLIntrepetationTemplate = @"
    
    You are an expert T-SQL developer. Given the following sample query and database schema, create a syntactically correct T-SQL query to run.
    Only produce SELECT queries and always fetch all columns from the Patients table. Terminate the SQL query with ';'. If there is no obvious way to translate
    the query into a T-SQL SELECT query, simply output 'ERROR':
    
    Schema: {0}

    Query: {1}
    ";
}