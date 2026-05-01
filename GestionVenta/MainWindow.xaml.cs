using GestionVenta.Data;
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

namespace GestionVenta
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ProductoData _productoData = new ProductoData();
        public MainWindow()
        {
            InitializeComponent();
            cmbProducto_MostrarProductos();
        }
        private void cmbProducto_MostrarProductos()
        {
            List<Models.Producto> productos = _productoData.ListarProductos();
            cmbProducto.ItemsSource = productos;
            cmbProducto.DisplayMemberPath = "Nombre";

        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {

        }

    }
}