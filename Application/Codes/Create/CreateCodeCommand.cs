using Application.Common;
using MediatR;

namespace Application.Codes.Create;

public record CreateCodeCommand(int OwnerId, string Name, string? Description) : IRequest<ApiResponseDto<object>>;