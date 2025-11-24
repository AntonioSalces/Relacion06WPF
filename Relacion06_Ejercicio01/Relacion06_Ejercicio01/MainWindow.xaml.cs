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

namespace Relacion06_Ejercicio01
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Lista de animales con nombres y rutas de imágenes
            List<Animal> animales = new List<Animal>
            {
                new Animal { Nombre = "Perro", Imagen = "Resources/dog.png" },
                new Animal { Nombre = "Gato", Imagen = "Resources/cat.png" },
                new Animal { Nombre = "Pájaro", Imagen = "Resources/bird.png" }
            };
            comboAnimales.ItemsSource = animales;
        }

        private void comboAnimales_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboAnimales.SelectedItem is Animal animal)
            {
                MessageBox.Show(animal.Nombre, "Animal Seleccionado");
            }
        }
    }

    public class Animal
    {
        public string Nombre { get; set; }
        public string Imagen { get; set; }
    }
}
