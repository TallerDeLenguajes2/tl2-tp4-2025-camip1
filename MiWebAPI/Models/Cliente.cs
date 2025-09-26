namespace MiWebApi.Models
{
    public class Cliente
    {
        //ATRIBUTOS O CAMPOS
        private string nombreCliente;
        private string direccion;
        private string telefonoCliente;
        private string datosReferenciaDireccion;

        //CONSTRUCTOR
        public Cliente(string nombre, string direccionCliente, string telefono, string referenciaDirec)
        {
            nombreCliente = nombre;
            direccion = direccionCliente;
            telefonoCliente = telefono;
            datosReferenciaDireccion = referenciaDirec;
        }

        //PROPIEDADES de solo lectura
        public string NombreCliente { get => nombreCliente; }
        public string Direccion { get => direccion; }
        public string TelefonoCliente { get => telefonoCliente; }
        public string DatosReferenciaDireccion { get => datosReferenciaDireccion; }
    }

    
}