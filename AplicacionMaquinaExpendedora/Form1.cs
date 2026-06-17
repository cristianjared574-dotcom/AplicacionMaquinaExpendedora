using Maquina_expendedora.Expendedora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicacionMaquinaExpendedora
{
    public partial class frmPrincipal : Form
    {
        private Productos producto1;
        private Productos producto2;
        private Productos producto3;
        private Productos producto4;
        private float TotalPagar = 0;

        public frmPrincipal()
        {
            InitializeComponent();
            dgvProductos.CurrentCell = null;
            producto1 = new Productos("Coca-Cola", 22.00f, 30);
            producto2 = new Productos("Pepsi", 18.40f, 25);
            producto3 = new Productos("Gansito", 10.30f, 15);
            producto4 = new Productos("Sabritas", 19.00f, 20);

            MostrarProductos();
        }
        private void MostrarProductos()
        { 
            dgvProductos.Rows.Clear();
            dgvProductos.Rows.Add(producto1.nombre_producto,producto1.precio,producto1.Existencia);
            dgvProductos.Rows.Add(producto2.nombre_producto,producto2.precio,producto2.Existencia);
            dgvProductos.Rows.Add(producto3.nombre_producto,producto3.precio,producto3.Existencia);
            dgvProductos.Rows.Add(producto4.nombre_producto,producto4.precio,producto4.Existencia);

            dgvProductos.ClearSelection();
            cmbProducto.Focus();
        }
        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            //hacen que no se seleccione automaticamente la celda y solo muestre los valores
            dgvProductos.ClearSelection();
            cmbProducto.Focus();
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            string NombreProducto = cmbProducto.Text.Trim();
            int cantidad = int.Parse(txtCantidad.Text.Trim());

            string mensaje = "";
            //producto 1
            if (NombreProducto == producto1.nombre_producto)
            {
                if (cantidad > producto1.Existencia)
                {
                    MessageBox.Show(
                        "No hay suficiente existencia para completar la compra.",
                        "Sin Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;

                }
                mensaje = producto1.comprar_producto(cantidad);
                TotalPagar += cantidad * producto1.precio;
            }
            //producto 2
            else if (NombreProducto == producto2.nombre_producto)
            {
                if (cantidad > producto2.Existencia)
                {
                    MessageBox.Show(
                        "No hay suficiente existencia para completar la compra.",
                        "Sin Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                mensaje = producto2.comprar_producto(cantidad);
                TotalPagar += cantidad * producto2.precio;
            }
            //producto 3
            else if (NombreProducto == producto3.nombre_producto)
            {
                if (cantidad > producto3.Existencia)
                {
                    MessageBox.Show(
                        "No hay suficiente existencia para completar la compra.",
                        "Sin Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                mensaje = producto3.comprar_producto(cantidad);
                TotalPagar += cantidad * producto3.precio;
            }
            //producto 4
            else if (NombreProducto == producto4.nombre_producto)
            {
                if (cantidad > producto4.Existencia)
                {
                    MessageBox.Show(
                        "No hay suficiente existencia para completar la compra.",
                        "Sin Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                mensaje = producto4.comprar_producto(cantidad);
                TotalPagar += cantidad * producto4.precio;
            }
            lblTotalPagar.Text = "Total a pagar: " + TotalPagar;
            listProductoAgregados.Items.Add(mensaje);
            MostrarProductos();
            LimpiarComponentes();
        }
        public void LimpiarComponentes()
        {
            txtCantidad.Clear();
            cmbProducto.SelectedIndex = -1;
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvProductos.ClearSelection();
        }


    }
}
