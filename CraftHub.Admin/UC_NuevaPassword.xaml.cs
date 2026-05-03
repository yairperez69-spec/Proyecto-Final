using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using crafthub1._1.Models;

namespace CraftHub.Admin
{
    public partial class UC_NuevaPassword : UserControl
    {
        private string correoUsuario;

        public UC_NuevaPassword(string correo)
        {
            InitializeComponent();
            this.correoUsuario = correo;
        }


        private void btnGuardarPass_Click(object sender, RoutedEventArgs e)
        {
            string nuevaPass = txtNuevaPass.Password;
            string confirmarPass = txtConfirmarPass.Password;

            // Validación básica de seguridad
            if (string.IsNullOrEmpty(nuevaPass) || nuevaPass.Length < 6)
            {
                MessageBox.Show("La contraseña es muy corta. Usa al menos 6 caracteres.");
                return;
            }

            if (nuevaPass != confirmarPass)
            {
                MessageBox.Show("Las contraseñas no coinciden. Inténtalo de nuevo.");
                return;
            }

            try
            {
                using (var db = new Model1())
                {
                    var artesano = db.Artesanos.FirstOrDefault(a => a.CorreoContacto == correoUsuario);
                    if (artesano != null)
                    {
                        artesano.Password = nuevaPass;
                        db.SaveChanges();

                        // Estilo moderno: Mensaje de éxito
                        MessageBox.Show("¡Contraseña actualizada con éxito! Ya puedes entrar.");

                        var principal = (MainWindow)Window.GetWindow(this);
                        if (principal != null)
                        {
                            // Limpieza y regreso al login
                            principal.ContenedorPrincipal.Content = null;
                            principal.PanelLogin.Visibility = Visibility.Visible;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }
    }
}