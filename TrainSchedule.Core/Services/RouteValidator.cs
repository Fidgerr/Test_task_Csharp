using TrainSchedule.Core.Models;

namespace TrainSchedule.Core.Services;

public class RouteValidator
{
    public ValidationResult ValidateRouteName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ValidationResult.Invalid("Route name cannot be empty.");
        }

        return ValidationResult.Valid();
    }

    public ValidationResult ValidateRouteForSave(string? routeName, List<StationData> stations)
    {
        var nameResult = ValidateRouteName(routeName);
        if (!nameResult.IsValid)
        {
            return nameResult;
        }

        if (stations == null || stations.Count < 2)
        {
            return ValidationResult.Invalid("A route must have at least 2 stations.");
        }

        return ValidationResult.Valid();
    }
}
