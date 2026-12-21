using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

/// <summary>Contains the short-lived code used to complete Portfolio Hub SSO.</summary>
public sealed record SsoExchangeRequest
{
    [Required, MaxLength(128)]
    public required string Code { get; init; }
}
