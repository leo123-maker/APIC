using APIC.Models;
using APIC.Services;
namespace APIC
{
    public partial class MainPage : ContentPage
    {
        CosillaService service = new CosillaService();
        List<Cosilla> lista = new List<Cosilla>();


        public MainPage()
        {
            InitializeComponent();
            Cargar();
        }

        private async void Cargar()
        {
            lista = await service.GetTodos();
            listaCosilla.ItemsSource = lista;
        }

        private async void Insertar_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevo = new Cosilla
                {
                    nombre = txtNombre.Text,
                    activo = swActivo.IsToggled,
                    precio = decimal.Parse(txtPrecio.Text),
                    codigo = int.Parse(txtCodigo.Text)
                };

                var creado = await service.Insertar(nuevo);
                lista.Add(creado);

                listaCosilla.ItemsSource = null;
                listaCosilla.ItemsSource = lista;

                await DisplayAlert("OK", "Registro insertado.", "OK");
                Limpiar();
            }
            catch
            {
                await DisplayAlert("Error", "Datos inválidos.", "OK");
            }
        }

        private async void Actualizar_Clicked(object sender, EventArgs e)
        {
            var seleccionados = lista.Where(x => x.Seleccionado).ToList();

            if (!seleccionados.Any())
            {
                await DisplayAlert("Aviso", "No hay seleccionados.", "OK");
                return;
            }

            foreach (var item in seleccionados)
            {
                if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                    item.nombre = txtNombre.Text;


                item.activo = swActivo.IsToggled;

                if (!string.IsNullOrWhiteSpace(txtPrecio.Text))
                    item.precio = decimal.Parse(txtPrecio.Text);

                if (!string.IsNullOrWhiteSpace(txtCodigo.Text))
                    item.codigo = int.Parse(txtCodigo.Text);

                await service.Actualizar(item);
            }
            await DisplayAlert("OK", "Actualizados correctamente.", "OK");
            Cargar();
            Limpiar();
        }
        private async void Borrar_Clicked(object sender, EventArgs e)
        {
            var seleccionados = lista.Where(x => x.Seleccionado).ToList();

            if (!seleccionados.Any())
            {
                await DisplayAlert("Aviso", "No hay seleccionados.", "OK");
                return;
            }

            foreach (var item in seleccionados)
            {
                await service.Borrar(item.id);
                lista.Remove(item);
            }

            listaCosilla.ItemsSource = null;
            listaCosilla.ItemsSource = lista;

            await DisplayAlert("OK", "Eliminados correctamente.", "OK");
        }

        private void Buscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filtrar();
        }


        private void Filtrar()
        {
            var nombre = txtBuscarNombre.Text?.ToLower() ?? "";
            var codigo = txtBuscarCodigo.Text ?? "";
            var precioMin = txtBuscarPrecioMin.Text ?? "";

            var q = lista.AsEnumerable();

            if (!string.IsNullOrEmpty(nombre))
                q = q.Where(x => x.nombre.ToLower().Contains(nombre));

            if (int.TryParse(codigo, out int cod))
                q = q.Where(x => x.codigo.ToString().StartsWith(codigo));

            if (decimal.TryParse(precioMin, out decimal pmin))
                q = q.Where(x => x.precio >= pmin);

            listaCosilla.ItemsSource = q.ToList();
        }

        private void Limpiar()
        {
            txtNombre.Text = "";
            txtPrecio.Text = "";
            txtCodigo.Text = "";
            swActivo.IsToggled = false;
        }


        

    }
}
