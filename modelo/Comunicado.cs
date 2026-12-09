using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class Comunicado
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Tipo { get; set; }
        public string EventoRelacionado { get; set; }
        public string Descripcion { get; set; }
        public string Destinatario { get; set; }
        public string Estado { get; set; }
        public string FechaPublicacion { get; set; }
        public string FechaEnvio { get; set; }
    }
}
