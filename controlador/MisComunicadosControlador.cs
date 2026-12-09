using proyecto.modelo;
using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.controlador
{
    public class MisComunicadosControlador
    {
        private MisComunicadosModelo modelo =
            new MisComunicadosModelo();

        public List<ComunicadoEstudiante> Listar()
        {
            return modelo.Listar();
        }
    }
}
