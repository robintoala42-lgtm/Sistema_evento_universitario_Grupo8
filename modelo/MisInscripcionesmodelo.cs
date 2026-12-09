using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class MisInscripcionesModelo
    {
        private static List<InscripcionEstudiante> listaInscripciones =
            new List<InscripcionEstudiante>()
            {
                new InscripcionEstudiante
                {
                    Id = 1,
                    Evento = "Feria Universitaria",
                    Estudiante = "Juan Pérez",
                    Modalidad = "Presencial",
                    Disponibilidad = "Disponible"
                },
                new InscripcionEstudiante
                {
                    Id = 2,
                    Evento = "Congreso de Software",
                    Estudiante = "María López",
                    Modalidad = "Virtual",
                    Disponibilidad = "Cupos limitados"
                }
            };

        public List<InscripcionEstudiante> Listar()
        {
            return listaInscripciones;
        }
    }
}
