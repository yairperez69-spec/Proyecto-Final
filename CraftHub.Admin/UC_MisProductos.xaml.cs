using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace CraftHub.Admin
{
    public partial class UC_MisProductos : UserControl
    {
        // Conexión confirmada al servidor local
        private string connectionString = @"Server=DESKTOP-1I8HSGC\SQLEXPRESS; Database=CraftHubDB; Integrated Security=True;";
        private string nombreImagenUnico = "";

        public UC_MisProductos()
        {
            InitializeComponent();
            CargarInventario();
        }

        private void CargarInventario()
        {
            List<ProductoData> lista = new List<ProductoData>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Usamos los nombres exactos de tu tabla Productos
                    string sql = "SELECT ProductoID, NombreProducto, Precio, StockActual, ImagenURL FROM Productos";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lista.Add(new ProductoData
                        {
                            ID = (int)reader["ProductoID"],
                            Nombre = reader["NombreProducto"].ToString(),
                            Precio = (decimal)reader["Precio"],
                            Stock = (int)reader["StockActual"],
                            RutaImagen = reader["ImagenURL"].ToString()
                        });
                    }
                }
                // El DataGrid debe tener x:Name="dgProductos" en el XAML
                dgProductos.ItemsSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar inventario: " + ex.Message);
            }
        }

        private void BtnSeleccionarImagen_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog buscador = new Microsoft.Win32.OpenFileDialog();
            buscador.Filter = "Imágenes|*.jpg;*.png;*.jpeg";

            if (buscador.ShowDialog() == true)
            {
                nombreImagenUnico = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(buscador.FileName);

                // Ruta para que las imágenes queden fuera de 'Content'
                string rutaDestino = @"C:\Users\hola_\source\repos\Proyecto Final\crafthub1.1\ImagenesProductos\" + nombreImagenUnico;

                try
                {
                    // Crear carpeta si no existe
                    string folder = System.IO.Path.GetDirectoryName(rutaDestino);
                    if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);

                    System.IO.File.Copy(buscador.FileName, rutaDestino);
                    MessageBox.Show("Imagen cargada exitosamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al copiar imagen: " + ex.Message);
                }
            }
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(nombreImagenUnico))
            {
                MessageBox.Show("Selecciona una imagen primero.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Insertamos usando el ArtesanoID 1 como prueba
                    string sql = "INSERT INTO Productos (ArtesanoID, NombreProducto, Precio, StockActual, ImagenURL) " +
                                 "VALUES (1, @nom, @pre, @sto, @img)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    // IMPORTANTE: Estos x:Name deben estar en tu diseño XAML
                    cmd.Parameters.AddWithValue("@nom", txtNombreProd.Text);
                    cmd.Parameters.AddWithValue("@pre", decimal.Parse(txtPrecioProd.Text));
                    cmd.Parameters.AddWithValue("@sto", int.Parse(txtStockProd.Text));
                    cmd.Parameters.AddWithValue("@img", "/ImagenesProductos/" + nombreImagenUnico);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Producto guardado correctamente.");
                    CargarInventario(); // Actualiza la tabla visual
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
    }

    public class ProductoData
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string RutaImagen { get; set; }
    }
}