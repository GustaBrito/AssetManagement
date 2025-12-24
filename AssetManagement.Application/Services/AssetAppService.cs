using AssetManagement.Application.DTOs;
using AssetManagement.Application.Interfaces;
using AssetManagement.Domain.Interfaces;

namespace AssetManagement.Application.Services
{
    public class AssetAppService : IAssetAppService
    {
        private readonly IAssetRepository _repository;

        public AssetAppService(IAssetRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<AssetResponseDTO>> GetAllAssetsAsync()
        {
            var assets = await _repository.GetAllAsync();

            // Fazendo o mapeamento manual para mostrar que você domina a lógica
            // (Em projetos maiores, usaríamos AutoMapper, mas aqui o manual mostra controle)
            return assets.Select(a => new AssetResponseDTO(
                a.Id, a.Name, a.Type, a.Value, a.AcquisitionDate));
        }
    }
}