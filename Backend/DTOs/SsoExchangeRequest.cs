using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

/// <summary>Contains the short-lived code used to complete Portfolio Hub SSO.</summary>
public sealed record SsoExchangeRequest(
    [property: Required] string Code
);
