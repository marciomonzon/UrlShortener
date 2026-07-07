using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries
{
    public sealed class GetByCodeHandler
    : IRequestHandler<GetByCodeQuery, string?>
    {
        private readonly IApplicationDbContext _context;

        public GetByCodeHandler(
            IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string?> Handle(
            GetByCodeQuery request,
            CancellationToken cancellationToken)
        {
            var url = await _context.ShortUrls
                .Where(x => x.Code == request.Code)
                .Select(x => x.OriginalUrl)
                .FirstOrDefaultAsync(cancellationToken);

            return url;
        }
    }
}