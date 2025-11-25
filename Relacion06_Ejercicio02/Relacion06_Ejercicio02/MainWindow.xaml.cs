using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Relacion06_Ejercicio02
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            List<string> categorias = new List<string> { "Categoría 1", "Categoría 2", "Categoría 3" };
            comboCategorias.ItemsSource = categorias;
            comboCategorias.SelectedIndex = 0;
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            if (comboCategorias.SelectedItem != null)
            {
                string categoria = comboCategorias.SelectedItem.ToString();
                string accion = "";

                if (sender == btnAgregar)
                    accion = "Agregar";
                else if (sender == btnEditar)
                    accion = "Editar";
                else if (sender == btnEliminar)
                    accion = "Eliminar";

                MessageBox.Show($"Acción: {accion}\nCategoría: {categoria}", "Acción y Categoría");
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una categoría.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
