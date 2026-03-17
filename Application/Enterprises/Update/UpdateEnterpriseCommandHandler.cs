using Application.Common;
using Domain.Enterprises;
using Domain.Primitives;
using MediatR;
using System.Net;

namespace Application.Enterprises.Update;

internal sealed class UpdateEnterpriseCommandHandler : IRequestHandler<UpdateEnterpriseCommand, ApiResponseDto<object>>
{
    private readonly IEnterpriseRepository _enterpriseRepository;
    private readonly IUnitOfWork _unitOfWork;
    public UpdateEnterpriseCommandHandler(IEnterpriseRepository enterpriseRepository, IUnitOfWork unitOfWork)
    {
        _enterpriseRepository = enterpriseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<object>> Handle(UpdateEnterpriseCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if(request.Name == null && request.Nit == null && request.Gln == null)
            {
                return new ApiResponseDto<object>(true, HttpStatusCode.BadRequest, "No hay ningun valor a actualizar", null);
            }

            var enterprise = await _enterpriseRepository.GetByIdAsync(request.Id);

            if(enterprise == null)
            {
                return new ApiResponseDto<object>(false, HttpStatusCode.NotFound, "No se encontro la empresa a actualizar", null);
            }

            if (request.Nit != null)
            {
                var existingEnterprise = await _enterpriseRepository.GetByNitAsync((long)request.Nit);

                if (existingEnterprise != null)
                {
                    return new ApiResponseDto<object>(true, HttpStatusCode.BadRequest, "Ya existe una empresa con el nit suministrado", null);
                }
            }

            enterprise.UpdateEnterprise(request.Name, request.Nit, request.Gln);

            _enterpriseRepository.Update(enterprise);

            await _unitOfWork.SaveChangesAsync();

            return new ApiResponseDto<object>(true, HttpStatusCode.OK, "Se actualizo la empresa correctamente", null);
        }
        catch (Exception)
        {
            return new ApiResponseDto<object>(false, HttpStatusCode.InternalServerError, "Ocurrió un error al procesar la solicitud.", null);
        }
    }
}
