using Application.Common;
using MediatR;

namespace Application.Codes.Update;

public record UpdateCodeCommand(int Id, int? OwnerId, string? Name, string? Description) : IRequest<ApiResponseDto<object>>;