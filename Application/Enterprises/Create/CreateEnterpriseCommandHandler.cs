using Application.Common;
using Domain.Enterprises;
using Domain.Primitives;
using MediatR;
using System.Net;

namespace Application.Enterprises.Create;

internal sealed class CreateEnterpriseCommandHandler : IRequestHandler<CreateEnterpriseCommand, ApiResponseDto<object>>
{
    private readonly IEnterpriseRepository _enterpriseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEnterpriseCommandHandler(IEnterpriseRepository enterpriseRepository, IUnitOfWork unitOfWork)
    {
        _enterpriseRepository = enterpriseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<object>> Handle(CreateEnterpriseCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if(request.Nit != null)
            {
                var existingEnterprise = await _enterpriseRepository.GetByNitAsync((long)request.Nit);

                if(existingEnterprise != null)
                {
                    return new ApiResponseDto<object>(true, HttpStatusCode.BadRequest, "Ya existe una empresa con el nit suministrado", null);
                }
            }

            var enterprise = new Enterprise(request.Name, request.Nit, request.Gln);

            _enterpriseRepository.Add(enterprise);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ApiResponseDto<object>(true, HttpStatusCode.Created, "Se registro la empresa correctamente.", new {id = enterprise.Id});
        }
        catch (Exception)
        {
            return new ApiResponseDto<object>(false, HttpStatusCode.InternalServerError, "Ocurrió un error al procesar la solicitud.", null);
        }
    }
}