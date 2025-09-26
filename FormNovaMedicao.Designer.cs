namespace Controle_de_Pressão
{
    partial class FormNovaMedicao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblSistolica = new Label();
            txtSistolica = new TextBox();
            lblDiastolica = new Label();
            txtDiastolica = new TextBox();
            lblGlicose = new Label();
            txtGlicose = new TextBox();
            lblPeso = new Label();
            txtPeso = new TextBox();
            lblAltura = new Label();
            txtAltura = new TextBox();
            lblIMC = new Label();
            lblResultadoIMC = new Label();
            lblDataHora = new Label();
            dateTimePickerMedicao = new DateTimePicker();
            lblObservacoes = new Label();
            txtObservacoes = new TextBox();
            btnSalvar = new Button();
            btnCancelar = new Button();
            groupBoxDados = new GroupBox();
            lblPressaoExemplo = new Label();
            SuspendLayout();
            
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(133, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Nova Medição";
            
            // 
            // groupBoxDados
            // 
            groupBoxDados.Controls.Add(lblResultadoIMC);
            groupBoxDados.Controls.Add(lblIMC);
            groupBoxDados.Controls.Add(txtAltura);
            groupBoxDados.Controls.Add(lblAltura);
            groupBoxDados.Controls.Add(txtPeso);
            groupBoxDados.Controls.Add(lblPeso);
            groupBoxDados.Controls.Add(txtGlicose);
            groupBoxDados.Controls.Add(lblGlicose);
            groupBoxDados.Controls.Add(lblPressaoExemplo);
            groupBoxDados.Controls.Add(txtObservacoes);
            groupBoxDados.Controls.Add(lblObservacoes);
            groupBoxDados.Controls.Add(dateTimePickerMedicao);
            groupBoxDados.Controls.Add(lblDataHora);
            groupBoxDados.Controls.Add(txtDiastolica);
            groupBoxDados.Controls.Add(lblDiastolica);
            groupBoxDados.Controls.Add(txtSistolica);
            groupBoxDados.Controls.Add(lblSistolica);
            groupBoxDados.Location = new Point(12, 47);
            groupBoxDados.Name = "groupBoxDados";
            groupBoxDados.Size = new Size(360, 350);
            groupBoxDados.TabIndex = 1;
            groupBoxDados.TabStop = false;
            groupBoxDados.Text = "Dados da Medição";
            
            // 
            // lblSistolica
            // 
            lblSistolica.AutoSize = true;
            lblSistolica.Location = new Point(15, 25);
            lblSistolica.Name = "lblSistolica";
            lblSistolica.Size = new Size(99, 15);
            lblSistolica.TabIndex = 0;
            lblSistolica.Text = "Pressão Sistólica:";
            
            // 
            // txtSistolica
            // 
            txtSistolica.Font = new Font("Segoe UI", 10F);
            txtSistolica.Location = new Point(15, 45);
            txtSistolica.MaxLength = 3;
            txtSistolica.Name = "txtSistolica";
            txtSistolica.Size = new Size(80, 25);
            txtSistolica.TabIndex = 1;
            txtSistolica.KeyPress += txtSistolica_KeyPress;
            
            // 
            // lblDiastolica
            // 
            lblDiastolica.AutoSize = true;
            lblDiastolica.Location = new Point(15, 85);
            lblDiastolica.Name = "lblDiastolica";
            lblDiastolica.Size = new Size(104, 15);
            lblDiastolica.TabIndex = 2;
            lblDiastolica.Text = "Pressão Diastólica:";
            
            // 
            // txtDiastolica
            // 
            txtDiastolica.Font = new Font("Segoe UI", 10F);
            txtDiastolica.Location = new Point(15, 105);
            txtDiastolica.MaxLength = 3;
            txtDiastolica.Name = "txtDiastolica";
            txtDiastolica.Size = new Size(80, 25);
            txtDiastolica.TabIndex = 3;
            txtDiastolica.KeyPress += txtDiastolica_KeyPress;
            
            // 
            // lblGlicose
            // 
            lblGlicose.AutoSize = true;
            lblGlicose.Location = new Point(15, 25);
            lblGlicose.Name = "lblGlicose";
            lblGlicose.Size = new Size(90, 15);
            lblGlicose.TabIndex = 10;
            lblGlicose.Text = "Glicose (mg/dL):";
            lblGlicose.Visible = false;
            
            // 
            // txtGlicose
            // 
            txtGlicose.Font = new Font("Segoe UI", 10F);
            txtGlicose.Location = new Point(15, 45);
            txtGlicose.MaxLength = 4;
            txtGlicose.Name = "txtGlicose";
            txtGlicose.Size = new Size(80, 25);
            txtGlicose.TabIndex = 11;
            txtGlicose.Visible = false;
            txtGlicose.KeyPress += txtGlicose_KeyPress;
            
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Location = new Point(15, 25);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(59, 15);
            lblPeso.TabIndex = 12;
            lblPeso.Text = "Peso (kg):";
            lblPeso.Visible = false;
            
            // 
            // txtPeso
            // 
            txtPeso.Font = new Font("Segoe UI", 10F);
            txtPeso.Location = new Point(15, 45);
            txtPeso.MaxLength = 6;
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(80, 25);
            txtPeso.TabIndex = 13;
            txtPeso.Visible = false;
            txtPeso.KeyPress += txtPeso_KeyPress;
            txtPeso.TextChanged += txtPeso_TextChanged;
            
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.Location = new Point(15, 85);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(67, 15);
            lblAltura.TabIndex = 14;
            lblAltura.Text = "Altura (cm):";
            lblAltura.Visible = false;
            
            // 
            // txtAltura
            // 
            txtAltura.Font = new Font("Segoe UI", 10F);
            txtAltura.Location = new Point(15, 105);
            txtAltura.MaxLength = 6;
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(80, 25);
            txtAltura.TabIndex = 15;
            txtAltura.Visible = false;
            txtAltura.KeyPress += txtAltura_KeyPress;
            txtAltura.TextChanged += txtAltura_TextChanged;
            
            // 
            // lblIMC
            // 
            lblIMC.AutoSize = true;
            lblIMC.Location = new Point(15, 145);
            lblIMC.Name = "lblIMC";
            lblIMC.Size = new Size(31, 15);
            lblIMC.TabIndex = 16;
            lblIMC.Text = "IMC:";
            lblIMC.Visible = false;
            
            // 
            // lblResultadoIMC
            // 
            lblResultadoIMC.AutoSize = true;
            lblResultadoIMC.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultadoIMC.ForeColor = Color.Blue;
            lblResultadoIMC.Location = new Point(15, 165);
            lblResultadoIMC.Name = "lblResultadoIMC";
            lblResultadoIMC.Size = new Size(36, 15);
            lblResultadoIMC.TabIndex = 17;
            lblResultadoIMC.Text = "IMC: -";
            lblResultadoIMC.Visible = false;
            
            // 
            // lblPressaoExemplo
            // 
            lblPressaoExemplo.AutoSize = true;
            lblPressaoExemplo.ForeColor = Color.Gray;
            lblPressaoExemplo.Location = new Point(125, 75);
            lblPressaoExemplo.Name = "lblPressaoExemplo";
            lblPressaoExemplo.Size = new Size(125, 15);
            lblPressaoExemplo.TabIndex = 4;
            lblPressaoExemplo.Text = "Exemplo: 120 / 80";
            
            // 
            // lblDataHora
            // 
            lblDataHora.AutoSize = true;
            lblDataHora.Location = new Point(15, 215);
            lblDataHora.Name = "lblDataHora";
            lblDataHora.Size = new Size(66, 15);
            lblDataHora.TabIndex = 5;
            lblDataHora.Text = "Data/Hora:";
            
            // 
            // dateTimePickerMedicao
            // 
            dateTimePickerMedicao.CustomFormat = "dd/MM/yyyy HH:mm";
            dateTimePickerMedicao.Format = DateTimePickerFormat.Custom;
            dateTimePickerMedicao.Location = new Point(15, 235);
            dateTimePickerMedicao.Name = "dateTimePickerMedicao";
            dateTimePickerMedicao.ShowUpDown = true;
            dateTimePickerMedicao.Size = new Size(150, 23);
            dateTimePickerMedicao.TabIndex = 6;
            
            // 
            // lblObservacoes
            // 
            lblObservacoes.AutoSize = true;
            lblObservacoes.Location = new Point(15, 275);
            lblObservacoes.Name = "lblObservacoes";
            lblObservacoes.Size = new Size(112, 15);
            lblObservacoes.TabIndex = 7;
            lblObservacoes.Text = "Observações (opc.):";
            
            // 
            // txtObservacoes
            // 
            txtObservacoes.Location = new Point(15, 295);
            txtObservacoes.Multiline = true;
            txtObservacoes.Name = "txtObservacoes";
            txtObservacoes.Size = new Size(330, 40);
            txtObservacoes.TabIndex = 8;
            
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.LightGreen;
            btnSalvar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSalvar.Location = new Point(12, 413);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(100, 35);
            btnSalvar.TabIndex = 2;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.LightCoral;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.Location = new Point(130, 413);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            
            // 
            // FormNovaMedicao
            // 
            AcceptButton = btnSalvar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(384, 460);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(groupBoxDados);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormNovaMedicao";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nova Medição";
            groupBoxDados.ResumeLayout(false);
            groupBoxDados.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSistolica;
        private TextBox txtSistolica;
        private Label lblDiastolica;
        private TextBox txtDiastolica;
        private Label lblGlicose;
        private TextBox txtGlicose;
        private Label lblPeso;
        private TextBox txtPeso;
        private Label lblAltura;
        private TextBox txtAltura;
        private Label lblIMC;
        private Label lblResultadoIMC;
        private Label lblDataHora;
        private DateTimePicker dateTimePickerMedicao;
        private Label lblObservacoes;
        private TextBox txtObservacoes;
        private Button btnSalvar;
        private Button btnCancelar;
        private GroupBox groupBoxDados;
        private Label lblPressaoExemplo;
    }
}