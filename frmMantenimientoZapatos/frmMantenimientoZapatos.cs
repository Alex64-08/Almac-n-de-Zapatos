using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmMantenimientoZapatos
{
    public partial class frmMantenimientoZapatos : Form
    {
        public frmMantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void frmMantenimientoZapatos_Load(object sender, EventArgs e)
        {
            caragarEspecialidad();
            cargarZapatos();
        }

        private void cargarZapatos()
        {
            //--Pestaña 1-------------------------------------------------------------------------//

            dgvProductos1.DataSource = null;
            dgvProductos1.DataSource = Zapato.cargarZapato();

            //--Pestaña 2-------------------------------------------------------------------------//

            dtgProductos2.DataSource = null;
            dtgProductos2.DataSource = Zapato.cargarZapato();
        }

        //crear metodo caragar especialidad o categoria

        private void caragarEspecialidad()
        {
            //--Pestaña 1-----------------------------------------------------------------------------//

            cmbCategoria.DataSource = null;
            cmbCategoria.DataSource = Categoria.cargarCategoria();

            //displayMember

            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "Id";
            cmbCategoria.SelectedIndex = -1; // No seleccionar nada por defecto

            //--Pestaña 2-----------------------------------------------------------------------------//

            cmbCategoria2.DataSource = null;
            cmbCategoria2.DataSource = Categoria.cargarCategoria();

            //displayMember

            cmbCategoria2.DisplayMember = "Nombre";
            cmbCategoria2.ValueMember = "Id";
            cmbCategoria2.SelectedIndex = -1; // No seleccionar nada por defecto
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Zapato zapato = new Zapato();
                if(txtNombreZapato.Text == string.Empty)
                {
                    MessageBox.Show("El campo Nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    zapato.Nombre = txtNombreZapato.Text;
                }

                if (txtPrecio.Text == string.Empty || double.Parse(txtPrecio.Text) <= 0)
                {
                    MessageBox.Show("El campo Precio no puede estar vacío o contener valores negativos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    zapato.Precio = double.Parse(txtPrecio.Text);
                }
                zapato.FechaCreacion = dtpFechaRegistro.Value;

                if (cmbCategoria.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar una categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    zapato.CategoriaId = Convert.ToInt32(cmbCategoria.SelectedValue.ToString());
                }
                    
                zapato.ImagenURL = "";

                zapato.insertarZapato();
                cargarZapatos();
                LimpiarCampos();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el zapato: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Zapato zapatoEliminar = new Zapato();
            int id = int.Parse(dgvProductos1.CurrentRow.Cells[0].Value.ToString());
            string registroEliminar = dgvProductos1.CurrentRow.Cells[1].Value.ToString();

            DialogResult respuesta = MessageBox.Show($"¿Estás seguro de eliminar el registro: {registroEliminar}?", "Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                if (zapatoEliminar.eliminarZapato(id))
                {
                    MessageBox.Show("Registro eliminado exitosamente.", "Eliminación Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarZapatos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Zapato zapatoActualizar = new Zapato();
            if (txtNombreZapato2.Text == string.Empty)
            {
                MessageBox.Show("El campo Nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                zapatoActualizar.Nombre = txtNombreZapato2.Text;
            }

            if (txtPrecio2.Text == string.Empty || double.Parse(txtPrecio2.Text) <= 0)
            {
                MessageBox.Show("El campo Precio no puede estar vacío o contener valores negativos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                zapatoActualizar.Precio = double.Parse(txtPrecio2.Text);
            }

            zapatoActualizar.ZapatoId = int.Parse(dtgProductos2.CurrentRow.Cells[0].Value.ToString());
            zapatoActualizar.FechaCreacion = dtpFechaRegistro2.Value;

            if (cmbCategoria2.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                zapatoActualizar.CategoriaId = Convert.ToInt32(cmbCategoria2.SelectedValue.ToString());
            }


            if (zapatoActualizar.actualizarZapato() == true)
            {
                MessageBox.Show("Registro ha sido actualizado exitosamente.", "Actualización Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarZapatos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Error al actualizar el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProductos1_DoubleClick(object sender, EventArgs e)
        {

        }

        private void dtgProductos2_DoubleClick(object sender, EventArgs e)
        {
            txtNombreZapato2.Text = dtgProductos2.CurrentRow.Cells[1].Value.ToString();
            txtPrecio2.Text = dtgProductos2.CurrentRow.Cells[2].Value.ToString();
        }

        public void LimpiarCampos()
        {
            txtNombreZapato.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            cmbCategoria.SelectedIndex = -1; // No seleccionar nada por defecto
            dtpFechaRegistro.Value = DateTime.Now;
            txtNombreZapato2.Text = string.Empty;
            txtPrecio2.Text = string.Empty;
            cmbCategoria2.SelectedIndex = -1; // No seleccionar nada por defecto
            dtpFechaRegistro2.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if(txtBuscar.Text.Trim() == string.Empty)
            {
                cargarZapatos();
            }
            else
            {
                try
                {
                    dtgProductos2.DataSource = null;
                    dtgProductos2.DataSource = Zapato.Buscar(txtBuscar.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar el zapato: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }


    }
}
