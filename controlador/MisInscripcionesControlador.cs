using proyecto.modelo;
using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.controlador
{
    public class MisInscripcionesControlador
    {
        private MisInscripcionesModelo modelo =
            new MisInscripcionesModelo();

        public List<InscripcionEstudiante> Listar()
        {
            return modelo.Listar();
        }
    }
}
