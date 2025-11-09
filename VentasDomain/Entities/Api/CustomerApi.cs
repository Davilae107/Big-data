namespace VentasDomain.Entities.Api
{
    public class CustomerApi
    {
        public int ID_Cliente { get; set; }
        public string Codigo_Cliente { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public DateTime Fecha_Registro { get; set; }
        public int ID_Fuente { get; set; }
    }
}
