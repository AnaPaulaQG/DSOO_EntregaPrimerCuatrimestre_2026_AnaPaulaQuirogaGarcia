using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MongoDB.Driver;

namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    public partial class FormModificacionTurnos : Form
    {
        // Conexión centralizada a MongoDB
        private readonly SistemaVeterinaria.MongoDbContext _context = new SistemaVeterinaria.MongoDbContext();

        public FormModificacionTurnos()
        {
            InitializeComponent();
        }

        // EVENTO LOAD: Carga todos los turnos al abrir la pantalla
        private void FormModificacionTurnos_Load(object sender, EventArgs e)
        {
            CargarTurnosPorEstado("Todos");
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            CargarTurnosPorEstado("Todos");
        }

        private void btnConfirmados_Click(object sender, EventArgs e)
        {
            CargarTurnosPorEstado("Confirmado");
        }

        private void btnPendientes_Click(object sender, EventArgs e)
        {
            CargarTurnosPorEstado("Pendiente");
        }

        private void btnCancelados_Click(object sender, EventArgs e)
        {
            CargarTurnosPorEstado("Cancelado");
        }

        /// <summary>
        /// Filtra y carga los turnos en el DataGridView
        /// </summary>
        private void CargarTurnosPorEstado(string estado)
        {
            try
            {
                List<SistemaVeterinaria.Turno> lista;

                if (estado == "Todos")
                {
                    lista = _context.Turnos.Find(t => true).ToList();
                }
                else
                {
                    // Filtra en base al campo Estado de tu clase Turno
                    lista = _context.Turnos.Find(t => t.Estado == estado).ToList();
                }

                DGVModifTurnos.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los turnos: " + ex.Message);
            }
        }

        // EVENTO CLICK EN LA CELDAS: Para cuando quieras seleccionar un turno y cambiarle el estado
        private void DGVModifTurnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida (no en los encabezados)
            if (e.RowIndex >= 0)
            {
                // Obtenemos el turno seleccionado de la fila
                var turnoSeleccionado = (SistemaVeterinaria.Turno)DGVModifTurnos.Rows[e.RowIndex].DataBoundItem;

                if (turnoSeleccionado != null)
                {
                    // Menú emergente rápido para cambiar el estado
                    DialogResult resultado = MessageBox.Show(
                        $"¿Desea marcar el turno de '{turnoSeleccionado.Mascota}' como CANCELADO?\n(Presione 'No' para marcarlo como CONFIRMADO)",
                        "Modificar Estado del Turno",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question
                    );

                    string nuevoEstado = "";
                    if (resultado == DialogResult.Yes) nuevoEstado = "Cancelado";
                    else if (resultado == DialogResult.No) nuevoEstado = "Confirmado";
                    else return; // Cancelar operación

                    try
                    {
                        // Actualizamos en MongoDB buscando por el Id del turno
                        var filter = Builders<SistemaVeterinaria.Turno>.Filter.Eq(t => t.Id, turnoSeleccionado.Id);
                        var update = Builders<SistemaVeterinaria.Turno>.Update.Set(t => t.Estado, nuevoEstado);

                        _context.Turnos.UpdateOne(filter, update);

                        MessageBox.Show($"Turno actualizado a '{nuevoEstado}' con éxito.", "Éxito");

                        // Refrescamos la grilla actual
                        CargarTurnosPorEstado("Todos");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al actualizar el turno: " + ex.Message);
                    }
                }
            }
        }
    }
}