using System.Text.Json.Serialization;

public record PushSubscribeDto(
    string Endpoint,
    string P256dh,
    string Auth)
{
    [JsonIgnore]
    public string? UserId { get; init; } = default!;
}