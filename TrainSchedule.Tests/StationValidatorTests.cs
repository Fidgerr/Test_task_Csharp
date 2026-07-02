using TrainSchedule.Core.Services;

namespace TrainSchedule.Tests;

public class StationValidatorTests
{
    private readonly StationValidator _validator = new();

    #region ValidateStationName

    [Fact]
    public void ValidateStationName_Null_ReturnsInvalid()
    {
        var result = _validator.ValidateStationName(null);

        Assert.False(result.IsValid);
        Assert.Equal("Station name cannot be empty.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateStationName_Empty_ReturnsInvalid()
    {
        var result = _validator.ValidateStationName("");

        Assert.False(result.IsValid);
        Assert.Equal("Station name cannot be empty.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateStationName_WhitespaceOnly_ReturnsInvalid()
    {
        var result = _validator.ValidateStationName("   ");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateStationName_ValidName_ReturnsValid()
    {
        var result = _validator.ValidateStationName("Moscow");

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void ValidateStationName_CyrillicName_ReturnsValid()
    {
        var result = _validator.ValidateStationName("Москва");

        Assert.True(result.IsValid);
    }

    [Fact]
    public void ValidateStationName_NameWithSpaces_ReturnsValid()
    {
        var result = _validator.ValidateStationName("Saint Petersburg");

        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidateDepartureTime (string)

    [Fact]
    public void ValidateDepartureTime_Null_ReturnsInvalid()
    {
        var result = _validator.ValidateDepartureTime(null);

        Assert.False(result.IsValid);
        Assert.Equal("Departure time cannot be empty.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateDepartureTime_Empty_ReturnsInvalid()
    {
        var result = _validator.ValidateDepartureTime("");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateDepartureTime_InvalidFormat_ReturnsInvalid()
    {
        var result = _validator.ValidateDepartureTime("abc");

        Assert.False(result.IsValid);
        Assert.Equal("Invalid time format. Expected HH:mm.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateDepartureTime_InvalidHour_ReturnsInvalid()
    {
        var result = _validator.ValidateDepartureTime("25:00");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateDepartureTime_InvalidMinute_ReturnsInvalid()
    {
        var result = _validator.ValidateDepartureTime("12:61");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateDepartureTime_SingleDigitHour_ReturnsInvalid()
    {
        var result = _validator.ValidateDepartureTime("8:00");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateDepartureTime_ValidTime_ReturnsValid()
    {
        var result = _validator.ValidateDepartureTime("08:30");

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void ValidateDepartureTime_Midnight_ReturnsValid()
    {
        var result = _validator.ValidateDepartureTime("00:00");

        Assert.True(result.IsValid);
    }

    [Fact]
    public void ValidateDepartureTime_EndOfDay_ReturnsValid()
    {
        var result = _validator.ValidateDepartureTime("23:59");

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("12:00 PM")]
    [InlineData("12.00")]
    [InlineData("12-00")]
    [InlineData("1200")]
    public void ValidateDepartureTime_WrongFormats_ReturnsInvalid(string time)
    {
        var result = _validator.ValidateDepartureTime(time);

        Assert.False(result.IsValid);
    }

    #endregion

    #region ValidateTravelTime (string)

    [Fact]
    public void ValidateTravelTime_String_Null_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime((string?)null);

        Assert.False(result.IsValid);
        Assert.Equal("Travel time cannot be empty.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateTravelTime_String_Empty_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime("");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateTravelTime_String_NonNumeric_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime("abc");

        Assert.False(result.IsValid);
        Assert.Equal("Travel time must be a valid integer.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateTravelTime_String_Zero_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime("0");

        Assert.False(result.IsValid);
        Assert.Equal("Travel time must be a positive number.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateTravelTime_String_Negative_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime("-10");

        Assert.False(result.IsValid);
        Assert.Equal("Travel time must be a positive number.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateTravelTime_String_Decimal_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime("30.5");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateTravelTime_String_ValidPositive_ReturnsValid()
    {
        var result = _validator.ValidateTravelTime("60");

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void ValidateTravelTime_String_LargeValue_ReturnsValid()
    {
        var result = _validator.ValidateTravelTime("1440");

        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidateTravelTime (int?)

    [Fact]
    public void ValidateTravelTime_Int_Null_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime((int?)null);

        Assert.False(result.IsValid);
        Assert.Equal("Travel time cannot be null.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateTravelTime_Int_Zero_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime((int?)0);

        Assert.False(result.IsValid);
        Assert.Equal("Travel time must be a positive number.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateTravelTime_Int_Negative_ReturnsInvalid()
    {
        var result = _validator.ValidateTravelTime((int?)-5);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateTravelTime_Int_ValidPositive_ReturnsValid()
    {
        var result = _validator.ValidateTravelTime((int?)60);

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }

    #endregion
}
