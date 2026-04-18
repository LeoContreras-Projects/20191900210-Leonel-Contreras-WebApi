using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmpleadoRepository
{
    Task<List<Empleado>> GetAllAsync();
    Task<Empleado?> GetByIdAsync(int id);
    Task AddAsync(Empleado empleado);
    void Update(Empleado empleado);
    void Delete(Empleado empleado);
    Task SaveChangesAsync();
}