using System;
using System.Linq;
using System.Windows;
using crafthub1._1.Models; // Acceso a tus modelos de datos

namespace CraftHub.Admin
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // --- NAVEGACIÓN A REGISTRO ---
        private void BtnIrARegistro_Click(object sender, RoutedEventArgs e)
        {
            // Cambiamos el contenido por el UserControl de Registro
            ContenedorPrincipal.Content = new UC_FormularioRegistro();
        }

        // --- SALIDA ---
        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void BtnRecuperarPass_Click(object sender, RoutedEventArgs e)
        {
            // Ocultamos el panel de Login y cargamos la nueva vista
            PanelLogin.Visibility = Visibility.Collapsed;
            ContenedorPrincipal.Content = new UC_RecuperarPassword();
        }

        // --- INICIO DE SESIÓN ---
        private void BtnEntrar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new Model1()) // Asegúrate que Model1 sea el nombre de tu context
                {
                    string correo = txtUser.Text.Trim();
                    string pass = txtPass.Password;

                    if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(pass))
                    {
                        MessageBox.Show("Por favor, llena todos los campos.");
                        return;
                    }

                    // Buscamos al artesano que coincida con correo, contraseña y que ya esté activado
                    var artesano = db.Artesanos.FirstOrDefault(a => a.CorreoContacto == correo && a.Password == pass);

                    if (artesano != null)
                    {
                        // Si quieres obligarlos a verificar el correo antes de entrar:
                        /* if (artesano.EsVerificado == false) 
                        {
                            MessageBox.Show("Debes verificar tu cuenta primero.");
                            return;
                        } 
                        */

                        // Si todo es correcto, abrimos el Dashboard
                        Dashboard ds = new Dashboard();
                        ds.Show();
                        this.Close(); // Cerramos la ventana de acceso
                    }
                    else
                    {
                        MessageBox.Show("Correo o contraseña incorrectos.");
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