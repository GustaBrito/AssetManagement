namespace AssetManagement.Application.DTOs
{
    // Um registro simples (record) para retornar os dados de forma imutável
    public record AssetResponseDTO(
        Guid Id,
        string Name,
        string Type,
        decimal Value,
        DateTime AcquisitionDate);
}