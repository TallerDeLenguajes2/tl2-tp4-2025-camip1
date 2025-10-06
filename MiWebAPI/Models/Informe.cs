namespace MiWebApi.Models
{
    public class Informe
    {
        public int TotalPedidosEntregados { get; set; }
        public float TotalMonto { get; set; }
        public int PromedioEntregados { get; set; }
     
        public Informe(int totalPedidosEntregados, float totalMonto, int promedioEntregados)
        {
            TotalPedidosEntregados = totalPedidosEntregados;
            TotalMonto = totalMonto;
            PromedioEntregados = promedioEntregados;
        }
    }
}