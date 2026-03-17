using Application.Common;
using Application.Enterprises.DTOs;
using MediatR;

namespace Application.Enterprises.GetByNit;

public record GetEnterpriseByNitQuery(long Nit) : IRequest<ApiResponseDto<EnterpriseWithCodesResponseDto>>;