using Microsoft.AspNetCore.Mvc;
using InventoryOrderSystem.Core.Models;
using InventoryOrderSystem.Core.Repositories;
using System.Threading.Tasks;
namespace InventoryOrderSystem.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase {
    private readonly IRepository<Product> _repository;
    public ProductsController(IRepository<Product> repository) {
        _repository = repository;
    }
    [HttpGet]
    public async Task<IActionResult> Get() {
        return Ok(await _repository.GetAllAsync());
    }
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Product product) {
        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();
        return Ok(product);
    }
}
