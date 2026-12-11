using System.Globalization;
using Aspenhealth.Application.Contract;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Domain.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.VisualBasic.FileIO;

namespace Aspenhealth.Application.Medical;

public class MedicalAppService : ITransientDependency
{
    private readonly IWebHostEnvironment _env;
    
    public MedicalAppService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public virtual async Task<List<DrugDto>> GetAllDrugs()
    {
        string fullPath = Path.Combine(_env.WebRootPath, "sg-clinic-drug-prices.csv");

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"CSV file not found at: {fullPath}");
        }

        var drugs = new List<DrugDto>();

        using var parser = new TextFieldParser(fullPath)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");

        if (!parser.EndOfData)
        {
            parser.ReadFields();
        }

        while (!parser.EndOfData)
        {
            string[]? fields = parser.ReadFields();
            if (fields == null || fields.Length < 20) continue;

            drugs.Add(new DrugDto
            {
                Id = int.Parse(fields[1].Trim()),
                Category = fields[2].Trim(),
                Medication = fields[3].Trim(),
                Subsidy = fields[5].Trim(),
                Unit = fields[7].Trim(),
                UnitPrice = decimal.Parse(fields[8].Trim(), CultureInfo.InvariantCulture),
                UsualDose = fields[16].Trim(),
                DaysSupply = int.Parse(fields[17].Trim()),
                Quantity = int.Parse(fields[18].Trim()),
                LineTotal = decimal.Parse(fields[19].Trim(), CultureInfo.InvariantCulture)
            });
        }

        return drugs;
    }

    public virtual async Task<List<VaccinationDto>> GetAllVaccinations()
    {
        string fullPath = Path.Combine(_env.WebRootPath, "vaccination.csv");

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"CSV file not found at: {fullPath}");
        }

        var vaccines = new List<VaccinationDto>();

        using var parser = new TextFieldParser(fullPath)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");

        if (!parser.EndOfData)
        {
            parser.ReadFields();
        }

        while (!parser.EndOfData)
        {
            var lineNumber = parser.LineNumber;
            string[]? fields = parser.ReadFields();

            if (fields == null || fields.Length < 12)
            {
                throw new InvalidDataException($"{fullPath} line {lineNumber}: expected 12 columns.");
            }

            vaccines.Add(new VaccinationDto
            {
                Id = int.Parse(fields[0].Trim(), CultureInfo.InvariantCulture),
                Name = fields[1].Trim(),
                EligibilityNote = fields[2].Trim(),
                HsgCap = Cap(fields[3]),
                PioneerCap = Cap(fields[4]),
                MerdekaBlueOrangeCap = Cap(fields[5]),
                GreenNonChasCap = Cap(fields[6]),
                ClinicCharge = decimal.Parse(fields[7].Trim(), CultureInfo.InvariantCulture),
                Gender = string.IsNullOrWhiteSpace(fields[8]) ? null : Enum.Parse<Gender>(fields[8].Trim()),
                FromAge = Age(fields[9]),
                ToAge = Age(fields[10]),
                NeedsConfirmation = fields[11].Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase)
            });
        }

        return vaccines;

        static int? Age(string field) =>
            string.IsNullOrWhiteSpace(field) ? null : int.Parse(field.Trim(), CultureInfo.InvariantCulture);

        static decimal? Cap(string field) =>
            field.Trim() == "N.A." ? null : decimal.Parse(field.Trim(), CultureInfo.InvariantCulture);
    }

    public virtual async Task<List<MedicalConditionDto>> GetAllMedicalCondition()
    {
        string fullPath = Path.Combine(_env.WebRootPath, "GPS_favourites.csv");

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"CSV file not found at: {fullPath}");
        }
        
        var concepts = new List<MedicalConditionDto>();

        using var parser = new TextFieldParser(fullPath)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");

        if (!parser.EndOfData)
        {
            parser.ReadFields();
        }

        while (!parser.EndOfData)
        {
            var lineNumber = parser.LineNumber;
            string[]? fields = parser.ReadFields();

            if (fields == null || fields.Length < 5)
            {
                throw new InvalidDataException($"{fullPath} line {lineNumber}: expected 5 columns.");
            }

            concepts.Add(new MedicalConditionDto
            {
                ConceptId = long.Parse(fields[0].Trim(), CultureInfo.InvariantCulture),
                FSN = fields[1].Trim(),
                USPreferredTerm = fields[2].Trim(),
                Type = fields[3].Trim(),
                IsCDMP = fields[4].Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase)
            });
        }

        return concepts;
    }
    
}





