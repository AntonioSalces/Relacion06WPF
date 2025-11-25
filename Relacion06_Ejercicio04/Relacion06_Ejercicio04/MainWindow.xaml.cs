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

namespace Relacion06_Ejercicio04
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            comboFrutas.ItemsSource = new List<string> { "Manzana", "Naranja", "Plátano" };
            comboFrutas.SelectedIndex = 0;
        }

        private void btnConfirmar_Click(object sender, RoutedEventArgs e)
        {
            if (comboFrutas.SelectedItem != null)
            {
                string fruta = comboFrutas.SelectedItem.ToString();
                MessageBoxResult resultado = MessageBox.Show(
                    $"¿Quieres seleccionar la fruta {fruta}?",
                    "Confirmar selección",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question);

                switch (resultado)
                {
                    case MessageBoxResult.Yes:
                        MessageBox.Show($"Has confirmado la selección de {fruta}.");
                        break;
                    case MessageBoxResult.No:
                        MessageBox.Show("No has confirmado la selección.");
                        break;
                    case MessageBoxResult.Cancel:
                        MessageBox.Show("Has cancelado la acción.");
                        break;
                }
            }
            else
            {
                MessageBox.Show("Selecciona una fruta antes de confirmar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
