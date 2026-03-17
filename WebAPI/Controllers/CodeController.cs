using Application.Codes.Create;
using Application.Codes.DTOs;
using Application.Codes.GetAll;
using Application.Codes.GetById;
using Application.Codes.GetByOwnerId;
using Application.Codes.Update;
using Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]

public class CodeController : ControllerBase
{
    private readonly ISender _mediator;

    public CodeController(ISender mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet("GetById")]
    [SwaggerOperation(
        Summary = "Obtener codigo por id",
        Description = "Devuelve el codigo encontrado por id junto con la empresa relacionada"
        )]
    public async Task<ActionResult<ApiResponseDto<CodeWithEnterpriseResponseDto>>> GetById(int id)
        => await _mediator.Send(new GetCodeByIdQuery(id));

    [HttpGet("GetAll")]
    [SwaggerOperation(
        Summary = "Obtener codigos",
        Description = "Devuelve una lista con todos los codigos"
        )]
    public async Task<ActionResult<ApiResponseDto<IReadOnlyList<CodeResponseDto>>>> GetAll()
        => await _mediator.Send(new GetAllCodesQuery());

    [HttpGet("GetByOwnerId")]
    [SwaggerOperation(
        Summary = "Obtener codigos por id de empresa",
        Description = "Devuelve una lista con todos los codigos por id de empresa"
        )]
    public async Task<ActionResult<ApiResponseDto<IReadOnlyList<CodeResponseDto>>>> GetByOwnerId(int ownerId)
        => await _mediator.Send(new GetCodesByOwnerIdQuery(ownerId));

    [HttpPost("Create")]
    [SwaggerOperation(
        Summary = "Crear codigo",
        Description = "Recibe un dto con la informacion necesaria para crear un nuevo codigo"
        )]
    public async Task<ActionResult<ApiResponseDto<object>>> Create(CreateCodeCommand command)
        => await _mediator.Send(command);

    [HttpPatch("Update")]
    [SwaggerOperation(
        Summary = "Actualizar codigo",
        Description = "Recibe un dto con el id y la informacion del codigo que se desea actualizar"
        )]
    public async Task<ActionResult<ApiResponseDto<object>>> Update(UpdateCodeCommand command)
        => await _mediator.Send(command);
}