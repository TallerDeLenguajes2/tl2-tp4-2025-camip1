namespace MiWebApi.Models
{
    public class Cliente
    {
        //ATRIBUTOS O CAMPOS
        private string nombreCliente;
        private string direccion;
        private string telefonoCliente;
        private string datosReferenciaDireccion;

        public Cliente()
        {
        }

        //CONSTRUCTOR
        public Cliente(string nombre, string direccionCliente, string telefono, string referenciaDirec)
        {
            NombreCliente = nombre;
            Direccion = direccionCliente;
            TelefonoCliente = telefono;
            DatosReferenciaDireccion = referenciaDirec;
        }

        public string NombreCliente { get => nombreCliente; set => nombreCliente = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string TelefonoCliente { get => telefonoCliente; set => telefonoCliente = value; }
        public string DatosReferenciaDireccion { get => datosReferenciaDireccion; set => datosReferenciaDireccion = value; }

        //PROPIEDADES de solo lectura

    }

    
}