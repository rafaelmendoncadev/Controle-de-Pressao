namespace Controle_de_Pressão
{
    partial class FormHistorico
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
            dataGridViewHistorico = new DataGridView();
            lblTotalRegistros = new Label();
            btnFechar = new Button();
            btnAtualizar = new Button();
            btnExportar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            panelBotoes = new Panel();
            panelLegenda = new Panel();
            lblLegenda = new Label();
            lblNormal = new Label();
            lblPreHipertensao = new Label();
            lblHipertensao1 = new Label();
            lblHipertensao2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewHistorico).BeginInit();
            panelBotoes.SuspendLayout();
            panelLegenda.SuspendLayout();
            SuspendLayout();
            
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(207, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Histórico de Medições";
            
            // 
            // dataGridViewHistorico
            // 
            dataGridViewHistorico.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHistorico.Location = new Point(12, 47);
            dataGridViewHistorico.Name = "dataGridViewHistorico";
            dataGridViewHistorico.Size = new Size(776, 350);
            dataGridViewHistorico.TabIndex = 1;
            
            // 
            // panelLegenda
            // 
            panelLegenda.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelLegenda.Controls.Add(lblHipertensao2);
            panelLegenda.Controls.Add(lblHipertensao1);
            panelLegenda.Controls.Add(lblPreHipertensao);
            panelLegenda.Controls.Add(lblNormal);
            panelLegenda.Controls.Add(lblLegenda);
            panelLegenda.Location = new Point(12, 403);
            panelLegenda.Name = "panelLegenda";
            panelLegenda.Size = new Size(776, 50);
            panelLegenda.TabIndex = 2;
            
            // 
            // lblLegenda
            // 
            lblLegenda.AutoSize = true;
            lblLegenda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLegenda.Location = new Point(3, 5);
            lblLegenda.Name = "lblLegenda";
            lblLegenda.Size = new Size(56, 15);
            lblLegenda.TabIndex = 0;
            lblLegenda.Text = "Legenda:";
            
            // 
            // lblNormal
            // 
            lblNormal.AutoSize = true;
            lblNormal.BackColor = Color.LightGreen;
            lblNormal.BorderStyle = BorderStyle.FixedSingle;
            lblNormal.Location = new Point(3, 25);
            lblNormal.Name = "lblNormal";
            lblNormal.Padding = new Padding(5);
            lblNormal.Size = new Size(53, 27);
            lblNormal.TabIndex = 1;
            lblNormal.Text = "Normal";
            
            // 
            // lblPreHipertensao
            // 
            lblPreHipertensao.AutoSize = true;
            lblPreHipertensao.BackColor = Color.LightYellow;
            lblPreHipertensao.BorderStyle = BorderStyle.FixedSingle;
            lblPreHipertensao.Location = new Point(70, 25);
            lblPreHipertensao.Name = "lblPreHipertensao";
            lblPreHipertensao.Padding = new Padding(5);
            lblPreHipertensao.Size = new Size(95, 27);
            lblPreHipertensao.TabIndex = 2;
            lblPreHipertensao.Text = "Pré-hipertensão";
            
            // 
            // lblHipertensao1
            // 
            lblHipertensao1.AutoSize = true;
            lblHipertensao1.BackColor = Color.LightPink;
            lblHipertensao1.BorderStyle = BorderStyle.FixedSingle;
            lblHipertensao1.Location = new Point(180, 25);
            lblHipertensao1.Name = "lblHipertensao1";
            lblHipertensao1.Padding = new Padding(5);
            lblHipertensao1.Size = new Size(125, 27);
            lblHipertensao1.TabIndex = 3;
            lblHipertensao1.Text = "Hipertensão estágio 1";
            
            // 
            // lblHipertensao2
            // 
            lblHipertensao2.AutoSize = true;
            lblHipertensao2.BackColor = Color.LightCoral;
            lblHipertensao2.BorderStyle = BorderStyle.FixedSingle;
            lblHipertensao2.Location = new Point(320, 25);
            lblHipertensao2.Name = "lblHipertensao2";
            lblHipertensao2.Padding = new Padding(5);
            lblHipertensao2.Size = new Size(125, 27);
            lblHipertensao2.TabIndex = 4;
            lblHipertensao2.Text = "Hipertensão estágio 2";
            
            // 
            // panelBotoes
            // 
            panelBotoes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelBotoes.Controls.Add(lblTotalRegistros);
            panelBotoes.Controls.Add(btnEditar);
            panelBotoes.Controls.Add(btnExcluir);
            panelBotoes.Controls.Add(btnExportar);
            panelBotoes.Controls.Add(btnAtualizar);
            panelBotoes.Controls.Add(btnFechar);
            panelBotoes.Location = new Point(12, 459);
            panelBotoes.Name = "panelBotoes";
            panelBotoes.Size = new Size(776, 40);
            panelBotoes.TabIndex = 3;
            
            // 
            // lblTotalRegistros
            // 
            lblTotalRegistros.AutoSize = true;
            lblTotalRegistros.Location = new Point(3, 12);
            lblTotalRegistros.Name = "lblTotalRegistros";
            lblTotalRegistros.Size = new Size(106, 15);
            lblTotalRegistros.TabIndex = 0;
            lblTotalRegistros.Text = "Total de registros: 0";
            
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditar.BackColor = Color.LightBlue;
            btnEditar.Location = new Point(340, 5);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 30);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExcluir.BackColor = Color.LightPink;
            btnExcluir.Location = new Point(430, 5);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 30);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            
            // 
            // btnAtualizar
            // 
            btnAtualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAtualizar.BackColor = Color.LightGreen;
            btnAtualizar.Location = new Point(531, 5);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(75, 30);
            btnAtualizar.TabIndex = 6;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            
            // 
            // btnExportar
            // 
            btnExportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportar.BackColor = Color.LightGray;
            btnExportar.Location = new Point(620, 5);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(75, 30);
            btnExportar.TabIndex = 7;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            
            // 
            // btnFechar
            // 
            btnFechar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFechar.BackColor = Color.LightCoral;
            btnFechar.Location = new Point(710, 5);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(75, 30);
            btnFechar.TabIndex = 8;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = false;
            btnFechar.Click += btnFechar_Click;
            
            // 
            // FormHistorico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 511);
            Controls.Add(panelBotoes);
            Controls.Add(panelLegenda);
            Controls.Add(dataGridViewHistorico);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(600, 400);
            Name = "FormHistorico";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Histórico de Medições";
            ((System.ComponentModel.ISupportInitialize)dataGridViewHistorico).EndInit();
            panelBotoes.ResumeLayout(false);
            panelBotoes.PerformLayout();
            panelLegenda.ResumeLayout(false);
            panelLegenda.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dataGridViewHistorico;
        private Label lblTotalRegistros;
        private Button btnFechar;
        private Button btnAtualizar;
        private Button btnExportar;
        private Button btnEditar;
        private Button btnExcluir;
        private Panel panelBotoes;
        private Panel panelLegenda;
        private Label lblLegenda;
        private Label lblNormal;
        private Label lblPreHipertensao;
        private Label lblHipertensao1;
        private Label lblHipertensao2;
    }
}