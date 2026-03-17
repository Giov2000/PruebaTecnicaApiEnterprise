using Application.Common;
using Application.Enterprises.DTOs;
using MediatR;

namespace Application.Enterprises.GetById;

public record GetEnterpriseByIdQuery(int Id) : IRequest<ApiResponseDto<EnterpriseWithCodesResponseDto>>;