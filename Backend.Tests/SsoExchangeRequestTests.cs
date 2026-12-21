using System.ComponentModel.DataAnnotations;
using Backend.DTOs;

namespace Backend.Tests;

public sealed class SsoExchangeRequestTests
{
    [Fact]
    public void CodeValidationWorksOnRecordProperty()
    {
        var validRequest = new SsoExchangeRequest { Code = "one-time-code" };
        var validResults = new List<ValidationResult>();

        Assert.True(Validator.TryValidateObject(
            validRequest,
            new ValidationContext(validRequest),
            validResults,
            validateAllProperties: true
        ));

        var invalidRequest = new SsoExchangeRequest
        {
            Code = new string('x', 129)
        };
        var invalidResults = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(
            invalidRequest,
            new ValidationContext(invalidRequest),
            invalidResults,
            validateAllProperties: true
        ));
    }

    [Fact]
    public void CodeIsRequired()
    {
        var request = new SsoExchangeRequest { Code = null! };
        var results = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true
        ));
    }
}
