using Biblioteca360.Core;
using Biblioteca360.Servicios;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Biblioteca360.Escritorio
{
    
    public partial class MainWindow : Window
    {
        private readonly LibroServicio servicio = new();

        private int? seleccionadoId;

        // Constructor de la ventana
        public MainWindow()
        {
            InitializeComponent();

            servicio.Inicializar();

            CargarLibros();
        }

        // Cargar todos los libros en la tabla
        private void CargarLibros()
        {
            GridLibros.ItemsSource = servicio.ObtenerTodos();
        }

        // Botón Buscar
        private void Buscar_Click(object sender, RoutedEventArgs e)
        {
            GridLibros.ItemsSource =
                servicio.Buscar(TxtBuscar.Text);
        }

        // Botón Ver todos
        private void Todos_Click(object sender, RoutedEventArgs e)
        {
            CargarLibros();
        }

        // Seleccionar un libro de la tabla
        private void Seleccion_Click(
            object sender, SelectionChangedEventArgs e)
        {
            if (GridLibros.SelectedItem is Libro libro)
            {
                seleccionadoId = libro.Id;

                TxtTitulo.Text = libro.Titulo;
                TxtAutor.Text = libro.Autor;
                TxtGenero.Text = libro.Genero;
                TxtAnio.Text = libro.Anio.ToString();
            }
            else
            {
                seleccionadoId = null;
            }
        }

        // Obtener los datos del formulario
        private Libro LeerFormulario()
        {
            if (!int.TryParse(TxtAnio.Text, out int anio))
            {
                throw new ArgumentException(
                    "Introduce un año válido");
            }

            return new Libro
            {
                Titulo = TxtTitulo.Text.Trim(),
                Autor = TxtAutor.Text.Trim(),
                Genero = TxtGenero.Text.Trim(),
                Anio = anio
            };
        }

        // Botón Añadir
        private void Agregar_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                servicio.Agregar(LeerFormulario());

                LimpiarFormulario();

                CargarLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Botón Actualizar
        private void Actualizar_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (seleccionadoId is not int id)
                {
                    throw new InvalidOperationException(
                        "Selecciona un libro");
                }

                var libro = LeerFormulario();

                libro.Id = id;

                servicio.Actualizar(libro);

                LimpiarFormulario();

                CargarLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Botón Eliminar
        private void Eliminar_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (seleccionadoId is not int id)
                {
                    throw new InvalidOperationException(
                        "Selecciona un libro");
                }

                var respuesta = MessageBox.Show(
                    "¿Deseas eliminar el libro?",
                    "Confirmar",
                    MessageBoxButton.YesNo);

                if (respuesta != MessageBoxResult.Yes)
                {
                    return;
                }

                servicio.Eliminar(id);

                LimpiarFormulario();

                CargarLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Exportar_Click
        private async void Exportar_Click(
    object sender, RoutedEventArgs e)
        {
            var dialogo = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Archivos JSON (*.json)|*.json",
                FileName = "catalogo.json"
            };

            if (dialogo.ShowDialog() != true)
            {
                return;
            }

            var boton = (Button)sender;

            boton.IsEnabled = false;

            try
            {
                var servicio = new ExportacionServicio();

                await servicio.ExportarLibrosAsync(
                    dialogo.FileName);

                MessageBox.Show(
                    "Catálogo exportado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                boton.IsEnabled = true;
            }
        }

        // Limpiar los campos del formulario
        private void LimpiarFormulario()
        {
            seleccionadoId = null;

            GridLibros.SelectedItem = null;

            TxtTitulo.Clear();
            TxtAutor.Clear();
            TxtGenero.Clear();
            TxtAnio.Clear();
        }

        //  Abrir la ventana de socios

        private void Socios_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var ventana = new SociosWindow();

                ventana.Owner = this;

                ventana.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Abrir la ventana de préstamos

        private void Prestamos_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var ventana = new PrestamosWindow();

                ventana.Owner = this;

                ventana.ShowDialog();

                CargarLibros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}