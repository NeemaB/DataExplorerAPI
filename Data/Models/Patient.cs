using System.ComponentModel.DataAnnotations;

namespace DataExplorerAPI.Models;

public partial class Patient
{
    public string Id { get; set; } = null!;

    public DateOnly Birthdate { get; set; }

    public DateOnly? Deathdate { get; set; }

    public string Ssn { get; set; } = null!;

    public string? Drivers { get; set; }

    public string? Passport { get; set; }

    public string? Prefix { get; set; }

    public string First { get; set; } = null!;

    public string Last { get; set; } = null!;

    public string? Suffix { get; set; }

    public string? Maiden { get; set; }

    [AllowedValues("M / S / N/A")]
    public string? Marital { get; set; }

    public string Race { get; set; } = null!;

    public string Ethnicity { get; set; } = null!;

    [AllowedValues("M / F")]
    public string Gender { get; set; } = null!;

    public string Birthplace { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string County { get; set; } = null!;

    public short? Zip { get; set; }

    public double Lat { get; set; }

    public double Lon { get; set; }

    public double HealthcareExpenses { get; set; }

    public double HealthcareCoverage { get; set; }
}
