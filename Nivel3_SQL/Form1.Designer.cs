namespace Nivel3_SQL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ---- Declaración de controles ----
            lblTitulo = new Label();
            lblConexion = new Label();
            txtConexion = new TextBox();
            lblRuta = new Label();
            txtRutaArchivo = new TextBox();
            btnProbarConexion = new Button();
            btnMigrar = new Button();
            btnConsultar = new Button();
            lblEstado = new Label();
            dgvCiudadanos = new DataGridView();
            groupBoxConfig = new GroupBox();
            groupBoxAcciones = new GroupBox();

            ((System.ComponentModel.ISupportInitialize)dgvCiudadanos).BeginInit();
            groupBoxConfig.SuspendLayout();
            groupBoxAcciones.SuspendLayout();
            SuspendLayout();

            // ---- lblTitulo ----
            lblTitulo.AutoSize = false;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Size = new Size(760, 35);
            lblTitulo.Text = "Nivel 3 - El Maestro de Datos (SQL Server)";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            // ---- groupBoxConfig ----
            groupBoxConfig.Location = new Point(12, 50);
            groupBoxConfig.Size = new Size(760, 110);
            groupBoxConfig.Text = "Configuración";

            // ---- lblConexion ----
            lblConexion.AutoSize = true;
            lblConexion.Location = new Point(10, 28);
            lblConexion.Text = "Cadena de conexión:";

            // ---- txtConexion ----
            txtConexion.Location = new Point(150, 25);
            txtConexion.Size = new Size(590, 23);

            // ---- lblRuta ----
            lblRuta.AutoSize = true;
            lblRuta.Location = new Point(10, 65);
            lblRuta.Text = "Archivo .dat (Nivel 1):";

            // ---- txtRutaArchivo ----
            txtRutaArchivo.Location = new Point(150, 62);
            txtRutaArchivo.Size = new Size(590, 23);

            // Agregar controles al groupBox de config
            groupBoxConfig.Controls.Add(lblConexion);
            groupBoxConfig.Controls.Add(txtConexion);
            groupBoxConfig.Controls.Add(lblRuta);
            groupBoxConfig.Controls.Add(txtRutaArchivo);

            // ---- groupBoxAcciones ----
            groupBoxAcciones.Location = new Point(12, 170);
            groupBoxAcciones.Size = new Size(760, 70);
            groupBoxAcciones.Text = "Acciones";

            // ---- btnProbarConexion ----
            btnProbarConexion.Location = new Point(10, 28);
            btnProbarConexion.Size = new Size(160, 32);
            btnProbarConexion.Text = "Probar Conexión";
            btnProbarConexion.BackColor = Color.SteelBlue;
            btnProbarConexion.ForeColor = Color.White;
            btnProbarConexion.FlatStyle = FlatStyle.Flat;
            btnProbarConexion.Click += btnProbarConexion_Click;

            // ---- btnMigrar ----
            btnMigrar.Location = new Point(200, 28);
            btnMigrar.Size = new Size(200, 32);
            btnMigrar.Text = "Migrar desde Archivo Binario";
            btnMigrar.BackColor = Color.SeaGreen;
            btnMigrar.ForeColor = Color.White;
            btnMigrar.FlatStyle = FlatStyle.Flat;
            btnMigrar.Click += btnMigrar_Click;

            // ---- btnConsultar ----
            btnConsultar.Location = new Point(430, 28);
            btnConsultar.Size = new Size(180, 32);
            btnConsultar.Text = "Consultar Ciudadanos";
            btnConsultar.BackColor = Color.DarkOrange;
            btnConsultar.ForeColor = Color.White;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Click += btnConsultar_Click;

            groupBoxAcciones.Controls.Add(btnProbarConexion);
            groupBoxAcciones.Controls.Add(btnMigrar);
            groupBoxAcciones.Controls.Add(btnConsultar);

            // ---- lblEstado ----
            lblEstado.AutoSize = false;
            lblEstado.Location = new Point(12, 250);
            lblEstado.Size = new Size(760, 23);
            lblEstado.Text = "Listo.";
            lblEstado.Font = new Font("Segoe UI", 9.5F);

            // ---- dgvCiudadanos ----
            dgvCiudadanos.Location = new Point(12, 280);
            dgvCiudadanos.Size = new Size(760, 280);
            dgvCiudadanos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCiudadanos.ReadOnly = true;
            dgvCiudadanos.AllowUserToAddRows = false;
            dgvCiudadanos.BackgroundColor = Color.White;
            dgvCiudadanos.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvCiudadanos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCiudadanos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCiudadanos.EnableHeadersVisualStyles = false;

            // ---- Form1 ----
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 581);
            Text = "Nivel 3 - SQL Server | Lab: El Arquitecto de Datos";
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(lblTitulo);
            Controls.Add(groupBoxConfig);
            Controls.Add(groupBoxAcciones);
            Controls.Add(lblEstado);
            Controls.Add(dgvCiudadanos);

            ((System.ComponentModel.ISupportInitialize)dgvCiudadanos).EndInit();
            groupBoxConfig.ResumeLayout(false);
            groupBoxConfig.PerformLayout();
            groupBoxAcciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Declaración de campos del diseñador
        private Label lblTitulo;
        private Label lblConexion;
        private TextBox txtConexion;
        private Label lblRuta;
        private TextBox txtRutaArchivo;
        private Button btnProbarConexion;
        private Button btnMigrar;
        private Button btnConsultar;
        private Label lblEstado;
        private DataGridView dgvCiudadanos;
        private GroupBox groupBoxConfig;
        private GroupBox groupBoxAcciones;
    }
}