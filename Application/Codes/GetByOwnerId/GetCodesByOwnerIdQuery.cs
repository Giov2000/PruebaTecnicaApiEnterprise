using Application.Codes.DTOs;
using Application.Common;
using MediatR;

namespace Application.Codes.GetByOwnerId;

public record GetCodesByOwnerIdQuery(int OwnerId) : IRequest<ApiResponseDto<IReadOnlyList<CodeResponseDto>>>;