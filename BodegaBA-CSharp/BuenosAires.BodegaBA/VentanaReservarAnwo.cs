using System;
using System.Windows.Forms;
using BuenosAires.Model;
using BuenosAires.Model.Utiles;

namespace BuenosAires.BodegaBA
{
    public partial class VentanaReservarAnwo : Form
    {
        private string cuenta;

        public VentanaReservarAnwo(string cuenta)
        {
            InitializeComponent();
            this.cuenta = cuenta;
            this.Text = $"Reservar Productos ANWO - Usuario: {cuenta}";

            // Configurar columnas
            dataGridView1.ConfigurarDataGridView(
                  "nroserieanwo:N° Serie, "
                + "nomprodanwo:Producto, "
                + "precioanwo:Precio, "
                + "reservado:Reservado"
            );

            // Eventos
            btnSalir.Click += Volver;
            dataGridView1.CellClick += DataGridView1_CellClick;

            // Cargar datos
            CargarProductos();
            this.CentrarVentana();
        }

        private void CargarProductos()
        {
            var sc = new ScAnwo();
            sc.ConsultarProductosDisponibles();
            dataGridView1.DataSource = sc.ListaProductos;
            dataGridView1.RefrescarYajustar();

            // Agregar botón si aún no existe
            if (!dataGridView1.Columns.Contains("btnReservar"))
            {
                var btnReservar = new DataGridViewButtonColumn
                {
                    HeaderText = "Opciones",
                    Name = "btnReservar",
                    Text = "Reservar",
                    UseColumnTextForButtonValue = true
                };
                dataGridView1.Columns.Add(btnReservar);
            }

            if (sc.ListaProductos.Count == 0)
            {
                this.MensajeInfo("No se encontraron productos disponibles.");
            }

            if (sc.JsonAnwo == "" || sc.ListaProductos == null)
            {
                this.MensajeInfo("Error al cargar los productos ANWO.");
            }
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columna = dataGridView1.Columns[e.ColumnIndex].Name;
            string nroSerieAnwo = dataGridView1.Rows[e.RowIndex].Cells["nroserieanwo"].Value.ToString();
            string estadoActual = dataGridView1.Rows[e.RowIndex].Cells["reservado"].Value.ToString();

            var sc = new ScAnwo();

            if (columna == "btnReservar")
            {
                if (estadoActual == "S")
                {
                    this.MensajeInfo("El producto ya está reservado.");
                    return;
                }

                sc.ReservarProducto(nroSerieAnwo);
                CargarProductos(); // Refresca la tabla

                if (!string.IsNullOrEmpty(sc.Mensaje))
                    this.MensajeInfo(sc.Mensaje);
            }
        }

        private void Volver(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
