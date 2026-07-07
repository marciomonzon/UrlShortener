using MediatR;

namespace Application.Commands;

public sealed record CreateShortUrlCommand(
    string OriginalUrl
) : IRequest<Guid>;