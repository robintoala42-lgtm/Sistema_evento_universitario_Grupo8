using System;
using System.Collections.Generic;
using System.Text;
using proyecto.modelo;

namespace proyecto.controlador
{
    public class ComunicadoControlador
    {
        private ComunicadoModelo modelo = new ComunicadoModelo();

        public void Agregar(Comunicado comunicado)
        {
            modelo.Agregar(comunicado);
        }

        public List<Comunicado> Listar()
        {
            return modelo.Listar();
        }

        public Comunicado BuscarPorId(int id)
        {
            return modelo.BuscarPorId(id);
        }

        public void Modificar(Comunicado comunicado)
        {
            modelo.Modificar(comunicado);
        }

        public void Eliminar(int id)
        {
            modelo.Eliminar(id);
        }
    }
}
