using Application.Common;
using Application.Enterprises.DTOs;
using MediatR;

namespace Application.Enterprises.GetAll;

public record GetAllEnterprisesQuery() : IRequest<ApiResponseDto<IReadOnlyList<EnterpriseResponseDto>>>;