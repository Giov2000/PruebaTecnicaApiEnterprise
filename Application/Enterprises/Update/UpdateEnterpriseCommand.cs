using Application.Common;
using MediatR;

namespace Application.Enterprises.Update;

public record UpdateEnterpriseCommand(int Id, string? Name, long? Nit, long? Gln) : IRequest<ApiResponseDto<object>>;