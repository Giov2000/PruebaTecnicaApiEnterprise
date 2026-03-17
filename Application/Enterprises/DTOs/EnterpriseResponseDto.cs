using Application.Codes.DTOs;

namespace Application.Enterprises.DTOs;

public record EnterpriseWithCodesResponseDto(
    int Id,
    string Name,
    long? Nit,
    long Gln,
    List<CodeResponseDto>? Codes
    );

public record EnterpriseResponseDto(
    int Id,
    string Name,
    long? Nit,
    long Gln
    );