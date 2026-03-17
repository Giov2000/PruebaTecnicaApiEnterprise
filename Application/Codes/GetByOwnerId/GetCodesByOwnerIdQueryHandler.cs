using Application.Codes.DTOs;
using Application.Common;
using Domain.Codes;
using MediatR;
using System.Net;

namespace Application.Codes.GetByOwnerId;

internal sealed class GetCodesByOwnerIdQueryHandler : IRequestHandler<GetCodesByOwnerIdQuery, ApiResponseDto<IReadOnlyList<CodeResponseDto>>>
{
    private readonly ICodeRepository _codeRepository;

    public GetCodesByOwnerIdQueryHandler(ICodeRepository codeRepository)
    {
        _codeRepository = codeRepository;
    }

    public async Task<ApiResponseDto<IReadOnlyList<CodeResponseDto>>> Handle(GetCodesByOwnerIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var codes = await _codeRepository.GetAllByOwnerId(request.OwnerId);

            var codesResponse = codes.Select(c => new CodeResponseDto(c.Id, c.OwnerId, c.Name, c.Description)).ToList();

            return new ApiResponseDto<IReadOnlyList<CodeResponseDto>>(true, HttpStatusCode.OK, string.Empty, codesResponse);
        }
        catch (Exception)
        {
            return new ApiResponseDto<IReadOnlyList<CodeResponseDto>>(false, HttpStatusCode.InternalServerError, "Ocurrió un error al procesar la solicitud.", null);
        }
    }
}