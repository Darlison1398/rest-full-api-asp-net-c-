using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EstudoAspNet.Models;

[ApiController]
[Route("loja/[controller]")]

public class LojaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LojaController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
    {
        return await _context.Clientes.ToListAsync();
    }
}
