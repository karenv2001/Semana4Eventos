using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace InventarioEventos
{
    public partial class Form1 : Form
    {
        // Lista para almacenar productos
        List<Producto> inventario = new List<Producto>();

        public Form1()
        {
            InitializeComponent();

            // Documentación:
            // Uso de operadores += para agregar handlers de eventos
            // Uso de expresiones lambda para simplificar código

            txtCantidad.KeyPress += (s, e) =>
            {
                // Validación: solo números
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            txtPrecio.KeyPress += (s, e) =>
            {
                // Validación: solo números y un punto decimal
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsDigit(e.KeyChar) &&
                    e.KeyChar != '.')
                    e.Handled = true;
            };

            // Label cambia al hacer clic
            lblEstado.Click += (s, e) =>
            {
                lblEstado.Text = "Estado: Se hizo clic ✔";
            };

            // Configurar DragDrop
            panelImagen.AllowDrop = true;
            panelImagen.DragEnter += Panel_DragEnter;
            panelImagen.DragDrop += Panel_DragDrop;

            // Iniciar Timer y actualizar hora
            btnIniciarTimer.Click += (s, e) => relojTimer.Start();
            relojTimer.Tick += (s, e) =>
            {
                lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
            };
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtCantidad.Text == "" || txtPrecio.Text == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            inventario.Add(new Producto
            {
                Nombre = txtNombre.Text,
                Cantidad = int.Parse(txtCantidad.Text),
                Precio = double.Parse(txtPrecio.Text)
            });

            ActualizarLista();
            lblEstado.Text = "Estado: Producto agregado ✔";
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (listProductos.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int index = listProductos.SelectedIndex;

            inventario[index].Nombre = txtNombre.Text;
            inventario[index].Cantidad = int.Parse(txtCantidad.Text);
            inventario[index].Precio = double.Parse(txtPrecio.Text);

            ActualizarLista();
            lblEstado.Text = "Estado: Producto editado ✔";
        }

        private void ActualizarLista()
        {
            listProductos.Items.Clear();
            double total = 0;

            foreach (var p in inventario)
            {
                listProductos.Items.Add($"{p.Nombre} - Cant: {p.Cantidad} - Precio: ${p.Precio:F2}");
                total += p.Cantidad * p.Precio;
            }

            lblTotal.Text = $"Total inventario: ${total:F2}";
        }

        private void listProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listProductos.SelectedIndex == -1) return;

            Producto p = inventario[listProductos.SelectedIndex];
            txtNombre.Text = p.Nombre;
            txtCantidad.Text = p.Cantidad.ToString();
            txtPrecio.Text = p.Precio.ToString();
        }

        private void Panel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void Panel_DragDrop(object sender, DragEventArgs e)
        {
            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);
            Image img = Image.FromFile(archivos[0]);
            panelImagen.BackgroundImage = img;
            panelImagen.BackgroundImageLayout = ImageLayout.Zoom;

            lblEstado.Text = "Estado: Imagen cargada ✔";
        }
    }

    public class Producto
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }
    }
}
