using ProyectoPOS_1CA_A.CapaEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    public partial class FrmCliente : Form
    {
        public FrmCliente()
        {
            InitializeComponent();
        }
       
        public static List<Cliente> listaCliente = new List<Cliente>();

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (!listaCliente.Any())
            {// cada vez que se cargue el formulario, si la lista esta vacia,
             // se agregan los productos iniciales
                listaCliente.Add(new Cliente
                {
                    Id = 1,
                    Nombre = "juan fuentes",
                    Telefono = "72727921",

                });
                listaCliente.Add(new Cliente
                {
                    Id = 2,
                    Nombre = "anacleto rosa",
                    Telefono = "60302992",

                });
                listaCliente.Add(new Cliente
                {
                    Id = 3,
                    Nombre = "cesar portilla",
                    Telefono = "70628990",
                });
            }
            RefrescarGrid();

        }


        private void RefrescarGrid()
        {
            dgvClientes.DataSource = null; // Limpiar el DataSource antes de reasignarlo
            dgvClientes.DataSource = listaCliente; // Asignar la lista como DataSource
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
            }
            if (!Validaciones.EsEntero(txtTelefono.Text))
            {
                MessageBox.Show("La fecha de registro del cliente es obligatoria.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelefono.Focus();
                    return;
            }
            
    

        int nuevoId = listaCliente.Any() ? listaCliente.Max(x => x.Id) + 1 : 1;
            var p = new Cliente
            {
                Id = nuevoId,
                Nombre = txtNombre.Text,
                Telefono = (txtTelefono.Text)
            };

            listaCliente.Add(p);
            RefrescarGrid(); //refresca el datagrid
                             //Limpia los controles
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione un producto válido para eliminar.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //busco el producto en la lista
            var prod = listaCliente.FirstOrDefault(x => x.Id == id);
            //si lo encuentro, actualizo sus propiedades
            if (prod == null)
            {
                MessageBox.Show("Producto no encontrado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Validaciones identicas a las del boton guardar
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return;
            }//valida que el precio ingresado sea un decimal
            //Actualizar los campos en memoria
            prod.Nombre = txtNombre.Text.Trim();
            prod.Telefono =(txtTelefono.Text);
            MessageBox.Show("Cliente actualizado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefrescarGrid();//refrescar el datagridview
            LimpiarCampos();//limpiar los controles
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;
            //obtener el producto seleccionado
            txtId.Text = dgvClientes.CurrentRow.Cells["Id"].Value.ToString();
            txtNombre.Text = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();
            txtTelefono.Text = dgvClientes.CurrentRow.Cells["Telefono"].Value.ToString();

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {

                MessageBox.Show("seleccione un cliente valido para eliminar.", "error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var prod = listaCliente.FirstOrDefault(x => x.Id == id);
            if (prod == null)
            {

                MessageBox.Show("CLiente no encontrado.", "error",

                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("esta seguro de la informacion del cliente seleccionado?", "confirmar seleccion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                listaCliente.Remove(prod); //con remove eliminoel producto de la lista
                RefrescarGrid(); //refresca el datagridview
                LimpiarCampos(); //limpiar los controles
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }
    }
}



