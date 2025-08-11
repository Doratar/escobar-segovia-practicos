namespace Practico1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BGuardar = new Button();
            BEliminar = new Button();
            LNombre = new Label();
            LApellido = new Label();
            TBNombre = new TextBox();
            TBApellido = new TextBox();
            TBMultiline = new TextBox();
            BSalir = new Button();
            SuspendLayout();
            // 
            // BGuardar
            // 
            BGuardar.Location = new Point(27, 151);
            BGuardar.Name = "BGuardar";
            BGuardar.Size = new Size(75, 23);
            BGuardar.TabIndex = 0;
            BGuardar.Text = "Guardar";
            BGuardar.UseVisualStyleBackColor = true;
            BGuardar.Click += button1_Click;
            // 
            // BEliminar
            // 
            BEliminar.Location = new Point(122, 151);
            BEliminar.Name = "BEliminar";
            BEliminar.Size = new Size(75, 23);
            BEliminar.TabIndex = 1;
            BEliminar.Text = "Eliminar";
            BEliminar.UseVisualStyleBackColor = true;
            BEliminar.Click += BEliminar_Click;
            // 
            // LNombre
            // 
            LNombre.AutoSize = true;
            LNombre.Location = new Point(27, 42);
            LNombre.Name = "LNombre";
            LNombre.Size = new Size(51, 15);
            LNombre.TabIndex = 2;
            LNombre.Text = "Nombre";
            // 
            // LApellido
            // 
            LApellido.AutoSize = true;
            LApellido.Location = new Point(27, 92);
            LApellido.Name = "LApellido";
            LApellido.Size = new Size(51, 15);
            LApellido.TabIndex = 3;
            LApellido.Text = "Apellido";
            // 
            // TBNombre
            // 
            TBNombre.Location = new Point(107, 42);
            TBNombre.Name = "TBNombre";
            TBNombre.Size = new Size(100, 23);
            TBNombre.TabIndex = 4;
            // 
            // TBApellido
            // 
            TBApellido.Location = new Point(107, 84);
            TBApellido.Name = "TBApellido";
            TBApellido.Size = new Size(100, 23);
            TBApellido.TabIndex = 5;
            // 
            // TBMultiline
            // 
            TBMultiline.Location = new Point(288, 42);
            TBMultiline.Multiline = true;
            TBMultiline.Name = "TBMultiline";
            TBMultiline.Size = new Size(147, 112);
            TBMultiline.TabIndex = 6;
            // 
            // BSalir
            // 
            BSalir.Location = new Point(343, 196);
            BSalir.Name = "BSalir";
            BSalir.Size = new Size(75, 23);
            BSalir.TabIndex = 7;
            BSalir.Text = "Salir";
            BSalir.UseVisualStyleBackColor = true;
            BSalir.Click += button1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 261);
            Controls.Add(BSalir);
            Controls.Add(TBMultiline);
            Controls.Add(TBApellido);
            Controls.Add(TBNombre);
            Controls.Add(LApellido);
            Controls.Add(LNombre);
            Controls.Add(BEliminar);
            Controls.Add(BGuardar);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BGuardar;
        private Button BEliminar;
        private Label LNombre;
        private Label LApellido;
        private TextBox TBNombre;
        private TextBox TBApellido;
        private TextBox TBMultiline;
        private Button BSalir;
    }
}
