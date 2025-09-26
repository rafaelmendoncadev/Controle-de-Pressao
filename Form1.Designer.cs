namespace Controle_de_Pressão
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
            lblTitulo = new Label();
            lblUltimaMedicao = new Label();
            lblDataUltimaMedicao = new Label();
            lblCategoriaUltimaMedicao = new Label();
            lblTotalMedicoes = new Label();
            btnNovaMedicao = new Button();
            btnHistorico = new Button();
            groupBoxResumo = new GroupBox();
            groupBoxAcoes = new GroupBox();
            SuspendLayout();
            
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(295, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Controle de Pressão Arterial";
            
            // 
            // groupBoxResumo
            // 
            groupBoxResumo.Controls.Add(lblTotalMedicoes);
            groupBoxResumo.Controls.Add(lblCategoriaUltimaMedicao);
            groupBoxResumo.Controls.Add(lblDataUltimaMedicao);
            groupBoxResumo.Controls.Add(lblUltimaMedicao);
            groupBoxResumo.Location = new Point(12, 52);
            groupBoxResumo.Name = "groupBoxResumo";
            groupBoxResumo.Size = new Size(460, 140);
            groupBoxResumo.TabIndex = 1;
            groupBoxResumo.TabStop = false;
            groupBoxResumo.Text = "Resumo";
            
            // 
            // lblUltimaMedicao
            // 
            lblUltimaMedicao.AutoSize = true;
            lblUltimaMedicao.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUltimaMedicao.Location = new Point(15, 25);
            lblUltimaMedicao.Name = "lblUltimaMedicao";
            lblUltimaMedicao.Size = new Size(181, 21);
            lblUltimaMedicao.TabIndex = 0;
            lblUltimaMedicao.Text = "Nenhuma medição registrada";
            
            // 
            // lblDataUltimaMedicao
            // 
            lblDataUltimaMedicao.AutoSize = true;
            lblDataUltimaMedicao.Location = new Point(15, 55);
            lblDataUltimaMedicao.Name = "lblDataUltimaMedicao";
            lblDataUltimaMedicao.Size = new Size(0, 15);
            lblDataUltimaMedicao.TabIndex = 1;
            
            // 
            // lblCategoriaUltimaMedicao
            // 
            lblCategoriaUltimaMedicao.AutoSize = true;
            lblCategoriaUltimaMedicao.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategoriaUltimaMedicao.Location = new Point(15, 80);
            lblCategoriaUltimaMedicao.Name = "lblCategoriaUltimaMedicao";
            lblCategoriaUltimaMedicao.Size = new Size(0, 19);
            lblCategoriaUltimaMedicao.TabIndex = 2;
            
            // 
            // lblTotalMedicoes
            // 
            lblTotalMedicoes.AutoSize = true;
            lblTotalMedicoes.Location = new Point(15, 110);
            lblTotalMedicoes.Name = "lblTotalMedicoes";
            lblTotalMedicoes.Size = new Size(108, 15);
            lblTotalMedicoes.TabIndex = 3;
            lblTotalMedicoes.Text = "Total de medições: 0";
            
            // 
            // groupBoxAcoes
            // 
            groupBoxAcoes.Controls.Add(btnHistorico);
            groupBoxAcoes.Controls.Add(btnNovaMedicao);
            groupBoxAcoes.Location = new Point(12, 208);
            groupBoxAcoes.Name = "groupBoxAcoes";
            groupBoxAcoes.Size = new Size(460, 80);
            groupBoxAcoes.TabIndex = 2;
            groupBoxAcoes.TabStop = false;
            groupBoxAcoes.Text = "Ações";
            
            // 
            // btnNovaMedicao
            // 
            btnNovaMedicao.BackColor = Color.LightGreen;
            btnNovaMedicao.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNovaMedicao.Location = new Point(15, 25);
            btnNovaMedicao.Name = "btnNovaMedicao";
            btnNovaMedicao.Size = new Size(120, 40);
            btnNovaMedicao.TabIndex = 0;
            btnNovaMedicao.Text = "Nova Medição";
            btnNovaMedicao.UseVisualStyleBackColor = false;
            btnNovaMedicao.Click += btnNovaMedicao_Click;
            
            // 
            // btnHistorico
            // 
            btnHistorico.BackColor = Color.LightBlue;
            btnHistorico.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHistorico.Location = new Point(150, 25);
            btnHistorico.Name = "btnHistorico";
            btnHistorico.Size = new Size(120, 40);
            btnHistorico.TabIndex = 1;
            btnHistorico.Text = "Histórico";
            btnHistorico.UseVisualStyleBackColor = false;
            btnHistorico.Click += btnHistorico_Click;
            
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 311);
            Controls.Add(groupBoxAcoes);
            Controls.Add(groupBoxResumo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Controle de Pressão Arterial";
            groupBoxResumo.ResumeLayout(false);
            groupBoxResumo.PerformLayout();
            groupBoxAcoes.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblUltimaMedicao;
        private Label lblDataUltimaMedicao;
        private Label lblCategoriaUltimaMedicao;
        private Label lblTotalMedicoes;
        private Button btnNovaMedicao;
        private Button btnHistorico;
        private GroupBox groupBoxResumo;
        private GroupBox groupBoxAcoes;
    }
}
