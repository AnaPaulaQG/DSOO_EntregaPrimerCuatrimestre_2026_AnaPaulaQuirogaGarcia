using System;
using System.Windows.Forms;
using MongoDB.Driver;

namespace DSOO_EntregaPrimerCuatrimestre_2026
{
    public partial class FormLogin : Form
    {
        // Si MongoDbContext está en el namespace SistemaVeterinaria, lo llamamos de forma directa:
        private readonly SistemaVeterinaria.MongoDbContext _context = new SistemaVeterinaria.MongoDbContext();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string userIn = txtUsuario1.Text.Trim();
            string passIn = txtContrasenia.Text;

            if (string.IsNullOrEmpty(userIn) || string.IsNullOrEmpty(passIn))
            {
                MessageBox.Show("Por favor complete los campos.");
                return;
            }

            try
            {
                // Usamos la clase Usuario apuntando a su namespace correspondiente
                var usuarioEncontrado = _context.Usuarios
                    .Find(u => u.NombreUsuario == userIn && u.Contrasenia == passIn)
                    .FirstOrDefault();

                if (usuarioEncontrado != null)
                {
                    if (!usuarioEncontrado.Habilitado)
                    {
                        MessageBox.Show("Cuenta bloqueada.");
                        return;
                    }

                    SistemaVeterinaria.Usuario.SesionActiva = usuarioEncontrado;

                    MessageBox.Show("Bienvenido.");

                    FormPanelPrincipal principal = new FormPanelPrincipal();
                    this.Hide();
                    principal.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Credenciales incorrectas.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexion.");
            }
        }
    }
}