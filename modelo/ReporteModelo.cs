using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class ReporteModelo
    {
        private List<ReporteEvento> listaReportes =
            new List<ReporteEvento>()
            {
                new ReporteEvento
                {
                    Evento = "Feria Universitaria",
                    Inscritos = 40,
                    Presentes = 35,
                    Ausentes = 5
                },
                new ReporteEvento
                {
                    Evento = "Congreso de Software",
                    Inscritos = 50,
                    Presentes = 40,
                    Ausentes = 10
                },
                new ReporteEvento
                {
                    Evento = "Jornada Deportiva",
                    Inscritos = 30,
                    Presentes = 20,
                    Ausentes = 10
                }
            };

        public List<ReporteEvento> Listar()
        {
            return listaReportes;
        }

        public int TotalEventos()
        {
            return listaReportes.Count;
        }

        public int TotalInscritos()
        {
            int total = 0;

            foreach (ReporteEvento reporte in listaReportes)
                total += reporte.Inscritos;

            return total;
        }

        public int TotalPresentes()
        {
            int total = 0;

            foreach (ReporteEvento reporte in listaReportes)
                total += reporte.Presentes;

            return total;
        }
    }
}
