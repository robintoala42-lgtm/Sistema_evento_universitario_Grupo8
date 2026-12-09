using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class AsistenciaModelo
    {
        private List<Asistencia> listaAsistencias = new List<Asistencia>();
        private int siguienteId = 1;

        public void Agregar(Asistencia asistencia)
        {
            asistencia.Id = siguienteId++;
            listaAsistencias.Add(asistencia);
        }

        public List<Asistencia> Listar()
        {
            return new List<Asistencia>(listaAsistencias);
        }

        public Asistencia BuscarPorId(int id)
        {
            return listaAsistencias.Find(a => a.Id == id);
        }

        public Asistencia BuscarPorEventoYEstudiante(string evento, string estudiante)
        {
            return listaAsistencias.Find(a =>
                a.Evento == evento && a.Estudiante == estudiante);
        }

        public void Modificar(Asistencia asistencia)
        {
            Asistencia existente = BuscarPorId(asistencia.Id);

            if (existente != null)
            {
                existente.Evento = asistencia.Evento;
                existente.Categoria = asistencia.Categoria;
                existente.FechaEvento = asistencia.FechaEvento;
                existente.Lugar = asistencia.Lugar;
                existente.Estudiante = asistencia.Estudiante;
                existente.HoraEntrada = asistencia.HoraEntrada;
                existente.Estado = asistencia.Estado;
                existente.Observacion = asistencia.Observacion;
            }
        }

        public void Eliminar(int id)
        {
            Asistencia asistencia = BuscarPorId(id);

            if (asistencia != null)
            {
                listaAsistencias.Remove(asistencia);
            }
        }
    }
}
