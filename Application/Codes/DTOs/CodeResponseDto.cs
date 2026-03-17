using Application.Enterprises.DTOs;

namespace Application.Codes.DTOs;

public record CodeResponseDto(
    int Id,
    int OwnerId,
    string Name,
    string? Description
    );

public record CodeWithEnterpriseResponseDto(
    int Id,
    int OwnerId,
    string Name,
    string? Description,
    EnterpriseResponseDto Enterprise
    );