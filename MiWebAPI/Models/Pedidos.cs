namespace MiWebApi.Models
{
    public class Pedido
    {
        private int nro;
        private string obs;
        private Cliente cliente;
        private int estado;
        private Cadete cadeteAsignado;

        public Pedido(int nro, string obs, Cliente cliente, int estado)
        {
            this.Nro = nro;
            this.Obs = obs;
            this.DatosCliente = cliente;
            this.Estado = estado;
            CadeteAsignado = null;
        }

        public Pedido()
        {
        }

        //PROPIEDADES

        public int Nro { get => nro; set => nro = value; }
        public string Obs { get => obs; set => obs = value; }
        public Cliente DatosCliente { get => cliente; set => cliente = value; }
        public int Estado { get => estado; set => estado = value; }
        public Cadete CadeteAsignado { get => cadeteAsignado; set => cadeteAsignado = value; }

        //METODOS
        public string VerDireccionCliente()
        {
            return $"Direccion del cliente: {DatosCliente.Direccion} - Referencia: {DatosCliente.DatosReferenciaDireccion}";
        }
        public string VerDatosCliente()
        {
            return $"Cliente: {DatosCliente.NombreCliente} - Tel: {DatosCliente.TelefonoCliente} - Dirección: {DatosCliente.Direccion}";
        }

        // public string MostrarDatosPedido()  //agregado
        // {
        //     return $"Pedido #{Numero} - Observación: {Observacion} - Estado: {EstadoPedido} - {VerDireccionCliente()}";
        // }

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