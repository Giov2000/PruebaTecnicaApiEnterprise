using Application.Codes.DTOs;
using Application.Common;
using MediatR;

namespace Application.Codes.GetAll;

public record GetAllCodesQuery() : IRequest<ApiResponseDto<IReadOnlyList<CodeResponseDto>>>;