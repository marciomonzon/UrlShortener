using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Commands;

public sealed class CreateShortUrlHandler
    : IRequestHandler<CreateShortUrlCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateShortUrlHandler(
        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(
        CreateShortUrlCommand request,
        CancellationToken cancellationToken)
    {
        var code = Guid.NewGuid()
            .ToString("N")
            .Substring(0, 6);

        var shortUrl = new ShortUrl(
            request.OriginalUrl,
            code);

        await _context.ShortUrls.AddAsync(
            shortUrl,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);

        return shortUrl.Id;
    }
}