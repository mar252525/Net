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
    /// Interaction logic for PrestamosWindow.xaml
    /// </summary>
    public partial class PrestamosWindow : Window
    {
        private readonly PrestamoServicio prestamos = new();
        private readonly SocioServicio socios = new();
        private readonly LibroServicio libros = new();
        public PrestamosWindow()
        {

            InitializeComponent();
            CargarDatos();
        }

        // CARGAR SOCIOS, LIBROS Y PRÉSTAMOS

        private void CargarDatos()
        {
            CmbSocios.ItemsSource =
                socios.ObtenerActivos();

            CmbLibros.ItemsSource =
                libros.ObtenerDisponibles();

            GridPrestamos.ItemsSource =
                prestamos.ObtenerActivos()
                .Select(p => new FilaPrestamo
                {
                    Id = p.Id,
                    Libro = p.Libro.Titulo,
                    Socio = p.Socio.Nombre,
                    Vencimiento =
                        p.FechaVencimiento.ToString("dd/MM/yyyy"),

                    Estado = p.FechaVencimiento.Date < DateTime.Today
                        ? "Vencido"
                        : "En plazo"
                })
                .ToList();
        }

        // REGISTRAR UN PRÉSTAMO

        private void Prestar_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (CmbSocios.SelectedValue is not int socioId)
                    throw new InvalidOperationException(
                        "Selecciona un socio");

                if (CmbLibros.SelectedValue is not int libroId)
                    throw new InvalidOperationException(
                        "Selecciona un libro disponible");

                prestamos.Prestar(libroId, socioId);

                CargarDatos();

                MessageBox.Show(
                    "Préstamo registrado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // REGISTRAR UNA DEVOLUCIÓN

        private void Devolver_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (GridPrestamos.SelectedItem
                    is not FilaPrestamo seleccionado)
                {
                    throw new InvalidOperationException(
                        "Selecciona un préstamo de la tabla");
                }

                var respuesta = MessageBox.Show(
                    "¿Deseas registrar la devolución?",
                    "Confirmar devolución",
                    MessageBoxButton.YesNo);

                if (respuesta != MessageBoxResult.Yes)
                    return;

                decimal multa =
                    prestamos.Devolver(seleccionado.Id);

                CargarDatos();

                MessageBox.Show(
                    $"Libro devuelto correctamente.\n\n" +
                    $"Multa: {multa:F2} euros");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // MODELO DE PRESENTACIÓN DE LA TABLA

        public class FilaPrestamo
        {
            public int Id { get; set; }
            public string Libro { get; set; } = "";
            public string Socio { get; set; } = "";
            public string Vencimiento { get; set; } = "";
            public string Estado { get; set; } = "";
        }
    }
}
