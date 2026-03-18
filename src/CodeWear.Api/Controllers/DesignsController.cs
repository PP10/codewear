using MediatR;
using Microsoft.AspNetCore.Mvc;
using CodeWear.Application.Designs.Commands;
using CodeWear.Application.Designs.Queries;

namespace CodeWear.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DesignsController: ControllerBase
{
    private readonly IMediator _mediator;
    public DesignsController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateDesignCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetDesignsQuery());
        return Ok(result);
    }
}