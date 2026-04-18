using Microsoft.EntityFrameworkCore;

public class TipoEmpleadoRepository : ITipoEmpleadoRepository
{
    private readonly AppDbContext _context;

    public TipoEmpleadoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TipoEmpleado>> GetAllAsync()
    {
        return await _context.TiposEmpleado.ToListAsync();
    }

    public async Task<TipoEmpleado?> GetByIdAsync(int id)
    {
        return await _context.TiposEmpleado
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddAsync(TipoEmpleado tipoEmpleado)
    {
        await _context.TiposEmpleado.AddAsync(tipoEmpleado);
    }

    public void Update(TipoEmpleado tipoEmpleado)
    {
        _context.TiposEmpleado.Update(tipoEmpleado);
    }

    public void Delete(TipoEmpleado tipoEmpleado)
    {
        _context.TiposEmpleado.Remove(tipoEmpleado);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}