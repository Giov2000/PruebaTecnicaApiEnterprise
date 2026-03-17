using Application.Codes.DTOs;
using Application.Common;
using MediatR;

namespace Application.Codes.GetById;

public record GetCodeByIdQuery(int Id) : IRequest<ApiResponseDto<CodeWithEnterpriseResponseDto>>;