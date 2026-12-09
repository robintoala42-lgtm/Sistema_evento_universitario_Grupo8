using System;
using System.Collections.Generic;
using System.Text;
using proyecto.modelo;
namespace proyecto.controlador
{
    public class AsistenciaControlador
    {
        private AsistenciaModelo modelo = new AsistenciaModelo();

        public void Agregar(Asistencia asistencia)
        {
            modelo.Agregar(asistencia);
        }

        public List<Asistencia> Listar()
        {
            return modelo.Listar();
        }

        public Asistencia BuscarPorId(int id)
        {
            return modelo.BuscarPorId(id);
        }

        public Asistencia BuscarPorEventoYEstudiante(string evento, string estudiante)
        {
            return modelo.BuscarPorEventoYEstudiante(evento, estudiante);
        }

        public void Modificar(Asistencia asistencia)
        {
            modelo.Modificar(asistencia);
        }

        public void Eliminar(int id)
        {
            modelo.Eliminar(id);
        }

    }
}
