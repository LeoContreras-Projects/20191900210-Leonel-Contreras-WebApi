using Microsoft.EntityFrameworkCore;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly AppDbContext _context;

    public EmpleadoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Empleado>> GetAllAsync()
    {
        return await _context.Empleados
            .Include(e => e.TipoEmpleado)
            .ToListAsync();
    }

    public async Task<Empleado?> GetByIdAsync(int id)
    {
        return await _context.Empleados
            .Include(e => e.TipoEmpleado)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task AddAsync(Empleado empleado)
    {
        await _context.Empleados.AddAsync(empleado);
    }

    public void Update(Empleado empleado)
    {
        _context.Empleados.Update(empleado);
    }

    public void Delete(Empleado empleado)
    {
        // Inactivación lógica
        empleado.Activo = false;
        _context.Empleados.Update(empleado);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}