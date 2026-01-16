
namespace Application.Dtos
{
    public class CreateRegistroAnalisisDto
    {
        public DateTime fecha { get; set; }
        public int cod_proveedor { get; set; }
        public int cod_finca { get; set; }
        public int cod_variedad { get; set; }
        public string usuario { get; set; }
        public string clasificacion { get; set; }
        public string hora_muestro { get; set; }
        public int cod_punto_muestreo { get; set; }
        public decimal dt_toneledas { get; set; }
        public int dt_ticket { get; set; }
        public decimal s_peso_muestra { get; set; }
        public decimal s_normalidad_br { get; set; }
        public decimal s_ml_gastados { get; set; }
        public decimal j_cantidad_limones { get; set; }
        public decimal j_normalidad_naoh { get; set; }
        public decimal j_bx { get; set; }
        public decimal j_peso_muestra { get; set; }
        public decimal j_vol_gastado { get; set; }
        public decimal rj_peso_fruta { get; set; }
        public decimal rj_peso_jugo_pulpa { get; set; }
        public decimal rj_peso_jugo_filtrado { get; set; }
        public int t_cantidad_limones_total { get; set; }
        public int t_cantidad_limones_chico { get; set; }
        public int t_cantidad_limones_mediano { get; set; }
        public int t_cantidad_limones_grande { get; set; }
        public int c_cantidad_limones_manchado { get; set; }
        public int c_cantidad_limones_blando { get; set; }
        public int c_cantidad_limones_podrido { get; set; }
        public int c_cantidad_limones_anomalo { get; set; }
        public int c_cantidad_limones_ok { get; set; }
        public int c_promedio_espesor_cascara { get; set; }
        public string c_color { get; set; }
        public string c_silo { get; set; }
        public bool is_molida_dia { get; set; }
        public string? c_observaciones { get; set; }
    }
}
