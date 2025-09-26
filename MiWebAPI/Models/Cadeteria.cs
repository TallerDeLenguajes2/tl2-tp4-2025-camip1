using System.Text.Json.Serialization;

namespace MiWebApi.Models
{
    public class Cadeteria
    {
        private string nombreCadeteria;
        private string telCadeteria;
        private List<Cadete> cadetes;
        private List<Pedido> pedidos;
        private string v1;
        private int v2;

        //CONSTRUCTOR
        [JsonConstructor]
        public Cadeteria(string NombreCadeteria, string TelefonoCadeteria)
        {
            nombreCadeteria = NombreCadeteria;
            telCadeteria = TelefonoCadeteria;
            cadetes = new List<Cadete>();
            pedidos = new List<Pedido>();
        }

        public Cadeteria(string v1, int v2)
        {
            this.v1 = v1;
            this.v2 = v2;
        }

        //PROPIEDADES
        public string NombreCadeteria { get => nombreCadeteria; }
        public string TelefonoCadeteria { get => telCadeteria; }
        public List<Cadete> ListaCadetes { get => cadetes; }
        public List<Pedido> ListaPedidos { get => pedidos; }

        //METODOS
        public string MostrarDatosCadeteria()
        {
            return $"Datos Cadeteria:\nNombre: {NombreCadeteria} - Telefono: {TelefonoCadeteria}";
        }

        public void AltaPedido(Pedido nuevoPedido)
        {
            ListaPedidos.Add(nuevoPedido);
        }

        public int CantidadPedidosEntregadosCadete(int id)
        {
            int cant = 0;
            foreach (Pedido pedido in ListaPedidos)
            {
                if (pedido.CadeteAsignado.Id == id && pedido.EstadoPedido == "Entregado")
                {
                    cant++;
                }
            }
            return cant;
        }
        public float JornalACobrar(int idCadete)
        {
            return 500 * CantidadPedidosEntregadosCadete(idCadete);
        }

        // public void AsignarCadeteAPedido(int numPedido, int idCadete)
        // {
        //     Cadete cadete = ListaCadetes.Find(c => c.Id == idCadete);
        //     Pedido pedidoAsignar = ListaPedidos.Find(p => p.Numero == numPedido);

        //     if (cadete != null && pedidoAsignar != null)
        //     {
        //         pedidoAsignar.AsignarCadete(cadete);
        //     }
        // }

        // public void CambiarEstadoPedido(int numPedido, string nuevoEstado)
        // {
        //     Pedido pedidoBuscado = ListaPedidos.Find(p => p.Numero == numPedido);

        //     pedidoBuscado?.CambiarEstado(nuevoEstado);
        // }

        public void EliminarPedido(int idPedido)
        {
            Pedido pedidoBuscado = ListaPedidos.Find(p => p.Numero == idPedido);
            if (pedidoBuscado != null)
            {
                ListaPedidos.Remove(pedidoBuscado);
            }
        }

        // public void ReasignarPedido(int nroPedido, int idNuevoCadete)
        // {
        //     Pedido pedidoReasignado = ListaPedidos.Find(p => p.Numero == nroPedido);
        //     if (pedidoReasignado == null)
        //     {
        //         return;
        //     }

        //     Cadete nuevoCadete = ListaCadetes.Find(c => c.Id == idNuevoCadete);
        //     if (nuevoCadete != null)
        //     {
        //         AsignarCadeteAPedido(pedidoReasignado.Numero, idNuevoCadete);
        //     }
        // }

        public string MostrarInforme()
        {
            int totalPedidosEntregados = 0;
            float totalMonto = 0;

            foreach (var cadete in ListaCadetes)
            {
                int cant = CantidadPedidosEntregadosCadete(cadete.Id);
                float monto = JornalACobrar(cadete.Id);
                totalPedidosEntregados += cant;
                totalMonto += monto;

            }
            float promedioEntregados;

            if (ListaCadetes.Count != 0)
                promedioEntregados = totalPedidosEntregados / ListaCadetes.Count;
            else
                promedioEntregados = 0;
                
            return $"\n--- INFORME DE FIN DE JORNADA ---\nTotal envíos: {totalPedidosEntregados}, Total ganado: ${totalMonto}\nPromedio de envíos por cadete: {promedioEntregados}";            
        }
    }
}