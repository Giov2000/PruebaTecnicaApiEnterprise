using Application.Common;
using Application.Enterprises.Create;
using Application.Enterprises.DTOs;
using Application.Enterprises.GetAll;
using Application.Enterprises.GetById;
using Application.Enterprises.GetByNit;
using Application.Enterprises.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class EnterprisesController : ControllerBase
{
    private readonly ISender _mediator;

    public EnterprisesController(ISender mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet("GetAll")]
    [SwaggerOperation(
        Summary = "Obtener empresas",
        Description = "Devuelve una lista con todas las empresas"
        )]
    [ProducesResponseType(typeof(ApiResponseDto<IReadOnlyList<EnterpriseResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponseDto<IReadOnlyList<EnterpriseResponseDto>>>> GetAll()
        => await _mediator.Send(new GetAllEnterprisesQuery());

    [HttpGet("GetById")]
    [SwaggerOperation(
        Summary = "Obtener empresa por id",
        Description = "Devuelve la empresa por id junto con la lista de codigos asociados a esta."
        )]
    public async Task<ActionResult<ApiResponseDto<EnterpriseWithCodesResponseDto>>> GetById(int id)
        => await _mediator.Send(new GetEnterpriseByIdQuery(id));

    [HttpPost("Create")]
    [SwaggerOperation(
        Summary = "Crear empresa",
        Description = "Recibe un dto con la informacion para crear una empresa"
        )]
    public async Task<ActionResult<ApiResponseDto<object>>> Create(CreateEnterpriseCommand command)
        => await _mediator.Send(command);

    [HttpPatch("Update")]
    [SwaggerOperation(
        Summary = "Actualizar empresa",
        Description = "Recibe un dto con el id y la informacion que se desea actualizar de la empresa"
        )]
    public async Task<ActionResult<ApiResponseDto<object>>> Update(UpdateEnterpriseCommand command)
        => await _mediator.Send(command);

    [HttpGet("GetByNit")]
    [SwaggerOperation(
        Summary = "Obtener empresa por Nit",
        Description = "Devuelve la empresa encontrada por el nit y la lista de los codigos asociados a esta."
        )]
    public async Task<ActionResult<ApiResponseDto<EnterpriseWithCodesResponseDto>>> GetByNit(long nit)
        => await _mediator.Send(new GetEnterpriseByNitQuery(nit));
}