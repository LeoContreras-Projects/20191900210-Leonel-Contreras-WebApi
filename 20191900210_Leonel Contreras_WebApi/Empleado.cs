public class Empleado
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Identidad { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public DateTime FechaContratacion { get; set; }
    public bool Activo { get; set; } = true;

    public int TipoEmpleadoId { get; set; }
    public TipoEmpleado? TipoEmpleado { get; set; }
}