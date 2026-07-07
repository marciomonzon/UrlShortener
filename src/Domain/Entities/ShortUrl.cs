namespace Domain.Entities;

public class ShortUrl
{
    public Guid Id { get; private set; }

    public string OriginalUrl { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }

    private ShortUrl() { } // EF Core

    public ShortUrl(string originalUrl, string code)
    {
        Id = Guid.NewGuid();
        OriginalUrl = originalUrl;
        Code = code;
        CreatedAt = DateTime.UtcNow;
    }
}