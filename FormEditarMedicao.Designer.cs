namespace Controle_de_Pressão
{
    partial class FormEditarMedicao
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtSistolica;
        private System.Windows.Forms.TextBox txtDiastolica;
        private System.Windows.Forms.TextBox txtGlicose;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.TextBox txtAltura;
        private System.Windows.Forms.DateTimePicker dateTimePickerMedicao;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblSistolica;
        private System.Windows.Forms.Label lblDiastolica;
        private System.Windows.Forms.Label lblGlicose;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.Label lblAltura;
        private System.Windows.Forms.Label lblIMC;
        private System.Windows.Forms.Label lblResultadoIMC;
        private System.Windows.Forms.Label lblDataHora;
        private System.Windows.Forms.Label lblObservacoes;
        private System.Windows.Forms.TextBox txtObservacoes;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox groupBoxDados;
        private System.Windows.Forms.Label lblPressaoExemplo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSistolica = new System.Windows.Forms.TextBox();
            this.txtDiastolica = new System.Windows.Forms.TextBox();
            this.txtGlicose = new System.Windows.Forms.TextBox();
            this.txtPeso = new System.Windows.Forms.TextBox();
            this.txtAltura = new System.Windows.Forms.TextBox();
            this.dateTimePickerMedicao = new System.Windows.Forms.DateTimePicker();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblSistolica = new System.Windows.Forms.Label();
            this.lblDiastolica = new System.Windows.Forms.Label();
            this.lblGlicose = new System.Windows.Forms.Label();
            this.lblPeso = new System.Windows.Forms.Label();
            this.lblAltura = new System.Windows.Forms.Label();
            this.lblIMC = new System.Windows.Forms.Label();
            this.lblResultadoIMC = new System.Windows.Forms.Label();
            this.lblDataHora = new System.Windows.Forms.Label();
            this.lblObservacoes = new System.Windows.Forms.Label();
            this.txtObservacoes = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.groupBoxDados = new System.Windows.Forms.GroupBox();
            this.lblPressaoExemplo = new System.Windows.Forms.Label();
            this.groupBoxDados.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(133, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Editar Medição";
            
            // 
            // groupBoxDados
            // 
            this.groupBoxDados.Controls.Add(this.lblResultadoIMC);
            this.groupBoxDados.Controls.Add(this.lblIMC);
            this.groupBoxDados.Controls.Add(this.txtAltura);
            this.groupBoxDados.Controls.Add(this.lblAltura);
            this.groupBoxDados.Controls.Add(this.txtPeso);
            this.groupBoxDados.Controls.Add(this.lblPeso);
            this.groupBoxDados.Controls.Add(this.txtGlicose);
            this.groupBoxDados.Controls.Add(this.lblGlicose);
            this.groupBoxDados.Controls.Add(this.lblPressaoExemplo);
            this.groupBoxDados.Controls.Add(this.txtObservacoes);
            this.groupBoxDados.Controls.Add(this.lblObservacoes);
            this.groupBoxDados.Controls.Add(this.dateTimePickerMedicao);
            this.groupBoxDados.Controls.Add(this.lblDataHora);
            this.groupBoxDados.Controls.Add(this.txtDiastolica);
            this.groupBoxDados.Controls.Add(this.lblDiastolica);
            this.groupBoxDados.Controls.Add(this.txtSistolica);
            this.groupBoxDados.Controls.Add(this.lblSistolica);
            this.groupBoxDados.Location = new System.Drawing.Point(12, 47);
            this.groupBoxDados.Name = "groupBoxDados";
            this.groupBoxDados.Size = new System.Drawing.Size(360, 350);
            this.groupBoxDados.TabIndex = 1;
            this.groupBoxDados.TabStop = false;
            this.groupBoxDados.Text = "Dados da Medição";
            
            // 
            // lblSistolica
            // 
            this.lblSistolica.AutoSize = true;
            this.lblSistolica.Location = new System.Drawing.Point(15, 25);
            this.lblSistolica.Name = "lblSistolica";
            this.lblSistolica.Size = new System.Drawing.Size(99, 15);
            this.lblSistolica.TabIndex = 0;
            this.lblSistolica.Text = "Pressão Sistólica:";
            
            // 
            // txtSistolica
            // 
            this.txtSistolica.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSistolica.Location = new System.Drawing.Point(15, 45);
            this.txtSistolica.MaxLength = 3;
            this.txtSistolica.Name = "txtSistolica";
            this.txtSistolica.Size = new System.Drawing.Size(80, 25);
            this.txtSistolica.TabIndex = 1;
            this.txtSistolica.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSistolica_KeyPress);
            
            // 
            // lblDiastolica
            // 
            this.lblDiastolica.AutoSize = true;
            this.lblDiastolica.Location = new System.Drawing.Point(15, 85);
            this.lblDiastolica.Name = "lblDiastolica";
            this.lblDiastolica.Size = new System.Drawing.Size(104, 15);
            this.lblDiastolica.TabIndex = 2;
            this.lblDiastolica.Text = "Pressão Diastólica:";
            
            // 
            // txtDiastolica
            // 
            this.txtDiastolica.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiastolica.Location = new System.Drawing.Point(15, 105);
            this.txtDiastolica.MaxLength = 3;
            this.txtDiastolica.Name = "txtDiastolica";
            this.txtDiastolica.Size = new System.Drawing.Size(80, 25);
            this.txtDiastolica.TabIndex = 3;
            this.txtDiastolica.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDiastolica_KeyPress);
            
            // 
            // lblGlicose
            // 
            this.lblGlicose.AutoSize = true;
            this.lblGlicose.Location = new System.Drawing.Point(15, 25);
            this.lblGlicose.Name = "lblGlicose";
            this.lblGlicose.Size = new System.Drawing.Size(90, 15);
            this.lblGlicose.TabIndex = 10;
            this.lblGlicose.Text = "Glicose (mg/dL):";
            this.lblGlicose.Visible = false;
            
            // 
            // txtGlicose
            // 
            this.txtGlicose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGlicose.Location = new System.Drawing.Point(15, 45);
            this.txtGlicose.MaxLength = 4;
            this.txtGlicose.Name = "txtGlicose";
            this.txtGlicose.Size = new System.Drawing.Size(80, 25);
            this.txtGlicose.TabIndex = 11;
            this.txtGlicose.Visible = false;
            this.txtGlicose.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGlicose_KeyPress);
            
            // 
            // lblPeso
            // 
            this.lblPeso.AutoSize = true;
            this.lblPeso.Location = new System.Drawing.Point(15, 25);
            this.lblPeso.Name = "lblPeso";
            this.lblPeso.Size = new System.Drawing.Size(59, 15);
            this.lblPeso.TabIndex = 12;
            this.lblPeso.Text = "Peso (kg):";
            this.lblPeso.Visible = false;
            
            // 
            // txtPeso
            // 
            this.txtPeso.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPeso.Location = new System.Drawing.Point(15, 45);
            this.txtPeso.MaxLength = 6;
            this.txtPeso.Name = "txtPeso";
            this.txtPeso.Size = new System.Drawing.Size(80, 25);
            this.txtPeso.TabIndex = 13;
            this.txtPeso.Visible = false;
            this.txtPeso.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPeso_KeyPress);
            this.txtPeso.TextChanged += new System.EventHandler(this.txtPeso_TextChanged);
            
            // 
            // lblAltura
            // 
            this.lblAltura.AutoSize = true;
            this.lblAltura.Location = new System.Drawing.Point(15, 85);
            this.lblAltura.Name = "lblAltura";
            this.lblAltura.Size = new System.Drawing.Size(67, 15);
            this.lblAltura.TabIndex = 14;
            this.lblAltura.Text = "Altura (cm):";
            this.lblAltura.Visible = false;
            
            // 
            // txtAltura
            // 
            this.txtAltura.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAltura.Location = new System.Drawing.Point(15, 105);
            this.txtAltura.MaxLength = 6;
            this.txtAltura.Name = "txtAltura";
            this.txtAltura.Size = new System.Drawing.Size(80, 25);
            this.txtAltura.TabIndex = 15;
            this.txtAltura.Visible = false;
            this.txtAltura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAltura_KeyPress);
            this.txtAltura.TextChanged += new System.EventHandler(this.txtAltura_TextChanged);
            
            // 
            // lblIMC
            // 
            this.lblIMC.AutoSize = true;
            this.lblIMC.Location = new System.Drawing.Point(15, 145);
            this.lblIMC.Name = "lblIMC";
            this.lblIMC.Size = new System.Drawing.Size(31, 15);
            this.lblIMC.TabIndex = 16;
            this.lblIMC.Text = "IMC:";
            this.lblIMC.Visible = false;
            
            // 
            // lblResultadoIMC
            // 
            this.lblResultadoIMC.AutoSize = true;
            this.lblResultadoIMC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultadoIMC.ForeColor = System.Drawing.Color.Blue;
            this.lblResultadoIMC.Location = new System.Drawing.Point(15, 165);
            this.lblResultadoIMC.Name = "lblResultadoIMC";
            this.lblResultadoIMC.Size = new System.Drawing.Size(36, 15);
            this.lblResultadoIMC.TabIndex = 17;
            this.lblResultadoIMC.Text = "IMC: -";
            this.lblResultadoIMC.Visible = false;
            
            // 
            // lblPressaoExemplo
            // 
            this.lblPressaoExemplo.AutoSize = true;
            this.lblPressaoExemplo.ForeColor = System.Drawing.Color.Gray;
            this.lblPressaoExemplo.Location = new System.Drawing.Point(125, 75);
            this.lblPressaoExemplo.Name = "lblPressaoExemplo";
            this.lblPressaoExemplo.Size = new System.Drawing.Size(125, 15);
            this.lblPressaoExemplo.TabIndex = 4;
            this.lblPressaoExemplo.Text = "Exemplo: 120 / 80";
            
            // 
            // lblDataHora
            // 
            this.lblDataHora.AutoSize = true;
            this.lblDataHora.Location = new System.Drawing.Point(15, 215);
            this.lblDataHora.Name = "lblDataHora";
            this.lblDataHora.Size = new System.Drawing.Size(66, 15);
            this.lblDataHora.TabIndex = 5;
            this.lblDataHora.Text = "Data/Hora:";
            
            // 
            // dateTimePickerMedicao
            // 
            this.dateTimePickerMedicao.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dateTimePickerMedicao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerMedicao.Location = new System.Drawing.Point(15, 235);
            this.dateTimePickerMedicao.Name = "dateTimePickerMedicao";
            this.dateTimePickerMedicao.ShowUpDown = true;
            this.dateTimePickerMedicao.Size = new System.Drawing.Size(150, 23);
            this.dateTimePickerMedicao.TabIndex = 6;
            
            // 
            // lblObservacoes
            // 
            this.lblObservacoes.AutoSize = true;
            this.lblObservacoes.Location = new System.Drawing.Point(15, 275);
            this.lblObservacoes.Name = "lblObservacoes";
            this.lblObservacoes.Size = new System.Drawing.Size(112, 15);
            this.lblObservacoes.TabIndex = 7;
            this.lblObservacoes.Text = "Observações (opc.):";
            
            // 
            // txtObservacoes
            // 
            this.txtObservacoes.Location = new System.Drawing.Point(15, 295);
            this.txtObservacoes.Multiline = true;
            this.txtObservacoes.Name = "txtObservacoes";
            this.txtObservacoes.Size = new System.Drawing.Size(330, 40);
            this.txtObservacoes.TabIndex = 8;
            
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.LightGreen;
            this.btnSalvar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalvar.Location = new System.Drawing.Point(12, 413);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(100, 35);
            this.btnSalvar.TabIndex = 2;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.LightCoral;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.Location = new System.Drawing.Point(130, 413);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 35);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            
            // 
            // FormEditarMedicao
            // 
            this.AcceptButton = this.btnSalvar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(384, 460);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.groupBoxDados);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormEditarMedicao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Editar Medição";
            this.groupBoxDados.ResumeLayout(false);
            this.groupBoxDados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}