using Application.Common;
using Domain.Codes;
using Domain.Enterprises;
using Domain.Primitives;
using MediatR;
using System.Net;

namespace Application.Codes.Update;

internal sealed class UpdateCodeCommandHandler : IRequestHandler<UpdateCodeCommand, ApiResponseDto<object>>
{
    private readonly ICodeRepository _codeRepository;
    private readonly IEnterpriseRepository _enterpriseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCodeCommandHandler(ICodeRepository codeRepository, IEnterpriseRepository enterpriseRepository, IUnitOfWork unitOfWork)
    {
        _codeRepository = codeRepository;
        _enterpriseRepository = enterpriseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<object>> Handle(UpdateCodeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if(!request.OwnerId.HasValue && request.Name == null && request.Description == null)
            {
                return new ApiResponseDto<object>(false, HttpStatusCode.BadRequest, "No hay ningun valor a actualizar", null);
            }

            if (request.OwnerId.HasValue)
            {
                var enterprise = await _enterpriseRepository.GetByIdAsync((int)request.OwnerId);

                if(enterprise == null)
                {
                    return new ApiResponseDto<object>(false, HttpStatusCode.NotFound, "No se encontro la empresa a relacionar con el code", null);
                }
            }

            var code = await _codeRepository.GetByIdAsync(request.Id);

            if(code == null)
            {
                return new ApiResponseDto<object>(false, HttpStatusCode.NotFound, "No se encontro el codigo a actualizar", null);
            }

            code.UpdateCode(request.OwnerId, request.Name, request.Description);

            _codeRepository.Update(code);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ApiResponseDto<object>(true, HttpStatusCode.OK, "Se actualizo el codigo correctamente", null);
        }
        catch (Exception)
        {
            return new ApiResponseDto<object>(false, HttpStatusCode.InternalServerError, "Ocurrió un error al procesar la solicitud.", null);
        }
    }
}