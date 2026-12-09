using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto.modelo
{
    public class UsuarioModelo
    {
        private readonly List<Usuario> listaUsuarios =
                    new List<Usuario>();

        private int siguienteId = 1;

        // REGISTRAR USUARIO
        public void Agregar(Usuario usuario)
        {
            Validar(usuario);

            usuario.Id = siguienteId;
            listaUsuarios.Add(usuario);

            siguienteId++;
        }

        // CONSULTAR USUARIOS
        public List<Usuario> Listar()
        {
            return listaUsuarios;
        }

        // BUSCAR USUARIO POR ID
        public Usuario BuscarPorId(int id)
        {
            return listaUsuarios.FirstOrDefault(u => u.Id == id);
        }

        // MODIFICAR USUARIO
        public bool Modificar(Usuario usuario)
        {
            Usuario existente = BuscarPorId(usuario.Id);

            if (existente == null)
                return false;

            Validar(usuario);

            existente.Nombre = usuario.Nombre;
            existente.Apellido = usuario.Apellido;
            existente.UsuarioNombre = usuario.UsuarioNombre;
            existente.Contrasena = usuario.Contrasena;
            existente.Rol = usuario.Rol;
            existente.Estado = usuario.Estado;

            return true;
        }

        // DESACTIVAR USUARIO
        public bool Desactivar(int id)
        {
            Usuario usuario = BuscarPorId(id);

            if (usuario == null)
                return false;

            usuario.Estado = "Inactivo";

            return true;
        }

        // VALIDAR DATOS
        public void Validar(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new ArgumentException("Falta ingresar el nombre.");

            if (string.IsNullOrWhiteSpace(usuario.Apellido))
                throw new ArgumentException("Falta ingresar el apellido.");

            if (string.IsNullOrWhiteSpace(usuario.UsuarioNombre))
                throw new ArgumentException("Falta ingresar el usuario.");

            if (string.IsNullOrWhiteSpace(usuario.Contrasena))
                throw new ArgumentException("Falta ingresar la contraseña.");

            if (string.IsNullOrWhiteSpace(usuario.Rol))
                throw new ArgumentException("Falta seleccionar el rol.");

            if (string.IsNullOrWhiteSpace(usuario.Estado))
                throw new ArgumentException("Falta seleccionar el estado.");
        }
    }
}
