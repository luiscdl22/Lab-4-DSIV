// RegistroExcepciones.cs

using System;

namespace Lab4
{
    // Clase base para las excepciones de registro
    public class RegistroException : Exception
    {
        public RegistroException(string message) : base(message) { }
    }

    public class UsuarioInvalidoException : RegistroException
    {
        public UsuarioInvalidoException(string message = "El nombre de usuario no es válido.") : base(message) { }
    }

    public class EdadInvalidaException : RegistroException
    {
        public EdadInvalidaException(string message = "La edad no está en el rango permitido (13-120).") : base(message) { }
    }

    public class CorreoInvalidoException : RegistroException
    {
        public CorreoInvalidoException(string message = "El formato del correo electrónico no es válido.") : base(message) { }
    }

    public class ContrasenaInvalidaException : RegistroException
    {
        public ContrasenaInvalidaException(string message = "La contraseña no cumple con los requisitos de seguridad.") : base(message) { }
    }
}