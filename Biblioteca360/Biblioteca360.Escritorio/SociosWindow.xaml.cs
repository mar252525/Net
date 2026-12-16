using Biblioteca360.Core;
using Biblioteca360.Servicios;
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
using System.Windows.Shapes;

namespace Biblioteca360.Escritorio
{
    /// <summary>
    /// Interaction logic for SociosWindow.xaml
    /// </summary>
    public partial class SociosWindow : Window
    {
        private readonly SocioServicio servicio = new();
        public SociosWindow()
        {
            InitializeComponent();
            CargarSocios();
        }
        private void CargarSocios()
        {
            GridSocios.ItemsSource = servicio.ObtenerActivos()
                .Select(s => new
                {
                    s.Id,
                    s.Nombre,

                    Tipo = s switch
                    {
                        SocioAdulto => "Adulto",
                        SocioInfantil => "Infantil",
                        _ => "General"
                    },

                    Tarifa = $"{s.CalcularMulta(1):F2} €"
                })
                .ToList();
        }

        private void Registrar_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                string nombre = TxtNombre.Text.Trim();
                string correo = TxtCorreo.Text.Trim();

                string tipo =
                    (CmbTipo.SelectedItem as ComboBoxItem)?
                    .Content?.ToString() ?? "General";

                servicio.RegistrarPorTipo(
                    nombre, correo, tipo);

                CargarSocios();

                TxtNombre.Clear();
                TxtCorreo.Clear();
                CmbTipo.SelectedIndex = 0;

                MessageBox.Show(
                    "Socio registrado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
