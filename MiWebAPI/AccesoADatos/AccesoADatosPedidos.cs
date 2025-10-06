using System.Text.Json;

namespace MiWebApi.Models
{
    public class AccesoADatosPedidos
    {
        private string rutaPedidos = "data/Pedidos.json";
        public List<Pedido> Obtener()
        {
            if (!File.Exists(rutaPedidos))
                return new List<Pedido>();

            string json = File.ReadAllText(rutaPedidos);
            return JsonSerializer.Deserialize<List<Pedido>>(json) ?? new List<Pedido>();
        }

        public void Guardar(List<Pedido> pedidos)
        {
            string json = JsonSerializer.Serialize(pedidos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaPedidos, json);
        }
    }
}