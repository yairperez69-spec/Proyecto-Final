using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using crafthub1._1; // Referencia al proyecto web para usar EmailService

namespace CraftHub.Admin
{
    public partial class UC_FormularioRegistro : UserControl
    {
        // Conexión confirmada a tu base de datos local
        private string connectionString = @"Server=DESKTOP-1I8HSGC\SQLEXPRESS; Database=CraftHubDB; Integrated Security=True;";

        public UC_FormularioRegistro()
        {
            InitializeComponent();
        }

        // Método para procesar el registro y enviar el código
        private void BtnSiguiente_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validación de campos vacíos
            if (string.IsNullOrWhiteSpace(txtNegocio.Text) ||
                string.IsNullOrWhiteSpace(txtGmail.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Password))
            {
                MessageBox.Show("Por favor, completa los campos obligatorios.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 2. EVITAR DUPLICADOS: Verificar si el correo ya existe
                    string sqlCheck = "SELECT COUNT(*) FROM Artesanos WHERE CorreoContacto = @correo";
                    SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@correo", txtGmail.Text.Trim());

                    if ((int)cmdCheck.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Este correo ya está registrado. Intenta con otro.");
                        return;
                    }

                    // 3. Generar código de 6 dígitos
                    string codigoGenerado = new Random().Next(100000, 999999).ToString();

                    // 4. INSERT: Guardar datos en la tabla Artesanos
                    string sqlInsert = @"INSERT INTO Artesanos (NombreNegocio, NombreRepresentante, CorreoContacto, Password, CodigoVerificacion, CuentaConfirmada, EstadoCuenta) 
                                         VALUES (@negocio, @rep, @correo, @pass, @cod, 0, 1)";

                    SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@negocio", txtNegocio.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@rep", txtRepresentante.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@correo", txtGmail.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@pass", txtPass.Password);
                    cmdInsert.Parameters.AddWithValue("@cod", codigoGenerado);

                    cmdInsert.ExecuteNonQuery();

                    // 5. ENVÍO DE CORREO: Usando el método estático de tu proyecto web
                    EmailService.EnviarCodigo(txtGmail.Text.Trim(), codigoGenerado);

                    MessageBox.Show("Datos registrados. Revisa tu Gmail para obtener el código.");

                    // 6. NAVEGACIÓN: Cambiar a la vista de validación
                    var ventanaPrincipal = Window.GetWindow(this) as MainWindow;
                    if (ventanaPrincipal != null)
                    {
                        var vistaValidacion = new UC_ValidarCodigo(
                            codigoGenerado,
                            txtNegocio.Text,
                            txtRepresentante.Text,
                            txtGmail.Text,
                            txtPass.Password
                        );
                        ventanaPrincipal.ContenedorPrincipal.Content = vistaValidacion;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el sistema: " + ex.Message);
            }
        }

        // Método para regresar al Login (Soluciona error CS1061)
        private void BtnRegresar_Click(object sender, RoutedEventArgs e)
        {
            var principal = Window.GetWindow(this) as MainWindow;
            if (principal != null)
            {
                principal.ContenedorPrincipal.Content = null;
                principal.PanelLogin.Visibility = Visibility.Visible;
            }
        }
    }
}