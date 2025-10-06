namespace MiWebApi.Models
{
    public class Pedido
    {
        public int Nro { get; set; }
        public string Obs { get; set; }
        public Cliente DatosCliente { get; set; } = new Cliente(); // ← siempre inicializado
        public int Estado { get; set; }
        public Cadete CadeteAsignado { get; set; }

        // Constructor por defecto requerido por System.Text.Json
        public Pedido() { }

        // Constructor opcional para instanciación manual
        public Pedido(int nro, string obs, Cliente cliente, int estado)
        {
            Nro = nro;
            Obs = obs;
            DatosCliente = cliente ?? new Cliente(); // nunca null
            Estado = estado;
            CadeteAsignado = null;
        }
    
        //Metodo para cambiar de estado
        public void CambiarEstado(int nuevoEstado)
        {
            Estado = nuevoEstado;
        }

        //asignar cadete
        public void AsignarCadete(Cadete cadete)
        {
            CadeteAsignado = cadete;
        }
    }
}