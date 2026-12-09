using System;
using System.Collections.Generic;
using System.Text;
using proyecto.modelo;

namespace proyecto.controlador
{
    public class EventoDisponibleControlador
    {
        private EventoDisponibleModelo modelo =
            new EventoDisponibleModelo();

        public List<Evento> Listar()
        {
            return modelo.Listar();
        }
    }
}
