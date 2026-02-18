namespace ArchivosdeAccesoDirecto
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtId = new TextBox();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            lblId = new Label();
            lblNombre = new Label();
            lblEdad = new Label();
            btnAgregar = new Button();
            btnLeer = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnListar = new Button();
            btnLimpiar = new Button();
            lstRegistros = new ListBox();
            lblTitulo = new Label();
            lblRegistros = new Label();
            txtPosicion = new TextBox();
            lblPosicion = new Label();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(115, 12);
            txtId.Name = "txtId";
            txtId.Size = new Size(200, 27);
            txtId.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(115, 52);
            txtNombre.MaxLength = 50;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(115, 92);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(200, 27);
            txtEdad.TabIndex = 2;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(25, 15);
            lblId.Name = "lblId";
            lblId.Size = new Size(27, 20);
            lblId.TabIndex = 4;
            lblId.Text = "ID:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(25, 55);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre:";
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(25, 95);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(46, 20);
            lblEdad.TabIndex = 6;
            lblEdad.Text = "Edad:";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = SystemColors.ButtonHighlight;
            btnAgregar.Location = new Point(25, 182);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(140, 35);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLeer
            // 
            btnLeer.BackColor = SystemColors.ButtonHighlight;
            btnLeer.Location = new Point(175, 182);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(140, 35);
            btnLeer.TabIndex = 9;
            btnLeer.Text = "Leer";
            btnLeer.UseVisualStyleBackColor = false;
            btnLeer.Click += btnLeer_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.ButtonHighlight;
            btnModificar.Location = new Point(25, 227);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(140, 35);
            btnModificar.TabIndex = 10;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ButtonHighlight;
            btnEliminar.Location = new Point(175, 227);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 35);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnListar
            // 
            btnListar.BackColor = SystemColors.ButtonHighlight;
            btnListar.Location = new Point(25, 272);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(140, 35);
            btnListar.TabIndex = 12;
            btnListar.Text = "Listar Todos";
            btnListar.UseVisualStyleBackColor = false;
            btnListar.Click += btnListar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.ButtonHighlight;
            btnLimpiar.Location = new Point(175, 272);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 35);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lstRegistros
            // 
            lstRegistros.FormattingEnabled = true;
            lstRegistros.Location = new Point(345, 12);
            lstRegistros.Name = "lstRegistros";
            lstRegistros.Size = new Size(420, 304);
            lstRegistros.TabIndex = 14;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(216, 7);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(0, 32);
            lblTitulo.TabIndex = 15;
            // 
            // lblRegistros
            // 
            lblRegistros.AutoSize = true;
            lblRegistros.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRegistros.Location = new Point(345, -16);
            lblRegistros.Name = "lblRegistros";
            lblRegistros.Size = new Size(0, 23);
            lblRegistros.TabIndex = 16;
            // 
            // txtPosicion
            // 
            txtPosicion.Location = new Point(115, 132);
            txtPosicion.Name = "txtPosicion";
            txtPosicion.Size = new Size(200, 27);
            txtPosicion.TabIndex = 17;
            // 
            // lblPosicion
            // 
            lblPosicion.AutoSize = true;
            lblPosicion.Location = new Point(25, 135);
            lblPosicion.Name = "lblPosicion";
            lblPosicion.Size = new Size(66, 20);
            lblPosicion.TabIndex = 18;
            lblPosicion.Text = "Posición:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 336);
            Controls.Add(lblPosicion);
            Controls.Add(txtPosicion);
            Controls.Add(lblRegistros);
            Controls.Add(lblTitulo);
            Controls.Add(lstRegistros);
            Controls.Add(btnLimpiar);
            Controls.Add(btnListar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnLeer);
            Controls.Add(btnAgregar);
            Controls.Add(lblEdad);
            Controls.Add(lblNombre);
            Controls.Add(lblId);
            Controls.Add(txtEdad);
            Controls.Add(txtNombre);
            Controls.Add(txtId);
            Name = "Form1";
            Text = "Gestión de Archivos de Acceso Directo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private Label lblId;
        private Label lblNombre;
        private Label lblEdad;
        private Button btnAgregar;
        private Button btnLeer;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnListar;
        private Button btnLimpiar;
        private ListBox lstRegistros;
        private Label lblTitulo;
        private Label lblRegistros;
        private TextBox txtPosicion;
        private Label lblPosicion;
    }
}
