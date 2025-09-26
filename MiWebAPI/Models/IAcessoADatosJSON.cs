using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MiWebApi.Models;

public class AccesoADatosJSON : IAccesoADatos
    {
        public Cadeteria CargaDatos(string rutaCadeteria, string rutaCadetes)
        {
            try
            {
                // Leer y deserializar cadetería
                string jsonCadeteria = File.ReadAllText(rutaCadeteria);
                Cadeteria cadeteria = JsonSerializer.Deserialize<Cadeteria>(jsonCadeteria);

                // Leer y deserializar cadetes
                string jsonCadetes = File.ReadAllText(rutaCadetes);
                List<Cadete> cadetes = JsonSerializer.Deserialize<List<Cadete>>(jsonCadetes);

                foreach (var c in cadetes)
                {
                    cadeteria.ListaCadetes.Add(c);
                }

                return cadeteria;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }