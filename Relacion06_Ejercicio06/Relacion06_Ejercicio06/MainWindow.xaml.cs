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

namespace Relacion06_Ejercicio06
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            List<Tema> temas = new List<Tema>
            {
                new Tema { Nombre = "Claro", Descripcion = "Tema claro con fondo blanco" },
                new Tema { Nombre = "Oscuro", Descripcion = "Tema oscuro con fondo negro" },
                new Tema { Nombre = "Azul", Descripcion = "Tema azul con fondo azul claro" }
            };

            comboTemas.ItemsSource = temas;
            comboTemas.SelectedIndex = 0;
        }

        private void comboTemas_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (comboTemas.SelectedItem is Tema tema)
            {
                switch (tema.Nombre)
                {
                    case "Claro":
                        this.Background = Brushes.White;
                        txtEjemplo.Foreground = Brushes.Black;
                        txtEjemplo.FontSize = 16;
                        break;
                    case "Oscuro":
                        this.Background = Brushes.Black;
                        txtEjemplo.Foreground = Brushes.White;
                        txtEjemplo.FontSize = 18;
                        break;
                    case "Azul":
                        this.Background = Brushes.LightBlue;
                        txtEjemplo.Foreground = Brushes.White;
                        txtEjemplo.FontSize = 17;
                        break;
                }
            }
        }
    }

    public class Tema
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}