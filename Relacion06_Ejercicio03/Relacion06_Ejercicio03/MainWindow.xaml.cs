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

namespace Relacion06_Ejercicio03
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            List<ColorOpcion> colores = new List<ColorOpcion>
            {
                new ColorOpcion { Nombre = "Rojo", Descripcion = "Color de alerta" },
                new ColorOpcion { Nombre = "Verde", Descripcion = "Color de éxito" },
                new ColorOpcion { Nombre = "Azul", Descripcion = "Color de información" }
            };

            comboColores.ItemsSource = colores;
        }
    }

    public class ColorOpcion
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}
