using AssetManagement.Application.DTOs;

namespace AssetManagement.Application.Interfaces
{
    public interface IAssetAppService
    {
        Task<IEnumerable<AssetResponseDTO>> GetAllAssetsAsync();
        // Aqui poderíamos ter métodos de Create, Update, etc.
    }
}