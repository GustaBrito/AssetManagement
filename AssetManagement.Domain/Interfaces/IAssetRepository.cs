using AssetManagement.Domain.Entities;

namespace AssetManagement.Domain.Interfaces
{
    public interface IAssetRepository
    {
        // Métodos de leitura
        Task<Asset?> GetByIdAsync(Guid id);
        Task<IEnumerable<Asset>> GetAllAsync();

        // Métodos de escrita
        Task AddAsync(Asset asset);
        void Update(Asset asset);
        void Delete(Asset asset);

        // Unit of Work pattern: para salvar as mudanças no banco
        Task<int> SaveChangesAsync();
    }
}