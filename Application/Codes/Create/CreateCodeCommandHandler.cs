using Application.Codes.DTOs;
using Application.Common;
using Domain.Codes;
using Domain.Enterprises;
using Domain.Primitives;
using MediatR;
using System.Net;

namespace Application.Codes.Create;

internal sealed class CreateCodeCommandHandler : IRequestHandler<CreateCodeCommand, ApiResponseDto<object>>
{
    private readonly ICodeRepository _codeRepository;
    private readonly IEnterpriseRepository _enterpriseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCodeCommandHandler(ICodeRepository codeRepository, IEnterpriseRepository enterpriseRepository, IUnitOfWork unitOfWork)
    {
        _codeRepository = codeRepository;
        _enterpriseRepository = enterpriseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<object>> Handle(CreateCodeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var enterprise = await _enterpriseRepository.GetByIdAsync(request.OwnerId);

            if(enterprise == null)
            {
                return new ApiResponseDto<object>(false, HttpStatusCode.NotFound, "No existe la empresa a relacionar con el nuevo codigo", 0);
            }

            var code = new Code(request.OwnerId, request.Name, request.Description);

            _codeRepository.Add(code);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ApiResponseDto<object>(true, HttpStatusCode.Created, "Se registro el nuevo codigo correctamente", new {id = code.Id});
        }
        catch (Exception)
        {
            return new ApiResponseDto<object>(false, HttpStatusCode.InternalServerError, "Ocurrió un error al procesar la solicitud.", null);
        }
    }
}
