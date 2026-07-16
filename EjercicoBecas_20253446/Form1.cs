using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicoBecas_20253446
{
    public partial class Form1 : Form
    {
        string cadena = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
        public Form1()
        {
            InitializeComponent();
        }

        private void ActualizarEstado(string mensaje)
        {
            lblUsuario.Text = "Usuario: empleado.alcaldia";
            lblMensaje.Text = mensaje;
        }

        private bool ValidarFormulario(out string mensajeError)
        {
            List<string> errores = new List<string>();

            if (string.IsNullOrWhiteSpace(txtDui.Text)) errores.Add("DUI");
            if (string.IsNullOrWhiteSpace(txtNombres.Text)) errores.Add("Nombres");
            if (string.IsNullOrWhiteSpace(txtApellidos.Text)) errores.Add("Apellidos");
            if (string.IsNullOrWhiteSpace(txtTelefono.Text)) errores.Add("Teléfono");
            if (string.IsNullOrWhiteSpace(txtInstitucion.Text)) errores.Add("Institución");
            if (cmbTipoBeca.SelectedIndex < 0) errores.Add("Tipo de beca");

            if (!Regex.IsMatch(txtDui.Text, @"^\d{8}-\d$")) errores.Add("DUI (formato 00000000-0)");
            if (!Regex.IsMatch(txtTelefono.Text, @"^[67]\d{3}-\d{4}$")) errores.Add("Teléfono (debe iniciar con 6 o 7)");
            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) && !Regex.IsMatch(txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errores.Add("Correo inválido");

            int edad = DateTime.Today.Year - dtpNacimiento.Value.Year;
            if (dtpNacimiento.Value.Date > DateTime.Today.AddYears(-edad)) edad--;
            if (edad < 15 || edad > 30) errores.Add($"Edad fuera de rango (15-30). Edad: {edad}");

            if (txtPromedio.Value < 6.0m || txtPromedio.Value > 10.0m) errores.Add("Promedio (6.00 - 10.00)");
            if (txtIngreso.Value < 0 || txtIngreso.Value > 9999.99m) errores.Add("Ingreso (0 - 9999.99)");

            mensajeError = string.Join("\n", errores);
            return errores.Count == 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarEstado("Cargando...");
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    toolStripStatusLabel1.Text = "Conectado a: BECAS";
                    string query = "SELECT id_tipo, nombre, monto_mensual FROM tipos_beca WHERE activo = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    cmbTipoBeca.Items.Clear();
                    while (reader.Read())
                    {
                        cmbTipoBeca.Items.Add(new TipoBeca
                        {
                            Id = Convert.ToInt32(reader["id_tipo"]),
                            Texto = $"{reader["nombre"]} — ${reader["monto_mensual"]}/mes"
                        });
                    }
                }
                ActualizarEstado("Listo");
            }
            catch (Exception ex) { ActualizarEstado("Error"); MessageBox.Show(ex.Message); }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario(out string errores)) { MessageBox.Show("Corrige:\n" + errores); return; }

            string sexo = rbFemenino.Checked ? "F" : "M";
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    string query = @"INSERT INTO aspirantes (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, correo, institucion_estudio, promedio, ingreso_familiar, id_tipo) 
                                     VALUES (@dui, @nombres, @apellidos, @fnac, @sexo, @tel, @correo, @inst, @prom, @ingreso, @id_tipo)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@dui", txtDui.Text);
                        cmd.Parameters.AddWithValue("@nombres", txtNombres.Text);
                        cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text);
                        cmd.Parameters.AddWithValue("@fnac", dtpNacimiento.Value.Date);
                        cmd.Parameters.AddWithValue("@sexo", sexo);
                        cmd.Parameters.AddWithValue("@tel", txtTelefono.Text);
                        cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);
                        cmd.Parameters.AddWithValue("@inst", txtInstitucion.Text);
                        cmd.Parameters.AddWithValue("@prom", txtPromedio.Value);
                        cmd.Parameters.AddWithValue("@ingreso", txtIngreso.Value);
                        cmd.Parameters.AddWithValue("@id_tipo", ((TipoBeca)cmbTipoBeca.SelectedItem).Id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("¡Guardado!");
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627) { MessageBox.Show("DUI ya registrado."); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void tsbBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDui.Text)) { MessageBox.Show("Ingrese un DUI para buscar."); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    string query = "SELECT * FROM aspirantes WHERE dui = @dui";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@dui", txtDui.Text);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtNombres.Text = reader["nombres"].ToString();
                                txtApellidos.Text = reader["apellidos"].ToString();

                                if (reader["fecha_nacimiento"] != DBNull.Value)
                                    dtpNacimiento.Value = Convert.ToDateTime(reader["fecha_nacimiento"]);

                                string sexo = reader["sexo"].ToString();
                                rbFemenino.Checked = (sexo == "F");
                                rbMasculino.Checked = (sexo == "M");

                                txtTelefono.Text = reader["telefono"].ToString();
                                txtCorreo.Text = reader["correo"].ToString();

                                txtInstitucion.Text = reader["institucion_estudio"].ToString();
                                txtPromedio.Value = Convert.ToDecimal(reader["promedio"]);
                                txtIngreso.Value = Convert.ToDecimal(reader["ingreso_familiar"]);

                                int idBecaBuscado = Convert.ToInt32(reader["id_tipo"]);
                                foreach (TipoBeca item in cmbTipoBeca.Items)
                                {
                                    if (item.Id == idBecaBuscado)
                                    {
                                        cmbTipoBeca.SelectedItem = item;
                                        break;
                                    }
                                }

                                ActualizarEstado("Aspirante encontrado");
                            }
                            else
                            {
                                MessageBox.Show("DUI no encontrado.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al buscar: " + ex.Message); }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDui.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtInstitucion.Clear();
            txtPromedio.Value = 0.0m; 
            txtIngreso.Value = 0.0m;
            dtpNacimiento.Value = DateTime.Today;
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
            cmbTipoBeca.SelectedIndex = -1;

            ActualizarEstado("Formulario limpio");
        
        }
        private void tsbNuevo_Click(object sender, EventArgs e) => btnLimpiar_Click(sender, e);
        private void tsbGuardar_Click(object sender, EventArgs e) => btnGuardar_Click(sender, e);
        private void tsbRefrescar_Click(object sender, EventArgs e) => Form1_Load(sender, e);
        private void tsbSalir_Click(object sender, EventArgs e) => this.Close();
        
    }

}
