using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class EventoDisponibleModelo
    {
        private static List<Evento> listaEventos =
            new List<Evento>()
            {
                new Evento
                {
                    Id = 1,
                    Nombre = "Feria Universitaria",
                    Categoria = "Académica",
                    Lugar = "Auditorio",
                    Fecha = "15/01/2027",
                    Hora = "09:00",
                    Estado = "Disponible"
                },
                new Evento
                {
                    Id = 2,
                    Nombre = "Congreso de Software",
                    Categoria = "Académica",
                    Lugar = "Bloque A",
                    Fecha = "20/01/2027",
                    Hora = "10:00",
                    Estado = "Disponible"
                }
            };

        public List<Evento> Listar()
        {
            return listaEventos;
        }    
    }
}
