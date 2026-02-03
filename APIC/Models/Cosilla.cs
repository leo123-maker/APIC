using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace APIC.Models
{
    public class Cosilla
    {
         public string id { get; set; }          // lo genera la API
        public string nombre { get; set; }
        public bool activo { get; set; }
        public decimal precio { get; set; }
        public int codigo { get; set; }

        // Solo para la UI (selección con checkbox)
        public bool Seleccionado { get; set; }


    }
}
