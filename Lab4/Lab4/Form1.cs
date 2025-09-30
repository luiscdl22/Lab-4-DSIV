using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new UsuarioInvalidoException("El nombre no puede estar vacío.");

            if (nombre.Length > 40)
                throw new UsuarioInvalidoException("El nombre no puede exceder los 40 caracteres.");

            // Solo letras y espacios
            if (!Regex.IsMatch(nombre, @"^[a-zA-Z\s]+$"))
                throw new UsuarioInvalidoException("El nombre solo puede contener letras y espacios.");
        }

        private void ValidarEdad(string edadTexto)
        {
            if (!int.TryParse(edadTexto, out int edad))
                throw new EdadInvalidaException("La edad debe ser un número entero.");

            if (edad < 13 || edad > 120)
                throw new EdadInvalidaException($"La edad debe estar entre 13 y 120 años (actual: {edad}).");
        }

        private void ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                throw new CorreoInvalidoException("El correo no puede estar vacío.");

            // Patrón básico para validar correo electrónico (puede ser más complejo)
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(correo, pattern))
                throw new CorreoInvalidoException("El formato del correo electrónico no es válido.");
        }

        private void ValidarContrasena(string password)
        {
            if (password.Length < 16)
                throw new ContrasenaInvalidaException("La contraseña debe tener al menos 16 caracteres.");

            bool hasUpper = password.Any(char.IsUpper);
            bool hasDigit = password.Any(char.IsDigit);
            // Carácter no alfanumérico = !isLetterOrDigit
            bool hasNonAlphaNumeric = password.Any(c => !char.IsLetterOrDigit(c));

            if (!hasUpper)
                throw new ContrasenaInvalidaException("La contraseña debe contener al menos una letra mayúscula.");

            if (!hasDigit)
                throw new ContrasenaInvalidaException("La contraseña debe contener al menos un dígito.");

            if (!hasNonAlphaNumeric)
                throw new ContrasenaInvalidaException("La contraseña debe contener al menos un carácter no alfanumérico (ej: !, #, $).");
        }

        private bool ValidarTodosLosCampos()
        {
            // Verifica que todos los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                return false;
            }

            // Intenta aplicar las validaciones con excepciones, si alguna falla retorna false
            try
            {
                ValidarNombre(txtUsuario.Text);
                ValidarCorreo(txtCorreo.Text);
                ValidarEdad(txtEdad.Text);
                ValidarContrasena(txtPassword.Text);
                return true; // Todo validado correctamente
            }
            catch (RegistroException)
            {
                return false; // Una validación falló
            }
            catch (Exception)
            {
                return false; // Otro error
            }
        }

        private void ToggleBotonSiguiente()
        {
            // Solo se habilita si la función de validación completa retorna True
            btnSiguiente.Enabled = ValidarTodosLosCampos();
        }

        private void TxtCampo_TextChanged(object sender, EventArgs e)
        {
            ToggleBotonSiguiente();
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            try
            {
                // Re-validación final antes de proceder
                ValidarNombre(txtUsuario.Text);
                ValidarCorreo(txtCorreo.Text);
                ValidarEdad(txtEdad.Text);
                ValidarContrasena(txtPassword.Text);

                // Si todo es válido, muestra la información y/o pasa al siguiente formulario
                string datos = $"Registro Exitoso:\nUsuario: {txtUsuario.Text}\nEdad: {txtEdad.Text}\nCorreo: {txtCorreo.Text}";
                MessageBox.Show(datos, "Validación Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // **TODO: Implementar Form2 y mostrarlo aquí**
                // Form2 nuevoForm = new Form2(datosUsuario);
                // nuevoForm.Show();
                // this.Hide();
            }
            catch (RegistroException ex)
            {
                // Captura y muestra las excepciones específicas de validación
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
    


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
