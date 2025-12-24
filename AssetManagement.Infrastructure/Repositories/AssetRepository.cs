using AssetManagement.Domain.Entities;
using AssetManagement.Domain.Interfaces;
using AssetManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Infrastructure.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly ApplicationDbContext _context;

        public AssetRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Asset?> GetByIdAsync(Guid id) => await _context.Assets.FindAsync(id);

        public async Task<IEnumerable<Asset>> GetAllAsync() => await _context.Assets.ToListAsync();

        public async Task AddAsync(Asset asset) => await _context.Assets.AddAsync(asset);

        public void Update(Asset asset) => _context.Assets.Update(asset);

        public void Delete(Asset asset) => _context.Assets.Remove(asset);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}