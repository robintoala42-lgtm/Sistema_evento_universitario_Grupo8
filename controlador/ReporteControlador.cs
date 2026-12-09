using System;
using System.Collections.Generic;
using System.Text;
using proyecto.modelo;

namespace proyecto.controlador
{
    public class ReporteControlador
    {
        private ReporteModelo modelo = new ReporteModelo();

        public List<ReporteEvento> Listar()
        {
            return modelo.Listar();
        }

        public int TotalEventos()
        {
            return modelo.TotalEventos();
        }

        public int TotalInscritos()
        {
            return modelo.TotalInscritos();
        }

        public int TotalPresentes()
        {
            return modelo.TotalPresentes();
        }
    }
}
