using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace CraftHub.Admin
{
    public partial class UC_ValidarCodigo : UserControl
    {
        private string codigoCorrecto;
        private string emailUsuario;
        private string modo; // Nueva variable para saber si es Registro o Recuperación
        private string connectionString = @"Server=DESKTOP-1I8HSGC\SQLEXPRESS; Database=CraftHubDB; Integrated Security=True;";

        // CONSTRUCTOR 1: Para el Registro de Artesanos (5 parámetros)
        public UC_ValidarCodigo(string codigo, string negocio, string rep, string email, string pass)
        {
            InitializeComponent();
            this.codigoCorrecto = codigo;
            this.emailUsuario = email;
            this.modo = "registro"; // Identificamos que es un registro nuevo
        }

        // CONSTRUCTOR 2: Para Recuperar Contraseña (3 parámetros)
        public UC_ValidarCodigo(string codigo, string email, string modo)
        {
            InitializeComponent();
            this.codigoCorrecto = codigo;
            this.emailUsuario = email;
            this.modo = modo; // Aquí recibimos "recuperar" desde UC_RecuperarPassword
        }

        private void BtnConfirmarRegistro_Click(object sender, RoutedEventArgs e)
        {
            if (txtCodigoIngresado.Text.Trim() == codigoCorrecto)
            {
                // Obtenemos la ventana principal para la navegación
                var principal = (MainWindow)Window.GetWindow(this);

                if (this.modo == "recuperar")
                {
                    // FLUJO RECUPERACIÓN: Lo mandamos a la interfaz de Nueva Contraseña
                    if (principal != null)
                    {
                        principal.ContenedorPrincipal.Content = new UC_NuevaPassword(emailUsuario);
                    }
                }
                else
                {
                    // FLUJO REGISTRO: Confirmamos cuenta en BD y abrimos el Dashboard
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            string sql = "UPDATE Artesanos SET CuentaConfirmada = 1 WHERE CorreoContacto = @correo";
                            SqlCommand cmd = new SqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@correo", emailUsuario);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("¡Validación exitosa! Cuenta confirmada.");
                        new Dashboard().Show(); // Abre el panel de bienvenida
                        Window.GetWindow(this)?.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error de base de datos: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("El código es incorrecto.");
            }
        }
    }
}