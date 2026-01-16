namespace Domain.Entities
{
    public class PuntoMuestro
    {
        public int id { get; set; }
        public int? cod_punto_muestreo { get; set; }
        public string nombre { get; set; }
        public bool? activo { get; set; }
        public DateTime? fecha_carga { get; set; }
        public string usuario_carga { get; set; }
    }
}
