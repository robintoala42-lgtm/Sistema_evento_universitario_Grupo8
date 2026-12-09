using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class Evento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public string Lugar { get; set; }
        public string Fecha { get; set; }
        public string Hora { get; set; }
        public string Estado { get; set; }
    }
}
