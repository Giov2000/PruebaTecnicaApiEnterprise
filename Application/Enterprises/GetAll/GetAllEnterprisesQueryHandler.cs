using Application.Common;
using Application.Enterprises.DTOs;
using Domain.Enterprises;
using MediatR;

namespace Application.Enterprises.GetAll;

internal sealed class GetAllEnterprisesQueryHandler : IRequestHandler<GetAllEnterprisesQuery, ApiResponseDto<IReadOnlyList<EnterpriseResponseDto>>>
{
    private readonly IEnterpriseRepository _enterpriseRepository;

    public GetAllEnterprisesQueryHandler(IEnterpriseRepository enterpriseRepository)
    {
        _enterpriseRepository = enterpriseRepository ?? throw new ArgumentNullException(nameof(enterpriseRepository));
    }

    public async Task<ApiResponseDto<IReadOnlyList<EnterpriseResponseDto>>> Handle(GetAllEnterprisesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<Enterprise> enterprises = await _enterpriseRepository.GetAll();

            var enterprisesResponse = enterprises.Select(enterprise => new EnterpriseResponseDto(enterprise.Id, enterprise.Name, enterprise.Nit, enterprise.Gln)).ToList();

            return new ApiResponseDto<IReadOnlyList<EnterpriseResponseDto>>(true, System.Net.HttpStatusCode.OK, string.Empty, enterprisesResponse);
        }
        catch (Exception ex)
        {
            return new ApiResponseDto<IReadOnlyList<EnterpriseResponseDto>>(false, System.Net.HttpStatusCode.InternalServerError, "Error interno del servidor", null);
        }
    }
}