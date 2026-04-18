public interface ITipoEmpleadoRepository
{
    Task<List<TipoEmpleado>> GetAllAsync();
    Task<TipoEmpleado?> GetByIdAsync(int id);
    Task AddAsync(TipoEmpleado tipoEmpleado);
    void Update(TipoEmpleado tipoEmpleado);
    void Delete(TipoEmpleado tipoEmpleado);
    Task SaveChangesAsync();
}