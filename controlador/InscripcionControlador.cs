using proyecto.modelo;
using System;
using System.Collections.Generic;
using System.Text;
using proyecto.modelo;

namespace proyecto.controlador
{
    public class InscripcionControlador
    {
        private InscripcionModelo modelo = new InscripcionModelo();

        public void Agregar(Inscripcion inscripcion)
        {
            modelo.Agregar(inscripcion);
        }

        public List<Inscripcion> Listar()
        {
            return modelo.Listar();
        }

        public Inscripcion BuscarPorId(int id)
        {
            return modelo.BuscarPorId(id);
        }
    }
}
