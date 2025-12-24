using AssetManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetAppService _assetAppService;

        public AssetsController(IAssetAppService assetAppService)
        {
            _assetAppService = assetAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var assets = await _assetAppService.GetAllAssetsAsync();
            return Ok(assets);
        }
    }
}