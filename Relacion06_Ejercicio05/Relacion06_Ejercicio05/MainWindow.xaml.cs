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

namespace Relacion06_Ejercicio05
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnValidar_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtEdad.Text, out int edad))
            {
                MessageBox.Show($"Edad válida: {edad}", "Validación correcta", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Por favor, introduce un número válido para la edad.", "Error de validación", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
