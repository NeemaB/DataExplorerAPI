namespace HealthCareAPI.Templates;

public static class ExceptionTemplates
{
    public const string PatientSearchInvalidInputTemplate = @"
    
    The provided query could not be translated to a valid database query. 
    Please provide a search query using information about the patient(s) of interest.
    ";
}