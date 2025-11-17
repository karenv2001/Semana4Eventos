using System.Drawing;
using System.Windows.Forms;

namespace InventarioEventos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblNombre;
        private Label lblCantidad;
        private Label lblPrecio;
        private TextBox txtNombre;
        private TextBox txtCantidad;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnEditar;
        private ListBox listProductos;
        private Label lblTotal;
        private Label lblEstado;
        private Panel panelImagen;
        private Button btnIniciarTimer;
        private Label lblHora;
        private Timer relojTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblNombre = new Label();
            this.lblCantidad = new Label();
            this.lblPrecio = new Label();
            this.txtNombre = new TextBox();
            this.txtCantidad = new TextBox();
            this.txtPrecio = new TextBox();
            this.btnAgregar = new Button();
            this.btnEditar = new Button();
            this.listProductos = new ListBox();
            this.lblTotal = new Label();
            this.lblEstado = new Label();
            this.panelImagen = new Panel();
            this.btnIniciarTimer = new Button();
            this.lblHora = new Label();
            this.relojTimer = new Timer(this.components);

            this.SuspendLayout();

            // Form
            this.BackColor = Color.MistyRose;
            this.ClientSize = new Size(800, 450);
            this.Text = "Inventario Rosa Pastel";

            // Labels
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(30, 30);

            lblCantidad.Text = "Cantidad:";
            lblCantidad.Location = new Point(30, 80);

            lblPrecio.Text = "Precio:";
            lblPrecio.Location = new Point(30, 130);

            // TextBoxes
            txtNombre.Location = new Point(120, 25);
            txtNombre.Width = 150;

            txtCantidad.Location = new Point(120, 75);
            txtCantidad.Width = 150;

            txtPrecio.Location = new Point(120, 125);
            txtPrecio.Width = 150;

            // Botón Agregar
            btnAgregar.Text = "Agregar";
            btnAgregar.BackColor = Color.LightPink;
            btnAgregar.Location = new Point(300, 30);
            btnAgregar.Click += btnAgregar_Click;

            // Botón Editar
            btnEditar.Text = "Editar";
            btnEditar.BackColor = Color.LightPink;
            btnEditar.Location = new Point(300, 80);
            btnEditar.Click += btnEditar_Click;

            // Lista de productos
            listProductos.Location = new Point(30, 200);
            listProductos.Size = new Size(340, 200);
            listProductos.SelectedIndexChanged += listProductos_SelectedIndexChanged;

            // Panel de Imagen (DragDrop)
            panelImagen.Location = new Point(400, 30);
            panelImagen.Size = new Size(350, 250);
            panelImagen.BorderStyle = BorderStyle.FixedSingle;
            panelImagen.BackColor = Color.LightPink;

            // Label Estado
            lblEstado.Text = "Estado: Esperando...";
            lblEstado.Location = new Point(30, 170);
            lblEstado.AutoSize = true;
            lblEstado.Cursor = Cursors.Hand;

            // Timer Button
            btnIniciarTimer.Text = "Iniciar Reloj";
            btnIniciarTimer.BackColor = Color.LightPink;
            btnIniciarTimer.Location = new Point(400, 300);

            lblHora.Text = "--:--:--";
            lblHora.Location = new Point(700, 10);

            // Total
            lblTotal.Location = new Point(30, 410);
            lblTotal.Text = "Total inventario: $0.00";

            // Agregar controles
            this.Controls.Add(lblNombre);
            this.Controls.Add(lblCantidad);
            this.Controls.Add(lblPrecio);
            this.Controls.Add(txtNombre);
            this.Controls.Add(txtCantidad);
            this.Controls.Add(txtPrecio);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(btnEditar);
            this.Controls.Add(listProductos);
            this.Controls.Add(lblTotal);
            this.Controls.Add(lblEstado);
            this.Controls.Add(btnIniciarTimer);
            this.Controls.Add(lblHora);
            this.Controls.Add(panelImagen);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
