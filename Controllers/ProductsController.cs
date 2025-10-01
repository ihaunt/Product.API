using MinhaApi.Api.Data;
using MinhaApi.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MinhaApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{

    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        => await _db.Products.AsNoTracking().ToListAsync();


    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var entity = await _db.Products.FindAsync(id);
        return entity is null ? NotFound() : entity;
    }

    [HttpPost]
    public async Task<IActionResult>Create(Product input)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

         _db.Products.Add(input);
         await _db.SaveChangesAsync();


         return CreatedAtAction(
            nameof(GetById),
            new { id = input.Id },
            input
        );
    }


// rotes and actions






}