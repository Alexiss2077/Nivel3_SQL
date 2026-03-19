namespace Nivel3_SQL
{
    public partial class Form1 : Form
    {
        // -------------------------------------------
        // Constructor
        // -------------------------------------------
        public Form1()
        {
            InitializeComponent();

            // Connection string por defecto para SQL Server Express
            txtConexion.Text = @"Server=localhost\SQLEXPRESS;Database=LabDatos; Trusted_Connection = true; TrustServerCertificate = True;";
            //   cambiar estooo = nata Server=TU_IP\SQLEXPRESS;Database=LabDatos;User Id=sa;Password=TuPassword123;TrustServerCertificate=True;

            // Ruta por defecto del archivo binario del Nivel 1
            txtRutaArchivo.Text = @"C:\Users\cadlj\source\repos\Nivel2_ElIndexador\Nivel2_ElIndexador\bin\Debug\net10.0-windows\datos_ciudadanos.dat";
        }

        // -------------------------------------------
        // Botón: Probar Conexión
        // -------------------------------------------
        private async void btnProbarConexion_Click(object sender, EventArgs e)
        {
            lblEstado.Text = "Probando conexión...";
            lblEstado.ForeColor = Color.Black;

            var migrador = new MigradorSql(txtConexion.Text);
            bool ok = await migrador.ProbarConexion();

            if (ok)
            {
                lblEstado.Text = "✔ Conexión exitosa a SQL Server.";
                lblEstado.ForeColor = Color.Green;
            }
            else
            {
                lblEstado.Text = "✘ No se pudo conectar. Verifica la cadena de conexión.";
                lblEstado.ForeColor = Color.Red;
            }
        }

        // -------------------------------------------
        // Botón: Migrar desde Archivo Binario
        // -------------------------------------------
        private async void btnMigrar_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtRutaArchivo.Text))
            {
                MessageBox.Show("El archivo binario no existe en la ruta indicada.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblEstado.Text = "Migrando datos...";
            lblEstado.ForeColor = Color.Black;
            btnMigrar.Enabled = false;

            try
            {
                var migrador = new MigradorSql(txtConexion.Text);
                int total = await migrador.MigrarDesdeArchivo(txtRutaArchivo.Text);

                lblEstado.Text = $"✔ Migración completada. {total} registros insertados.";
                lblEstado.ForeColor = Color.Green;

                // Actualizar la grilla automáticamente
                await CargarDatos();
            }
            catch (Exception ex)
            {
                lblEstado.Text = "✘ Error: " + ex.Message;
                lblEstado.ForeColor = Color.Red;
            }
            finally
            {
                btnMigrar.Enabled = true;
            }
        }

        // -------------------------------------------
        // Botón: Consultar Ciudadanos (SqlDataReader)
        // -------------------------------------------
        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            lblEstado.Text = "Consultando...";
            lblEstado.ForeColor = Color.Black;

            await CargarDatos();
        }

        // -------------------------------------------
        // Método auxiliar: carga datos en el DataGridView
        // -------------------------------------------
        private async Task CargarDatos()
        {
            try
            {
                var migrador = new MigradorSql(txtConexion.Text);
                List<Ciudadano> ciudadanos = await migrador.ConsultarTodos();

                // Mostrar en el DataGridView
                dgvCiudadanos.DataSource = ciudadanos
                    .Select(c => new { c.Id, c.Nombre, c.Edad })
                    .ToList();

                lblEstado.Text = $"✔ {ciudadanos.Count} registros encontrados en SQL Server.";
                lblEstado.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                lblEstado.Text = "✘ Error al consultar: " + ex.Message;
                lblEstado.ForeColor = Color.Red;
            }
        }
    }
}