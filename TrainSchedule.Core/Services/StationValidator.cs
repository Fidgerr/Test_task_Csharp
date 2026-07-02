using System.Globalization;

namespace TrainSchedule.Core.Services;

public class ValidationResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }

    public static ValidationResult Valid() => new() { IsValid = true };
    public static ValidationResult Invalid(string message) => new() { IsValid = false, ErrorMessage = message };
}

public class StationValidator
{
    public ValidationResult ValidateStationName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ValidationResult.Invalid("Station name cannot be empty.");
        }

        return ValidationResult.Valid();
    }

    public ValidationResult ValidateDepartureTime(string? time)
    {
        if (string.IsNullOrWhiteSpace(time))
        {
            return ValidationResult.Invalid("Departure time cannot be empty.");
        }

        if (!DateTime.TryParseExact(time, "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _))
        {
            return ValidationResult.Invalid("Invalid time format. Expected HH:mm.");
        }

        return ValidationResult.Valid();
    }

    public ValidationResult ValidateTravelTime(string? travelTimeStr)
    {
        if (string.IsNullOrWhiteSpace(travelTimeStr))
        {
            return ValidationResult.Invalid("Travel time cannot be empty.");
        }

        if (!int.TryParse(travelTimeStr, out int travelTime))
        {
            return ValidationResult.Invalid("Travel time must be a valid integer.");
        }

        if (travelTime <= 0)
        {
            return ValidationResult.Invalid("Travel time must be a positive number.");
        }

        return ValidationResult.Valid();
    }

    public ValidationResult ValidateTravelTime(int? travelTime)
    {
        if (!travelTime.HasValue)
        {
            return ValidationResult.Invalid("Travel time cannot be null.");
        }

        if (travelTime.Value <= 0)
        {
            return ValidationResult.Invalid("Travel time must be a positive number.");
        }

        return ValidationResult.Valid();
    }
}
