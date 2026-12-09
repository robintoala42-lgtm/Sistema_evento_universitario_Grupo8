using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class InscripcionEstudiante
    {
        public int Id { get; set; }
        public string Evento { get; set; }
        public string Estudiante { get; set; }
        public string Modalidad { get; set; }
        public string Disponibilidad { get; set; }
    }
}
