using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class ComunicadoModelo
    {
        private List<Comunicado> listaComunicados =
           new List<Comunicado>();

        private int siguienteId = 1;

        public void Agregar(Comunicado comunicado)
        {
            comunicado.Id = siguienteId++;
            listaComunicados.Add(comunicado);
        }

        public List<Comunicado> Listar()
        {
            return listaComunicados;
        }

        public Comunicado BuscarPorId(int id)
        {
            return listaComunicados.Find(c => c.Id == id);
        }

        public void Modificar(Comunicado comunicado)
        {
            Comunicado existente = BuscarPorId(comunicado.Id);

            if (existente != null)
            {
                existente.Titulo = comunicado.Titulo;
                existente.Tipo = comunicado.Tipo;
                existente.EventoRelacionado = comunicado.EventoRelacionado;
                existente.Descripcion = comunicado.Descripcion;
                existente.Destinatario = comunicado.Destinatario;
                existente.Estado = comunicado.Estado;
                existente.FechaPublicacion = comunicado.FechaPublicacion;
                existente.FechaEnvio = comunicado.FechaEnvio;
            }
        }

        public void Eliminar(int id)
        {
            Comunicado comunicado = BuscarPorId(id);

            if (comunicado != null)
                listaComunicados.Remove(comunicado);
        }
    }
}
