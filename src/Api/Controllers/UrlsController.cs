using Application.Commands;
using Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/urls")]
public class UrlsController : ControllerBase
{
    private readonly IMediator _mediator;

    public UrlsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateShortUrlCommand command)
    {
        var id = await _mediator.Send(command);

        return Ok(id);
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> RedirectUrl(
    string code)
    {
        var url = await _mediator.Send(
            new GetByCodeQuery(code));

        if (url is null)
            return NotFound();

        return Ok(url);
    }
}