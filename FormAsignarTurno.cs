using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MongoDB.Driver;

namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    public partial class FormAsignarTurno : Form
    {
        // Conexión centralizada a MongoDB
        private readonly SistemaVeterinaria.MongoDbContext _context = new SistemaVeterinaria.MongoDbContext();

        public FormAsignarTurno()
        {
            InitializeComponent();
        }

        // EVENTO LOAD: Se ejecuta al abrir la pantalla para llenar los desplegables


        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1. Validar selección de los ComboBox y el motivo vacíos
            if (cmbMascotas.SelectedItem == null ||
                cmbVeterinarios.SelectedItem == null ||
                cmbHora.SelectedItem == null ||
                string.IsNullOrEmpty(txtMotivo.Text.Trim()))
            {
                MessageBox.Show("Por favor, complete todos los campos para asignar el turno.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Capturamos los valores seleccionados
            string mascotaSel = cmbMascotas.SelectedItem.ToString();
            string veterinarioSel = cmbVeterinarios.SelectedItem.ToString();
            string fechaSel = dtpFecha.Value.ToShortDateString(); // Convierte a "DD/MM/AAAA"
            string horaSel = cmbHora.SelectedItem.ToString();

            try
            {
                // 2. VALIDACIÓN DE DISPONIBILIDAD: Evitar turnos duplicados
                var turnoDuplicado = _context.Turnos.Find(t =>
                    t.Veterinario == veterinarioSel &&
                    t.Fecha == fechaSel &&
                    t.Hora == horaSel &&
                    t.Estado != "Cancelado"
                ).FirstOrDefault();

                if (turnoDuplicado != null)
                {
                    MessageBox.Show($"El {veterinarioSel} ya tiene un turno asignado para el {fechaSel} a las {horaSel}.", "Horario no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Frena el registro
                }

                // 3. Crear el objeto Turno con el Estado "Confirmado" por defecto
                var nuevoTurno = new SistemaVeterinaria.Turno
                {
                    Mascota = mascotaSel,
                    Veterinario = veterinarioSel,
                    Fecha = fechaSel,
                    Hora = horaSel,
                    Motivo = txtMotivo.Text.Trim(),
                    Estado = "Confirmado" // <-- Se asigna automáticamente listo en la BD
                };

                // 4. Insertar en MongoDB
                _context.Turnos.InsertOne(nuevoTurno);

                MessageBox.Show("¡Turno asignado y guardado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar el turno: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar adaptado para limpiar los nuevos controles
        private void LimpiarCampos()
        {
            cmbMascotas.SelectedIndex = -1;
            cmbVeterinarios.SelectedIndex = -1;
            cmbHora.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
            txtMotivo.Clear();
        }

        private void FormAsignarTurno_Load_1(object sender, EventArgs e)
        
            {
                try
                {
                    // Traemos la base de datos centralizada
                    var database = _context.Usuarios.Database;

                    // Buscamos la colección directamente por su nombre en MongoDB Compass
                    // NOTA: Si tu clase de objeto mascota no se llama 'MascotaDuenio', 
                    // cambiala por el nombre exacto de la clase C# (ej. 'Mascota' o 'DuenioMascota')
                    var coleccionMascotas = database.GetCollection<SistemaVeterinaria.MascotaDuenio>("MascotaDuenios");

                    var listaMascotas = coleccionMascotas.Find(m => true).ToList();

                    cmbMascotas.Items.Clear();
                    foreach (var m in listaMascotas)
                    {
                        // Cambiá 'NombreMascota' por la propiedad de tu objeto donde guardás el nombre
                        cmbMascotas.Items.Add(m.NombreMascota);
                    }

                    // 2. Cargar los veterinarios disponibles
                    cmbVeterinarios.Items.Clear();
                    cmbVeterinarios.Items.Add("Dr. Ibañez");
                    cmbVeterinarios.Items.Add("Dra. Garcia");
                    cmbVeterinarios.Items.Add("Dra. Romero");

                    // 3. Cargar horarios sugeridos
                    cmbHora.Items.Clear();
                    cmbHora.Items.AddRange(new string[] {
            "09:00", "09:30", "10:00", "10:30", "11:00", "11:30",
            "14:00", "14:30", "15:00", "15:30", "16:00", "16:30"
        });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos iniciales: " + ex.Message);
                }
            }
        
    }
}
