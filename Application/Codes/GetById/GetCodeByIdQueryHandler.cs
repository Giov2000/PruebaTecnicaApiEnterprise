using Application.Codes.DTOs;
using Application.Common;
using Application.Enterprises.DTOs;
using Domain.Codes;
using MediatR;
using System.Net;

namespace Application.Codes.GetById;

internal sealed class GetCodeByIdQueryHandler : IRequestHandler<GetCodeByIdQuery, ApiResponseDto<CodeWithEnterpriseResponseDto>>
{
	private readonly ICodeRepository _codeRepository;

    public GetCodeByIdQueryHandler(ICodeRepository codeRepository)
    {
        _codeRepository = codeRepository;
    }

    public async Task<ApiResponseDto<CodeWithEnterpriseResponseDto>> Handle(GetCodeByIdQuery request, CancellationToken cancellationToken)
    {
		try
		{
            var code = await _codeRepository.GetByIdAsync(request.Id);

            if(code == null)
            {
                return new ApiResponseDto<CodeWithEnterpriseResponseDto>(false, HttpStatusCode.NotFound, "No se encontro el codigo con el id suministrado", null);
            }

            var codeRes = new CodeWithEnterpriseResponseDto(code.Id, code.OwnerId, code.Name, code.Description, new EnterpriseResponseDto(
                code.Enterprise.Id, code.Enterprise.Name, code.Enterprise.Nit, code.Enterprise.Gln));

            return new ApiResponseDto<CodeWithEnterpriseResponseDto>(true, HttpStatusCode.OK, string.Empty, codeRes);
        }
        catch (Exception)
		{
            return new ApiResponseDto<CodeWithEnterpriseResponseDto>(false, HttpStatusCode.InternalServerError, "Ocurrió un error al procesar la solicitud.", null);
        }
    }
}