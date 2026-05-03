using System;
using System.Windows;
using System.Linq;
using crafthub1._1.Models; // Para acceder a los datos si los necesitas después


namespace CraftHub.Admin
{
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        // Carga el UserControl de productos en el espacio derecho
        private void BtnMisProductos_Click(object sender, RoutedEventArgs e)
        {
            ContenedorPrincipal.Content = new UC_MisProductos();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}