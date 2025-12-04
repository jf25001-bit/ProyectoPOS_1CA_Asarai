using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoPOS_1CA_A.CapaNegocio;

namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    public partial class FrmCategoria : Form
    {
        CategoriaBLL bll = new CategoriaBLL();

        int categoriaID = 0;  // Guarda el ID seleccionado
        string Modo = "Nuevo"; // Nuevo o Editar

        public FrmCategoria()
        {
            InitializeComponent();
        }

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            CargarDatos();
            HabilitarBotones();
        }

        //METODO PARA HABILITAR BOTONES EDITAR Y ELIMINAR
        private void HabilitarBotones()
        {
            btnAgregar.Enabled = true;
            btnDesaparecer.Enabled = false;
            dgvCategoria.ClearSelection();
            dgvCategoria.SelectionChanged += (s, e) =>
            {
                bool filaSeleccionada = dgvCategoria.SelectedRows.Count > 0;
                btnModificar.Enabled = filaSeleccionada;
                btnDesaparecer.Enabled = filaSeleccionada;
            };
        }


        private void CargarDatos()
        {
            dgvCategoria.DataSource = bll.Listar();
            dgvCategoria.ClearSelection();
            categoriaID = 0;   // Reiniciar ID seleccionado

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Si clickeamos una fila válida
            if (e.RowIndex >= 0)
            {
                categoriaID = Convert.ToInt32(dgvCategoria.Rows[e.RowIndex].Cells["id"].Value);

            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvCategoria.DataSource = bll.Buscar(dgvBuscar.Text);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;
            }
            FrmCategoriaGestion Frm = new FrmCategoriaGestion();
            // MODO EDITAR
            Frm.Modo = "Editar";
            Frm.id = categoriaID;

            // Pasar información desde el DGV
            Frm.NombreCategoria = dgvCategoria.CurrentRow.Cells["NombreCategoria"].Value.ToString();
            Frm.Descripcion = dgvCategoria.CurrentRow.Cells["Descripcion"].Value.ToString();

            Frm.ShowDialog();
            CargarDatos();

        }

        private void btnEliminar_Click(object sender, EventArgs e)


        {
            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;

            }
            // Abrir formulario de eliminación
            FrmCategoriaEliminar Frm = new FrmCategoriaEliminar();

            Frm.id = categoriaID;
            Frm.NombreCategoria = dgvCategoria.CurrentRow.Cells["NombreCategoria"].Value.ToString();
            Frm.Descripcion = dgvCategoria.CurrentRow.Cells["Descripcion"].Value.ToString();

            Frm.ShowDialog();
            CargarDatos();

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;
            }
            FrmCategoriaGestion frm = new FrmCategoriaGestion();
           

        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;

            }
            // Abrir formulario de eliminación
            FrmCategoriaEliminar Frm = new FrmCategoriaEliminar();

            Frm.id = categoriaID;
            Frm.NombreCategoria = dgvCategoria.CurrentRow.Cells["NombreCategoria"].Value.ToString();
            Frm.Descripcion = dgvCategoria.CurrentRow.Cells["Descripcion"].Value.ToString();

            Frm.ShowDialog();
            CargarDatos();

        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            dgvCategoria.DataSource = bll.Buscar(dgvBuscar.Text);
        }

        private void dgvCategoria_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            // Si clickeamos una fila válida
            if (e.RowIndex >= 0)
            {
                categoriaID = Convert.ToInt32(dgvCategoria.Rows[e.RowIndex].Cells["id"].Value);

            }
        }


        private void btnPrueba_Click(object sender, EventArgs e)
        {
            FrmCategoriaGestion Frm = new FrmCategoriaGestion(); //Aca dará error hasta que construyamos el Formulario llamado  FrmCategoriaGestion

            // MODO CREAR NUEVA CATEGORIA
            Frm.Modo = "Agregar"; //definimos por defecto que sea “nuevo”
            Frm.id = 0; //Guardara el Id que traigamos  del FrmCategoriaGestion

            Frm.ShowDialog();  // Abrir como modal
            CargarDatos();     // Refrescar al cerrar
        }

        private void btnEliminar_Click_2(object sender, EventArgs e)
        {
            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;

            }
            // Abrir formulario de eliminación
            FrmCategoriaEliminar Frm = new FrmCategoriaEliminar();

            Frm.id = categoriaID;
            Frm.NombreCategoria = dgvCategoria.CurrentRow.Cells["Nombre"].Value.ToString();
            Frm.Descripcion = dgvCategoria.CurrentRow.Cells["Descripcion"].Value.ToString();

            Frm.ShowDialog();
            CargarDatos();

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {

            FrmCategoriaGestion Frm = new FrmCategoriaGestion(); //Aca dará error hasta que construyamos el Formulario llamado  FrmCategoriaGestion

            // MODO CREAR NUEVA CATEGORIA
            Frm.Modo = "Nuevo"; //definimos por defecto que sea “nuevo”
            Frm.id = 0; //Guardara el Id que traigamos  del FrmCategoriaGestion

            Frm.ShowDialog();  // Abrir como modal
            CargarDatos();     // Refrescar al cerrar

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;
            }
            FrmCategoriaGestion Frm = new FrmCategoriaGestion();
            // MODO EDITAR
            Frm.Modo = "Editar";
            Frm.id = categoriaID;

            // Pasar información desde el DGV
            Frm.NombreCategoria = dgvCategoria.CurrentRow.Cells["Nombre"].Value.ToString();
            Frm.Descripcion = dgvCategoria.CurrentRow.Cells["Descripcion"].Value.ToString();

            Frm.ShowDialog();
            CargarDatos();

        }

        private void btnDesaparecer_Click(object sender, EventArgs e)
        {
            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;

            }
            // Abrir formulario de eliminación
            FrmCategoriaEliminar Frm = new FrmCategoriaEliminar();

            Frm.id = categoriaID;
            Frm.NombreCategoria = dgvCategoria.CurrentRow.Cells["NombreCategoria"].Value.ToString();
            Frm.Descripcion = dgvCategoria.CurrentRow.Cells["Descripcion"].Value.ToString();

            Frm.ShowDialog();
            CargarDatos();

        }

        private void btnPrueba_Click_1(object sender, EventArgs e)
        {
            FrmCategoriaGestion Frm = new FrmCategoriaGestion(); //Aca dará error hasta que construyamos el Formulario llamado  FrmCategoriaGestion

            // MODO CREAR NUEVA CATEGORIA
            Frm.Modo = "Nuevo"; //definimos por defecto que sea “nuevo”
            Frm.id = 0; //Guardara el Id que traigamos  del FrmCategoriaGestion

            Frm.ShowDialog();  // Abrir como modal
            CargarDatos();     // Refrescar al cerrar
        }

        private void btnModificar_Click_2(object sender, EventArgs e)
        {

            if (categoriaID == 0)
            {
                MessageBox.Show("Seleccione una categoría",
                   "Información",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                return;
            }
            FrmCategoriaGestion frm = new FrmCategoriaGestion();
            // MODO EDITAR
            frm.Modo = "Editar";
            frm.id = categoriaID;

            // Pasar información desde el DGV
            frm.NombreCategoria = dgvCategoria.CurrentRow.Cells["NombreCategoria"].Value.ToString();
            frm.Descripcion = dgvCategoria.CurrentRow.Cells["Descripcion"].Value.ToString();

            frm.ShowDialog();
            CargarDatos();

        }

        

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmCategoriaGestion frm = new FrmCategoriaGestion(); //Aca dará error hasta que construyamos el Formulario llamado  FrmCategoriaGestion

            // MODO CREAR NUEVA CATEGORIA
            frm.Modo = "Nuevo"; //definimos por defecto que sea “nuevo”
            frm.id = 0; //Guardara el Id que traigamos  del FrmCategoriaGestion

            frm.ShowDialog();  // Abrir como modal
            CargarDatos();     // Refrescar al cerrar

        }
    }
}