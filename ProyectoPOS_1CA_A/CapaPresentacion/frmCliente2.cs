using ProyectoPOS_1CA_A.CapaNegocio;
using ProyectoPOS_1CA_A.CapaDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoPOS_1CA_A.CapaEntidades;


namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    public partial class frmCliente2 : Form
    { int clienteid = 0;

        ClienteBLL bll = new ClienteBLL();//crea una instancia de la capa negocio
        public frmCliente2()
        {
            InitializeComponent();
            this.dgvClientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClientes_CellContentClick);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        public void frmCliente_Load(object sender, EventArgs e)

        {
            CargarDatos();

        }
        void Limpiar() {
            txtNombre.Clear();
            txtDui.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            chkActivo.Checked = true;

            clienteid = 0;
        }



        public void CargarDatos()
        {
            //obtener los datos desde la BLL - DAL - BD
            dgvClientes.DataSource = bll.Listar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {

                Cliente2 c = new Cliente2  //Si es sero es un nuevo registro si ya hay uno se modifica
                {
                    Id = clienteid,
                    Nombre = txtNombre.Text,
                    Dui = txtDui.Text,
                    Telefono = txtTelefono.Text,
                    Correo = txtCorreo.Text,
                    Estado = chkActivo.Checked
                };

                int id = bll.Guardar(c);
                MessageBox.Show("cliente guardado con exito", "Modifcacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                Limpiar();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteid == 0)
            {

                MessageBox.Show("seleccione un cliente para eliminar.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;

            }

            if (MessageBox.Show("Seleccione un cliente para eliminar", "confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bll.Eliminar(clienteid);


                CargarDatos();

                Limpiar();

            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0) {

                clienteid = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["Id"].Value);
                txtNombre.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["NombreCompleto"].Value);
                txtDui.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["Dui"].Value);
                txtCorreo.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["CorreoC"].Value);
                txtTelefono.Text = Convert.ToString(dgvClientes.Rows[e.RowIndex].Cells["Telefono"].Value);
                chkActivo.Checked = Convert.ToBoolean(dgvClientes.Rows[e.RowIndex].Cells["Estado"].Value);
                
            }

        }

        private void txtNombreTelefono_TextChanged(object sender, EventArgs e)
        {
            dgvClientes.DataSource = bll.Buscar(txtNombreTelefono.Text);
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
    }
