namespace Controle_de_Pressão
{
    partial class FormDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBoasVindas;
        private System.Windows.Forms.GroupBox groupBoxResumo;
        private System.Windows.Forms.Label lblUltimaPressao;
        private System.Windows.Forms.Label lblCategoriaPressao;
        private System.Windows.Forms.Label lblDataPressao;
        private System.Windows.Forms.Label lblUltimaGlicose;
        private System.Windows.Forms.Label lblCategoriaGlicose;
        private System.Windows.Forms.Label lblDataGlicose;
        private System.Windows.Forms.Label lblUltimoPeso;
        private System.Windows.Forms.Label lblIMC;
        private System.Windows.Forms.Label lblDataPeso;
        private System.Windows.Forms.Label lblTotalMedicoes;
        private System.Windows.Forms.GroupBox groupBoxAcoes;
        private System.Windows.Forms.Button btnNovaPressao;
        private System.Windows.Forms.Button btnNovaGlicose;
        private System.Windows.Forms.Button btnNovoPeso;
        private System.Windows.Forms.Button btnHistorico;
        private System.Windows.Forms.Button btnRelatorios;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.GroupBox groupBoxEstatisticas;
        private System.Windows.Forms.Label lblEstatisticasTexto;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDashboard));
            lblBoasVindas = new Label();
            groupBoxResumo = new GroupBox();
            lblUltimaPressao = new Label();
            lblCategoriaPressao = new Label();
            lblDataPressao = new Label();
            lblUltimaGlicose = new Label();
            lblCategoriaGlicose = new Label();
            lblDataGlicose = new Label();
            lblUltimoPeso = new Label();
            lblIMC = new Label();
            lblDataPeso = new Label();
            lblTotalMedicoes = new Label();
            groupBoxAcoes = new GroupBox();
            btnNovaPressao = new Button();
            btnNovaGlicose = new Button();
            btnNovoPeso = new Button();
            btnHistorico = new Button();
            btnRelatorios = new Button();
            btnAtualizar = new Button();
            btnSair = new Button();
            groupBoxEstatisticas = new GroupBox();
            lblEstatisticasTexto = new Label();
            groupBoxResumo.SuspendLayout();
            groupBoxAcoes.SuspendLayout();
            groupBoxEstatisticas.SuspendLayout();
            SuspendLayout();
            // 
            // lblBoasVindas
            // 
            lblBoasVindas.AutoSize = true;
            lblBoasVindas.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblBoasVindas.Location = new Point(12, 9);
            lblBoasVindas.Name = "lblBoasVindas";
            lblBoasVindas.Size = new Size(133, 26);
            lblBoasVindas.TabIndex = 0;
            lblBoasVindas.Text = "Bem-vindo!";
            // 
            // groupBoxResumo
            // 
            groupBoxResumo.Controls.Add(lblUltimaPressao);
            groupBoxResumo.Controls.Add(lblCategoriaPressao);
            groupBoxResumo.Controls.Add(lblDataPressao);
            groupBoxResumo.Controls.Add(lblUltimaGlicose);
            groupBoxResumo.Controls.Add(lblCategoriaGlicose);
            groupBoxResumo.Controls.Add(lblDataGlicose);
            groupBoxResumo.Controls.Add(lblUltimoPeso);
            groupBoxResumo.Controls.Add(lblIMC);
            groupBoxResumo.Controls.Add(lblDataPeso);
            groupBoxResumo.Controls.Add(lblTotalMedicoes);
            groupBoxResumo.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            groupBoxResumo.Location = new Point(12, 50);
            groupBoxResumo.Name = "groupBoxResumo";
            groupBoxResumo.Size = new Size(400, 280);
            groupBoxResumo.TabIndex = 1;
            groupBoxResumo.TabStop = false;
            groupBoxResumo.Text = "Resumo das Medições";
            // 
            // lblUltimaPressao
            // 
            lblUltimaPressao.AutoSize = true;
            lblUltimaPressao.Font = new Font("Microsoft Sans Serif", 9F);
            lblUltimaPressao.Location = new Point(6, 25);
            lblUltimaPressao.Name = "lblUltimaPressao";
            lblUltimaPressao.Size = new Size(94, 15);
            lblUltimaPressao.TabIndex = 0;
            lblUltimaPressao.Text = "Última Pressão:";
            // 
            // lblCategoriaPressao
            // 
            lblCategoriaPressao.AutoSize = true;
            lblCategoriaPressao.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblCategoriaPressao.Location = new Point(6, 45);
            lblCategoriaPressao.Name = "lblCategoriaPressao";
            lblCategoriaPressao.Size = new Size(55, 13);
            lblCategoriaPressao.TabIndex = 1;
            lblCategoriaPressao.Text = "Categoria:";
            // 
            // lblDataPressao
            // 
            lblDataPressao.AutoSize = true;
            lblDataPressao.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblDataPressao.Location = new Point(6, 65);
            lblDataPressao.Name = "lblDataPressao";
            lblDataPressao.Size = new Size(33, 13);
            lblDataPressao.TabIndex = 2;
            lblDataPressao.Text = "Data:";
            // 
            // lblUltimaGlicose
            // 
            lblUltimaGlicose.AutoSize = true;
            lblUltimaGlicose.Font = new Font("Microsoft Sans Serif", 9F);
            lblUltimaGlicose.Location = new Point(6, 95);
            lblUltimaGlicose.Name = "lblUltimaGlicose";
            lblUltimaGlicose.Size = new Size(90, 15);
            lblUltimaGlicose.TabIndex = 3;
            lblUltimaGlicose.Text = "Última Glicose:";
            // 
            // lblCategoriaGlicose
            // 
            lblCategoriaGlicose.AutoSize = true;
            lblCategoriaGlicose.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblCategoriaGlicose.Location = new Point(6, 115);
            lblCategoriaGlicose.Name = "lblCategoriaGlicose";
            lblCategoriaGlicose.Size = new Size(55, 13);
            lblCategoriaGlicose.TabIndex = 4;
            lblCategoriaGlicose.Text = "Categoria:";
            // 
            // lblDataGlicose
            // 
            lblDataGlicose.AutoSize = true;
            lblDataGlicose.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblDataGlicose.Location = new Point(6, 135);
            lblDataGlicose.Name = "lblDataGlicose";
            lblDataGlicose.Size = new Size(33, 13);
            lblDataGlicose.TabIndex = 5;
            lblDataGlicose.Text = "Data:";
            // 
            // lblUltimoPeso
            // 
            lblUltimoPeso.AutoSize = true;
            lblUltimoPeso.Font = new Font("Microsoft Sans Serif", 9F);
            lblUltimoPeso.Location = new Point(6, 165);
            lblUltimoPeso.Name = "lblUltimoPeso";
            lblUltimoPeso.Size = new Size(77, 15);
            lblUltimoPeso.TabIndex = 6;
            lblUltimoPeso.Text = "Último Peso:";
            // 
            // lblIMC
            // 
            lblIMC.AutoSize = true;
            lblIMC.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblIMC.Location = new Point(6, 185);
            lblIMC.Name = "lblIMC";
            lblIMC.Size = new Size(29, 13);
            lblIMC.TabIndex = 7;
            lblIMC.Text = "IMC:";
            // 
            // lblDataPeso
            // 
            lblDataPeso.AutoSize = true;
            lblDataPeso.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblDataPeso.Location = new Point(6, 205);
            lblDataPeso.Name = "lblDataPeso";
            lblDataPeso.Size = new Size(33, 13);
            lblDataPeso.TabIndex = 8;
            lblDataPeso.Text = "Data:";
            // 
            // lblTotalMedicoes
            // 
            lblTotalMedicoes.AutoSize = true;
            lblTotalMedicoes.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            lblTotalMedicoes.Location = new Point(6, 240);
            lblTotalMedicoes.Name = "lblTotalMedicoes";
            lblTotalMedicoes.Size = new Size(129, 15);
            lblTotalMedicoes.TabIndex = 9;
            lblTotalMedicoes.Text = "Total de medições:";
            // 
            // groupBoxAcoes
            // 
            groupBoxAcoes.Controls.Add(btnNovaPressao);
            groupBoxAcoes.Controls.Add(btnNovaGlicose);
            groupBoxAcoes.Controls.Add(btnNovoPeso);
            groupBoxAcoes.Controls.Add(btnHistorico);
            groupBoxAcoes.Controls.Add(btnRelatorios);
            groupBoxAcoes.Controls.Add(btnAtualizar);
            groupBoxAcoes.Controls.Add(btnSair);
            groupBoxAcoes.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            groupBoxAcoes.Location = new Point(12, 350);
            groupBoxAcoes.Name = "groupBoxAcoes";
            groupBoxAcoes.Size = new Size(400, 200);
            groupBoxAcoes.TabIndex = 2;
            groupBoxAcoes.TabStop = false;
            groupBoxAcoes.Text = "Ações";
            // 
            // btnNovaPressao
            // 
            btnNovaPressao.BackColor = Color.FromArgb(0, 122, 204);
            btnNovaPressao.FlatStyle = FlatStyle.Flat;
            btnNovaPressao.ForeColor = Color.White;
            btnNovaPressao.Location = new Point(15, 25);
            btnNovaPressao.Name = "btnNovaPressao";
            btnNovaPressao.Size = new Size(120, 35);
            btnNovaPressao.TabIndex = 0;
            btnNovaPressao.Text = "Nova Pressão";
            btnNovaPressao.UseVisualStyleBackColor = false;
            btnNovaPressao.Click += btnNovaPressao_Click;
            // 
            // btnNovaGlicose
            // 
            btnNovaGlicose.BackColor = Color.FromArgb(0, 122, 204);
            btnNovaGlicose.FlatStyle = FlatStyle.Flat;
            btnNovaGlicose.ForeColor = Color.White;
            btnNovaGlicose.Location = new Point(150, 25);
            btnNovaGlicose.Name = "btnNovaGlicose";
            btnNovaGlicose.Size = new Size(120, 35);
            btnNovaGlicose.TabIndex = 1;
            btnNovaGlicose.Text = "Nova Glicose";
            btnNovaGlicose.UseVisualStyleBackColor = false;
            btnNovaGlicose.Click += btnNovaGlicose_Click;
            // 
            // btnNovoPeso
            // 
            btnNovoPeso.BackColor = Color.FromArgb(0, 122, 204);
            btnNovoPeso.FlatStyle = FlatStyle.Flat;
            btnNovoPeso.ForeColor = Color.White;
            btnNovoPeso.Location = new Point(285, 25);
            btnNovoPeso.Name = "btnNovoPeso";
            btnNovoPeso.Size = new Size(100, 35);
            btnNovoPeso.TabIndex = 2;
            btnNovoPeso.Text = "Novo Peso";
            btnNovoPeso.UseVisualStyleBackColor = false;
            btnNovoPeso.Click += btnNovoPeso_Click;
            // 
            // btnHistorico
            // 
            btnHistorico.BackColor = Color.FromArgb(70, 130, 180);
            btnHistorico.FlatStyle = FlatStyle.Flat;
            btnHistorico.ForeColor = Color.White;
            btnHistorico.Location = new Point(15, 70);
            btnHistorico.Name = "btnHistorico";
            btnHistorico.Size = new Size(120, 35);
            btnHistorico.TabIndex = 3;
            btnHistorico.Text = "Histórico";
            btnHistorico.UseVisualStyleBackColor = false;
            btnHistorico.Click += btnHistorico_Click;
            // 
            // btnRelatorios
            // 
            btnRelatorios.BackColor = Color.FromArgb(34, 139, 34);
            btnRelatorios.FlatStyle = FlatStyle.Flat;
            btnRelatorios.ForeColor = Color.White;
            btnRelatorios.Location = new Point(150, 70);
            btnRelatorios.Name = "btnRelatorios";
            btnRelatorios.Size = new Size(120, 35);
            btnRelatorios.TabIndex = 4;
            btnRelatorios.Text = "Relatórios";
            btnRelatorios.UseVisualStyleBackColor = false;
            btnRelatorios.Click += btnRelatorios_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.FromArgb(255, 165, 0);
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.ForeColor = Color.White;
            btnAtualizar.Location = new Point(285, 70);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(100, 35);
            btnAtualizar.TabIndex = 5;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(220, 20, 60);
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.ForeColor = Color.White;
            btnSair.Location = new Point(150, 120);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(120, 35);
            btnSair.TabIndex = 6;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // groupBoxEstatisticas
            // 
            groupBoxEstatisticas.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBoxEstatisticas.Controls.Add(lblEstatisticasTexto);
            groupBoxEstatisticas.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            groupBoxEstatisticas.Location = new Point(430, 50);
            groupBoxEstatisticas.Name = "groupBoxEstatisticas";
            groupBoxEstatisticas.Size = new Size(400, 500);
            groupBoxEstatisticas.TabIndex = 3;
            groupBoxEstatisticas.TabStop = false;
            groupBoxEstatisticas.Text = "Informações do Sistema";
            // 
            // lblEstatisticasTexto
            // 
            lblEstatisticasTexto.Font = new Font("Microsoft Sans Serif", 9F);
            lblEstatisticasTexto.Location = new Point(15, 30);
            lblEstatisticasTexto.Name = "lblEstatisticasTexto";
            lblEstatisticasTexto.Size = new Size(370, 450);
            lblEstatisticasTexto.TabIndex = 0;
            lblEstatisticasTexto.Text = resources.GetString("lblEstatisticasTexto.Text");
            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 580);
            Controls.Add(groupBoxEstatisticas);
            Controls.Add(groupBoxAcoes);
            Controls.Add(groupBoxResumo);
            Controls.Add(lblBoasVindas);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard - Controle de Saúde";
            groupBoxResumo.ResumeLayout(false);
            groupBoxResumo.PerformLayout();
            groupBoxAcoes.ResumeLayout(false);
            groupBoxEstatisticas.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}