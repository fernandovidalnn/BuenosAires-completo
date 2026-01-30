using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BuenosAires.BodegaBA
{
    public partial class VentanaPrincipal : Form
    {
        public VentanaPrincipal(string cuenta)
        {
            InitializeComponent();
            this.Text = $"Ventana¨Principal - Usuario: {cuenta}";
            this.StartPosition = FormStartPosition.CenterScreen;

            btnConsultar.Click += (sender, e) => EnviarProducto(cuenta);
            btnAdministrar.Click += (sender, e) => EnviarAdministrar(cuenta);
            btnReservar.Click += (sender, e) => EnviarReservar(cuenta);

        }

        private void EnviarProducto(string cuenta)
        {
            var ventana = new VentanaConsultar(cuenta);
            this.Hide();               // Oculta esta ventana
            ventana.ShowDialog();     // Bloquea hasta que se cierre la otra
            this.Close();             // Cierra esta ventana después
        }

        private void EnviarAdministrar(string cuenta)
        {
            var ventana = new VentanaGuiasDespacho(cuenta);
            this.Hide();
            var resultado = ventana.ShowDialog(); // Espera que se cierre
            if (resultado == DialogResult.OK)
            {
                this.Show(); // Solo vuelve a mostrar esta si "Volver" fue presionado
            }
            else
            {
                this.Close(); // Si no fue "Volver", cierra
            }
        }
        private void EnviarReservar(string cuenta)
        {
            var ventana = new VentanaReservarAnwo(cuenta);
            this.Hide();
            var resultado = ventana.ShowDialog();
            if (resultado == DialogResult.OK)
            {
                this.Show();
            }
            else
            {
                this.Close();
            }
        }

        private void VentanaPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}
