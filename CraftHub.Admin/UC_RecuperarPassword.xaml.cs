using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using crafthub1._1.Models;

namespace CraftHub.Admin
{
    public partial class UC_RecuperarPassword : UserControl
    {
        public UC_RecuperarPassword()
        {
            InitializeComponent();
        }

        private void btnEnviarCodigo_Click(object sender, RoutedEventArgs e)
        {
            string correo = txtCorreoRecuperar.Text.Trim();

            using (var db = new Model1())
            {
                var artesano = db.Artesanos.FirstOrDefault(a => a.CorreoContacto == correo);

                if (artesano != null)
                {
                    Random rd = new Random();
                    string codigo = rd.Next(100000, 999999).ToString();

                    try
                    {
                        crafthub1._1.EmailService.EnviarCodigo(correo, codigo);
                        MessageBox.Show("Código de seguridad enviado a su Gmail.");

                        // Navegación a la validación
                        var principal = (MainWindow)Window.GetWindow(this);
                        principal.ContenedorPrincipal.Content = new UC_ValidarCodigo(codigo, correo, "recuperar");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al enviar: " + ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("El correo no está registrado.");
                }
            }
        }

        private void BtnRegresar_Click(object sender, RoutedEventArgs e)
        {
            var principal = (MainWindow)Window.GetWindow(this);
            principal.ContenedorPrincipal.Content = null;
            principal.PanelLogin.Visibility = Visibility.Visible;
        }
    }
}