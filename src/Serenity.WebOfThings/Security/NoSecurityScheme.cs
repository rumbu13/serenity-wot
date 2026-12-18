namespace Serenity.WebOfThings.Security;

public sealed record NoSecurityScheme : SecurityScheme
{
    public override string Scheme { get; init; } = "nosec";
}
