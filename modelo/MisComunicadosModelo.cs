using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class MisComunicadosModelo
    {
        private static List<ComunicadoEstudiante> listaComunicados =
            new List<ComunicadoEstudiante>()
            {
                new ComunicadoEstudiante
                {
                    Id = 1,
                    Titulo = "Feria Universitaria",
                    Tipo = "Informativo",
                    EventoRelacionado = "Feria Universitaria",
                    Descripcion = "Información sobre el evento",
                    Fecha = "08/12/2026"
                },
                new ComunicadoEstudiante
                {
                    Id = 2,
                    Titulo = "Cambio de horario",
                    Tipo = "Aviso",
                    EventoRelacionado = "Congreso de Software",
                    Descripcion = "Se modificó el horario del evento",
                    Fecha = "08/12/2026"
                }
            };

        public List<ComunicadoEstudiante> Listar()
        {
            return listaComunicados;
        }
    }
}
