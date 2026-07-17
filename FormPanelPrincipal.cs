using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MongoDB.Driver;

namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    public partial class FormPanelPrincipal : Form
    {
        // Conexión centralizada a MongoDB
        private readonly SistemaVeterinaria.MongoDbContext _context = new SistemaVeterinaria.MongoDbContext();

        public FormPanelPrincipal()
        {
            InitializeComponent();
        }

        // EVENTO LOAD: Se ejecuta automáticamente al abrir la pantalla
        private void FormPanelPrincipal_Load(object sender, EventArgs e)
        {
            CargarTurnosFiltrados("Todos");
            ConfigurarPermisosPorRol();
        }

        /// <summary>
        /// Controla el acceso a las funciones basándose en la sesión activa
        /// </summary>
        private void ConfigurarPermisosPorRol()
        {
            // Verificamos que haya un usuario logueado por seguridad
            if (SistemaVeterinaria.Usuario.SesionActiva != null)
            {
                string rol = SistemaVeterinaria.Usuario.SesionActiva.Rol;

                if (rol == "Admin")
                {
                    // El administrador tiene acceso a TODO
                    btnIrRegistrarMascota.Visible = true;
                    btnIrAsignarTurno.Visible = true;
                    btnIrModificarTurnos.Visible = true;
                    btnIrGestionUsuarios.Visible = true;
                }
                else if (rol == "Recepcionista")
                {
                    // La recepcionista ve todo MENOS la gestión de usuarios/roles
                    btnIrRegistrarMascota.Visible = true;
                    btnIrAsignarTurno.Visible = true;
                    btnIrModificarTurnos.Visible = true;

                    btnIrGestionUsuarios.Visible = false; // Oculto
                }
                else if (rol == "Veterinario")
                {
                    // El veterinario SOLO ve los filtros del panel principal. 
                    // Ocultamos todos los botones de navegación a otros formularios:
                    btnIrRegistrarMascota.Visible = false;
                    btnIrAsignarTurno.Visible = false;
                    btnIrModificarTurnos.Visible = false;
                    btnIrGestionUsuarios.Visible = false;

                    label2.Visible = false;
                }
            }
        }

        // --- MÉTODOS DE APERTURA DE OTRAS PANTALLAS ---
        // Asigná estos métodos a los eventos Click de los nuevos botones de tu diseño

        private void btnIrRegistrarMascota_Click(object sender, EventArgs e)
        {
            FormRegistroDuenioMascota frm = new FormRegistroDuenioMascota();
            frm.ShowDialog();
        }

        private void btnIrAsignarTurno_Click(object sender, EventArgs e)
        {
            FormAsignarTurno frm = new FormAsignarTurno();
            frm.ShowDialog();
        }

        private void btnIrModificarTurnos_Click(object sender, EventArgs e)
        {
            FormModificacionTurnos frm = new FormModificacionTurnos();
            frm.ShowDialog();
        }

        private void btnIrGestionUsuarios_Click(object sender, EventArgs e)
        {
            FormGestionUsuariosRoles frm = new FormGestionUsuariosRoles();
            frm.ShowDialog();
        }


        // --- BOTONES DE FILTROS EXISTENTES ---
        private void btnTodos1_Click(object sender, EventArgs e)
        {
            CargarTurnosFiltrados("Todos");
        }

        private void btnDr1_Click(object sender, EventArgs e)
        {
            CargarTurnosFiltrados("Dr. Ibañez");
        }

        private void btnDr2_Click(object sender, EventArgs e)
        {
            CargarTurnosFiltrados("Dra. Garcia");
        }

        private void btnDr3_Click(object sender, EventArgs e)
        {
            CargarTurnosFiltrados("Dra. Romero");
        }

        /// <summary>
        /// Método auxiliar que consulta a MongoDB y refresca la grilla DGVFiltro
        /// </summary>
        private void CargarTurnosFiltrados(string veterinario)
        {
            try
            {
                List<SistemaVeterinaria.Turno> listaTurnos;

                if (veterinario == "Todos")
                {
                    listaTurnos = _context.Turnos.Find(t => true).ToList();
                }
                else
                {
                    listaTurnos = _context.Turnos.Find(t => t.Veterinario == veterinario).ToList();
                }

                DGVFiltro.DataSource = listaTurnos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los turnos desde la base de datos.");
            }
        }
    }
}