using proyecto.modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace proyecto.controlador
{
    public class UsuarioControlador
    {
        private readonly UsuarioModelo modelo;

        public UsuarioControlador()
        {
            modelo = new UsuarioModelo();
        }

        public void AgregarUsuario(Usuario usuario)
        {
            modelo.Agregar(usuario);
        }

        public List<Usuario> ObtenerUsuarios()
        {
            return modelo.Listar();
        }

        public Usuario BuscarUsuario(int id)
        {
            return modelo.BuscarPorId(id);
        }

        public bool ModificarUsuario(Usuario usuario)
        {
            return modelo.Modificar(usuario);
        }

        public bool DesactivarUsuario(int id)
        {
            return modelo.Desactivar(id);
        }
    }
}
