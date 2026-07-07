using FluentValidation;

namespace Application.Commands;

public sealed class CreateShortUrlValidator 
    : AbstractValidator<CreateShortUrlCommand>
{
    public CreateShortUrlValidator()
    {
        RuleFor(x => x.OriginalUrl)
            .NotEmpty()
            .WithMessage("A URL é obrigatória.");

        RuleFor(x => x.OriginalUrl)
            .Must(BeValidUrl)
            .WithMessage("URL inválida.");
    }

    private static bool BeValidUrl(string url)
    {
        return Uri.TryCreate(
            url,
            UriKind.Absolute,
            out var result)
            && (result.Scheme == Uri.UriSchemeHttp ||
                result.Scheme == Uri.UriSchemeHttps);
    }
}