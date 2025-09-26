namespace MiWebApi.Models
{
    public class Pedido
    {
        private int nro;
        private string obs;
        private Cliente cliente;
        private string estado;
        private Cadete cadeteAsignado;

        public Pedido(int nro, string obs, Cliente cliente, string estado)
        {
            this.nro = nro;
            this.obs = obs;
            this.cliente = cliente;
            this.estado = estado;
            cadeteAsignado = null;
        }

        //PROPIEDADES
        public int Numero { get => nro; }
        public string Observacion { get => obs; }
        public Cliente DatosCliente { get => cliente; }
        public string EstadoPedido { get => estado; }
        public Cadete CadeteAsignado { get => cadeteAsignado; }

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
        public void CambiarEstado(string nuevoEstado)
        {
            estado = nuevoEstado;
        }

        //asignar cadete
        public void AsignarCadete(Cadete cadete)
        {
            cadeteAsignado = cadete;
        }
    }

}