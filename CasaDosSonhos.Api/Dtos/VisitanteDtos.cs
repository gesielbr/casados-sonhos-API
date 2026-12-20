using System.Text.Json.Serialization;

namespace CasaDosSonhos.Api.DTOs;

public sealed record VisitanteGeoDto(
    [property: JsonPropertyName("user_city")] string? UserCity,
    [property: JsonPropertyName("user_region")] string? UserRegion,
    [property: JsonPropertyName("user_country")] string? UserCountry);
