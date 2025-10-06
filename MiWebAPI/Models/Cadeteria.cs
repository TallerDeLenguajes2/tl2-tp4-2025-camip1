using System.Data.SqlTypes;
using System.Text.Json.Serialization;

namespace MiWebApi.Models
{
    public class Cadeteria
    {
        public string NombreCadeteria { get; set; }
        public string TelefonoCadeteria { get; set; }
        public List<Cadete> ListaCadetes { get; set; } = new();
        public List<Pedido> ListaPedidos { get; set; } = new();

        public Cadeteria() // constructor por defecto
        {
            NombreCadeteria = "MiCadeteria";
            TelefonoCadeteria = "0000-0000";
            ListaCadetes = new List<Cadete>();
            ListaPedidos = new List<Pedido>();
        }

        public Cadeteria(string nombreCadeteria, string telefonoCadeteria) // constructor con parámetros
        {
            NombreCadeteria = nombreCadeteria;
            TelefonoCadeteria = telefonoCadeteria;
            ListaCadetes = new List<Cadete>();
            ListaPedidos = new List<Pedido>();
        }

        //METODOS

        public void AgregarListaCadetes(List<Cadete> cadetes)
        {
            if (cadetes != null)
            {
                ListaCadetes = cadetes;
            }
        }

        public void AgregarListaPedidos(List<Pedido> pedidos)
        {
            if (pedidos != null)
            {
                ListaPedidos = pedidos;
            }
        }
        public string MostrarDatosCadeteria()
        {
            return $"Datos Cadeteria:\nNombre: {NombreCadeteria} - Telefono: {TelefonoCadeteria}";
        }

        public void AltaPedido(Pedido nuevoPedido)
        {
            nuevoPedido.CadeteAsignado = null;
            // Pedido ultimo = null;
            // if (ListaPedidos.Count > 0)
            // {
            //     ultimo = ListaPedidos.Last();
            // }

            // int index = 1;
            // if (ultimo is not null)
            // {
            //     index = ultimo.Nro + 1;
            // }
            // nuevoPedido.Nro = index;

            //Otra forma
            var newId = ListaPedidos.Max(a => a.Nro) + 1;
            nuevoPedido.Nro = newId;

            ListaPedidos.Add(nuevoPedido);
        }

        public int CantidadPedidosEntregadosCadete(int id)
        {
            int cant = 0;
            foreach (Pedido pedido in ListaPedidos)
            {
                // Revisar que haya un cadete asignado
                if (pedido.CadeteAsignado != null && pedido.CadeteAsignado.Id == id && pedido.Estado == 1)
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

        public bool AsignarCadeteAPedido(int numPedido, int idCadete)
        {
            Cadete cadete = ListaCadetes.Find(c => c.Id == idCadete);
            Pedido pedidoAsignar = ListaPedidos.Find(p => p.Nro == numPedido);

            if (cadete != null && pedidoAsignar != null)
            {
                pedidoAsignar.AsignarCadete(cadete);
                return true;
            }
            return false;
        }

        public bool CambiarEstadoPedido(int numPedido, int nuevoEstado)
        {
            Pedido pedidoBuscado = ListaPedidos.Find(p => p.Nro == numPedido);
            if (pedidoBuscado != null)
            {
                pedidoBuscado.CambiarEstado(nuevoEstado);
                return true;
            }
            return false;
        }

        public void EliminarPedido(int idPedido)
        {
            Pedido pedidoBuscado = ListaPedidos.Find(p => p.Nro == idPedido);
            if (pedidoBuscado != null)
            {
                ListaPedidos.Remove(pedidoBuscado);
            }
        }

        public bool ReasignarPedido(int nroPedido, int idNuevoCadete)
        {
            Pedido pedidoReasignado = ListaPedidos.Find(p => p.Nro == nroPedido);
            Cadete nuevoCadete = ListaCadetes.Find(c => c.Id == idNuevoCadete);

            if (nuevoCadete != null && pedidoReasignado != null)
            {
                AsignarCadeteAPedido(pedidoReasignado.Nro, idNuevoCadete);
                return true;
            }
            return false;
        }
        public Informe GenerarInforme()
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
            int promedioEntregados;

            if (ListaCadetes.Count != 0)
                promedioEntregados = totalPedidosEntregados / ListaCadetes.Count;
            else
                promedioEntregados = 0;

            Informe informe = new Informe(totalPedidosEntregados, totalMonto, promedioEntregados);
            return informe;           
        }
    }
}