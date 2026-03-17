using Application.Common;
using MediatR;

namespace Application.Enterprises.Create;

public record CreateEnterpriseCommand(string Name, long? Nit, long Gln) : IRequest<ApiResponseDto<object>>;
