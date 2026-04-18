public class TipoEmpleado
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public List<Empleado> Empleados { get; set; } = new();
}