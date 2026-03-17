using Application.Common;
using Application.Enterprises.DTOs;
using Domain.Enterprises;
using MediatR;
using System.Net;

namespace Application.Enterprises.GetByNit;

internal sealed class GetEnterpriseByNitQueryHandler : IRequestHandler<GetEnterpriseByNitQuery, ApiResponseDto<EnterpriseWithCodesResponseDto>>
{
    private readonly IEnterpriseRepository _enterpriseRepository;

    public GetEnterpriseByNitQueryHandler(IEnterpriseRepository enterpriseRepository)
    {
        _enterpriseRepository = enterpriseRepository;
    }

    public async Task<ApiResponseDto<EnterpriseWithCodesResponseDto>> Handle(GetEnterpriseByNitQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var enterprise = await _enterpriseRepository.GetByNitAsync(request.Nit);

            if(enterprise == null)
            {
                return new ApiResponseDto<EnterpriseWithCodesResponseDto>(false, HttpStatusCode.NotFound, "No se encontro la empresa con el nit suministrado.", null);
            }

            var enterpriseResponse = new EnterpriseWithCodesResponseDto(enterprise.Id, enterprise.Name, enterprise.Nit, enterprise.Gln, enterprise.Codes?.Select(c => new Codes.DTOs.CodeResponseDto(
                c.Id, c.OwnerId, c.Name, c.Description)).ToList());

            return new ApiResponseDto<EnterpriseWithCodesResponseDto>(true, HttpStatusCode.OK, string.Empty, enterpriseResponse);
        }
        catch (Exception)
        {
            return new ApiResponseDto<EnterpriseWithCodesResponseDto>(false, HttpStatusCode.InternalServerError, "Ocurrió un error al procesar la solicitud.", null);
        }
    }
}