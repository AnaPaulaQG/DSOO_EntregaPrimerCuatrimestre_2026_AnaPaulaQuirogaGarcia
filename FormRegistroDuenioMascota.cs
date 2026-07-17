using System;
using System.Windows.Forms;
using MongoDB.Driver;

namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    public partial class FormRegistroDuenioMascota : Form
    {
        // Conexión centralizada a MongoDB
        private readonly SistemaVeterinaria.MongoDbContext _context = new SistemaVeterinaria.MongoDbContext();

        public FormRegistroDuenioMascota()
        {
            InitializeComponent();
        }

        private void btnRegistroDyM_Click(object sender, EventArgs e)
        {
            // 1. Validar campos obligatorios (Criterio de aceptación básico)
            if (string.IsNullOrEmpty(txtNombre.Text.Trim()) ||
                string.IsNullOrEmpty(txtTelefono.Text.Trim()) ||
                string.IsNullOrEmpty(txtNombreMascota.Text.Trim()) ||
                string.IsNullOrEmpty(txtEspecie.Text.Trim()))
            {
                MessageBox.Show("Por favor, complete los campos obligatorios del dueño y la mascota (Nombre, Teléfono y Especie).", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Intentar parsear los datos numéricos de la mascota de forma segura
            double peso = 0;
            if (!string.IsNullOrEmpty(txtPeso.Text) && !double.TryParse(txtPeso.Text, out peso))
            {
                MessageBox.Show("Por favor, ingrese un formato válido para el peso (ejemplo: 12.5).", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int edad = 0;
            if (!string.IsNullOrEmpty(txtEdad.Text) && !int.TryParse(txtEdad.Text, out edad))
            {
                MessageBox.Show("Por favor, ingrese un número entero válido para la edad.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 3. Crear la instancia del objeto con los datos recolectados
                // Apuntamos a la estructura que definiste en MascotaDuenio.cs
                var nuevoRegistro = new SistemaVeterinaria.MascotaDuenio
                {
                    NombreDuenio = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    NombreMascota = txtNombreMascota.Text.Trim(),
                    Especie = txtEspecie.Text.Trim(),
                    Raza = txtRaza.Text.Trim(),
                    Edad = edad.ToString(),
                    Peso = peso.ToString()
                };

                // 4. Guardar en la colección de MongoDB
                _context.MascotasDuenios.InsertOne(nuevoRegistro);

                MessageBox.Show("¡Registro del dueño y la mascota guardado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5. Limpiar el formulario para un nuevo ingreso
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en la base de datos: {ex.Message}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para limpiar los TextBox después de registrar
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            txtNombreMascota.Clear();
            txtEspecie.Clear();
            txtRaza.Clear();
            txtPeso.Clear();
            txtEdad.Clear();
        }
    }
}