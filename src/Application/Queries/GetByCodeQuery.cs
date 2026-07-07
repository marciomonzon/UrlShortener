using MediatR;

namespace Application.Queries
{
    public sealed record GetByCodeQuery(
       string Code
   ) : IRequest<string?>;
}