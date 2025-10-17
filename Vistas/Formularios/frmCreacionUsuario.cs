using Modelos;
using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class frmCreacionUsuario : Form
    {
        private int id_Usuario;
        public frmCreacionUsuario()
        {
            InitializeComponent();
            MostrarUsuario();
            MostrarRol();
            RedondearPanel(pnlBienvenida, 40);
            dgvUsuarios.ScrollBars = ScrollBars.Both;
            lblEstadoUsuario.Visible = false;
            rbnActivo.Visible = false;
            rbnActivo.Checked = true;
            rbnInactivo.Visible = false;

           
        }
        private void RedondearPanel(Panel panel, int radio)
        {
            //Creamos un objeto de tipo GraphicsPath
            GraphicsPath path = new GraphicsPath();
            //Dibujamos la figura
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radio, radio), 180, 90);
            path.AddArc(new Rectangle(panel.Width - radio, 0, radio, radio), 270, 90);
            path.AddArc(new Rectangle(panel.Width - radio, panel.Height - radio, radio, radio), 0, 90);
            path.AddArc(new Rectangle(0, panel.Height - radio, radio, radio), 90, 90);
            path.CloseFigure();
            panel.Region = new Region(path);
        }

        private void frmCreacionUsuario_Load(object sender, EventArgs e)
        {
            MostrarUsuario();
        }

        private void MostrarUsuario()
        {
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = Usuario.CargarUsuario();
        }


        //Metodo para mostrar las opciones del comboBox Rol\
        private void MostrarRol()
        {
            cmbRol.DataSource = null;
            cmbRol.DataSource = Rol.CargarRol();
            cmbRol.DisplayMember = "nombreRol";
            cmbRol.ValueMember = "idRol";
            cmbRol.SelectedIndex = -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbRol.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtUsuario.Text) && !string.IsNullOrWhiteSpace(txtClave.Text))
            {
                Usuario user = new Usuario();
                user.NombreUsuario = txtUsuario.Text;
                user.Clave = BCrypt.Net.BCrypt.HashPassword(txtClave.Text);

                if (rbnActivo.Checked == true)
                {
                    user.EstadoUsuario = false;
                }
                else
                {
                    user.EstadoUsuario = true;
                }
                user.Id_Rol = Convert.ToInt32(cmbRol.SelectedValue);
                user.PrimerLogin = 0;

                if (user.InsertarUsuario() == true)
                {

                    MessageBox.Show("El usuario se ha agregado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarUsuario();
                }
            }
            else
            {
                MessageBox.Show("Por favor, asegurese de llenar todos los campos", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtClave.Text = "";
            txtBuscar.Text = "";
            cmbRol.SelectedIndex = -1;
            lblEstadoUsuario.Visible = false;
            rbnActivo.Visible = false;
            rbnActivo.Checked = true;
            rbnInactivo.Visible = false;
            txtClave.ReadOnly = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Contar solo filas reales (excluye la fila "nueva" si AllowUserToAddRows = true)
            int filasReales = dgvUsuarios.Rows.Cast<DataGridViewRow>()
                                .Count(r => !r.IsNewRow);

            if (filasReales <= 1)
            {
                MessageBox.Show("No se puede eliminar el único usuario del sistema.", "Acción no permitida",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar selección válida
            if (dgvUsuarios.CurrentRow == null || dgvUsuarios.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un usuario válido antes de eliminar.", "No seleccionado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener y validar ID seleccionado
            object cellVal = dgvUsuarios.CurrentRow.Cells[0].Value;
            if (cellVal == null)
            {
                MessageBox.Show("El registro seleccionado no tiene ID válido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Parse seguro
            if (!int.TryParse(cellVal.ToString().Trim(), out int idSeleccionado))
            {
                MessageBox.Show("El ID del registro seleccionado no es válido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Asegurarse que id_Usuario sea int (si no lo es, intenta convertir)
            int idActual;
            try
            {
                idActual = id_Usuario; // si id_Usuario ya es int
            }
            catch
            {
                // Si id_Usuario es string u otro tipo, intenta parsear
                if (!int.TryParse(id_Usuario.ToString(), out idActual))
                {
                    MessageBox.Show("El ID del usuario actual no es válido.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Evitar eliminarse a sí mismo
            if (idSeleccionado == idActual)
            {
                MessageBox.Show("Lo sentimos, no se puede eliminar a sí mismo.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirmación y eliminación
            string registroEliminar = dgvUsuarios.CurrentRow.Cells[1].Value?.ToString() ?? "(sin nombre)";
            DialogResult respuesta = MessageBox.Show(
                $"¿Quieres eliminar este registro?\n{registroEliminar}",
                "Eliminando un registro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Usuario usuario = new Usuario();
                if (usuario.EliminarUsuario(idSeleccionado))
                {
                    MessageBox.Show($"Registro Eliminado\n{registroEliminar}", "Eliminado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarUsuario(); // refrescar
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el registro. Revisa la operación.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Registro no eliminado", "No seleccionado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private void dgvUsuarios_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                txtUsuario.Text = dgvUsuarios.CurrentRow.Cells[1].Value.ToString();
                cmbRol.Text = dgvUsuarios.CurrentRow.Cells[2].Value.ToString();
                lblEstadoUsuario.Visible = true;
                rbnActivo.Visible = true;
                rbnInactivo.Visible = true;
                if (dgvUsuarios.CurrentRow.Cells[3].Value.ToString() == "ACTIVO")
                {
                    rbnActivo.Checked = true;
                }
                else
                {
                    rbnInactivo.Checked = true;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Intenta de nuevo!"+ex, "Error");
            }

            txtClave.ReadOnly = true;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (cmbRol.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                Usuario usuario = new Usuario();
                usuario.NombreUsuario = txtUsuario.Text;
                usuario.Id_Rol = Convert.ToInt32(cmbRol.SelectedValue);
                
                if (rbnActivo.Checked == true)
                {
                    usuario.EstadoUsuario = false;
                }
                else
                {
                    usuario.EstadoUsuario = true;
                }
                if (dgvUsuarios.CurrentRow == null)
                {
                    MessageBox.Show("Asegúrese de seleccionar un registro", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    usuario.IdUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells[0].Value.ToString());
                }

                string registroEditar = dgvUsuarios.CurrentRow.Cells[1].Value?.ToString();
                DialogResult respuesta = MessageBox.Show("¿Quieres editar este registro?\n" + registroEditar,
                                                          "Editar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    if (usuario.ActualizarUsuario() == true)
                    {
                        MostrarUsuario();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo editar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    return;
                }
                
            }
                
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = Usuario.BuscarUsuario(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtBuscar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            txtBuscar.ForeColor = Color.Black;
        }

        #region Validaciones
        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (!char.IsLetter(c) && c != '@' && c != '_' && c != '.' && c != ' ' && c != (char)Keys.Back)
            {
                MessageBox.Show("Solo se permiten letras, @, guion bajo, punto y espacio", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (!char.IsLetterOrDigit(c) && c != '@' && c != '_' && c != '.' && c != '-' && c != (char)Keys.Back)
            {
                MessageBox.Show("Solo se permiten letras, números, @, guion bajo, punto y guion", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        private void txtClave_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;
            if (!char.IsLetterOrDigit(c) && c != '@' && c != '_' && c != '.' && c != '!' && c != '#' && c != '$' && c != '%' && c != '&' && c != '*' && c != (char)Keys.Back)
            {
                MessageBox.Show("Solo se permiten letras, números y caracteres especiales (@ _ . ! # $ % & *)",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }
        #endregion

        private void btnManuales_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show(
       "¿Qué manual quieres abrir?\n\nSí = Manual Técnico\nNo = Manual de Usuario",
       "Abrir Manual",
       MessageBoxButtons.YesNoCancel,
       MessageBoxIcon.Question);

            if (opcion == DialogResult.Yes)
            {
                AbrirManual("Manual_Tecnico.pdf");
            }
            else if (opcion == DialogResult.No)
            {
                AbrirManual("Manual_Usuario.pdf");
            }
        }

        private void AbrirManual(string nombreArchivo)
        {
            string ruta = Path.Combine(Application.StartupPath, "Manuales", nombreArchivo);

            if (File.Exists(ruta))
            {
                Process.Start(ruta); // abre el PDF con el lector predeterminado
            }
            else
            {
                MessageBox.Show($"No se encontró el archivo {nombreArchivo} en la carpeta Manuales.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmCreacionUsuario_Resize(object sender, EventArgs e)
        {
            RedondearPanel(pnlBienvenida, 40);
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblAyuda_Click(object sender, EventArgs e)
        {

        }

        private void lblAyuda_Click_1(object sender, EventArgs e)
        {
            frmManuales manuales = new frmManuales();
            manuales.Show();

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
