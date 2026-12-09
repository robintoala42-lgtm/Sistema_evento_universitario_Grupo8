using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class InscripcionModelo
    {
        private List<Inscripcion> listaInscripciones =
            new List<Inscripcion>();

        private int siguienteId = 1;

        public void Agregar(Inscripcion inscripcion)
        {
            inscripcion.Id = siguienteId++;
            listaInscripciones.Add(inscripcion);
        }

        public List<Inscripcion> Listar()
        {
            return new List<Inscripcion>(listaInscripciones);
        }

        public Inscripcion BuscarPorId(int id)
        {
            return listaInscripciones.Find(i => i.Id == id);
        }
    }
}
