namespace Controle_de_Pressão
{
    partial class FormRelatorios
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxFiltros;
        private System.Windows.Forms.Label lblTipoMedicao;
        private System.Windows.Forms.ComboBox cmbTipoMedicao;
        private System.Windows.Forms.Label lblDataInicio;
        private System.Windows.Forms.DateTimePicker dtpDataInicio;
        private System.Windows.Forms.Label lblDataFim;
        private System.Windows.Forms.DateTimePicker dtpDataFim;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.DataGridView dgvMedicoes;
        private System.Windows.Forms.GroupBox groupBoxEstatisticas;
        private System.Windows.Forms.Label lblTotalRegistros;
        private System.Windows.Forms.Label lblEstatisticas;
        private System.Windows.Forms.Label lblMediaPressao;
        private System.Windows.Forms.Label lblMediaGlicose;
        private System.Windows.Forms.Label lblMediaPeso;
        private System.Windows.Forms.GroupBox groupBoxExportacao;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Button btnExportarPDF;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.Label lblTitulo;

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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.groupBoxFiltros = new System.Windows.Forms.GroupBox();
            this.lblTipoMedicao = new System.Windows.Forms.Label();
            this.cmbTipoMedicao = new System.Windows.Forms.ComboBox();
            this.lblDataInicio = new System.Windows.Forms.Label();
            this.dtpDataInicio = new System.Windows.Forms.DateTimePicker();
            this.lblDataFim = new System.Windows.Forms.Label();
            this.dtpDataFim = new System.Windows.Forms.DateTimePicker();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.dgvMedicoes = new System.Windows.Forms.DataGridView();
            this.groupBoxEstatisticas = new System.Windows.Forms.GroupBox();
            this.lblTotalRegistros = new System.Windows.Forms.Label();
            this.lblEstatisticas = new System.Windows.Forms.Label();
            this.lblMediaPressao = new System.Windows.Forms.Label();
            this.lblMediaGlicose = new System.Windows.Forms.Label();
            this.lblMediaPeso = new System.Windows.Forms.Label();
            this.groupBoxExportacao = new System.Windows.Forms.GroupBox();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnExportarPDF = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.groupBoxFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicoes)).BeginInit();
            this.groupBoxEstatisticas.SuspendLayout();
            this.groupBoxExportacao.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(126, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Relatórios";
            
            // 
            // groupBoxFiltros
            // 
            this.groupBoxFiltros.Controls.Add(this.lblTipoMedicao);
            this.groupBoxFiltros.Controls.Add(this.cmbTipoMedicao);
            this.groupBoxFiltros.Controls.Add(this.lblDataInicio);
            this.groupBoxFiltros.Controls.Add(this.dtpDataInicio);
            this.groupBoxFiltros.Controls.Add(this.lblDataFim);
            this.groupBoxFiltros.Controls.Add(this.dtpDataFim);
            this.groupBoxFiltros.Controls.Add(this.btnFiltrar);
            this.groupBoxFiltros.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxFiltros.Location = new System.Drawing.Point(12, 50);
            this.groupBoxFiltros.Name = "groupBoxFiltros";
            this.groupBoxFiltros.Size = new System.Drawing.Size(600, 80);
            this.groupBoxFiltros.TabIndex = 1;
            this.groupBoxFiltros.TabStop = false;
            this.groupBoxFiltros.Text = "Filtros";
            
            // 
            // lblTipoMedicao
            // 
            this.lblTipoMedicao.AutoSize = true;
            this.lblTipoMedicao.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTipoMedicao.Location = new System.Drawing.Point(15, 25);
            this.lblTipoMedicao.Name = "lblTipoMedicao";
            this.lblTipoMedicao.Size = new System.Drawing.Size(35, 15);
            this.lblTipoMedicao.TabIndex = 0;
            this.lblTipoMedicao.Text = "Tipo:";
            
            // 
            // cmbTipoMedicao
            // 
            this.cmbTipoMedicao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoMedicao.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbTipoMedicao.Location = new System.Drawing.Point(15, 43);
            this.cmbTipoMedicao.Name = "cmbTipoMedicao";
            this.cmbTipoMedicao.Size = new System.Drawing.Size(100, 23);
            this.cmbTipoMedicao.TabIndex = 1;
            
            // 
            // lblDataInicio
            // 
            this.lblDataInicio.AutoSize = true;
            this.lblDataInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDataInicio.Location = new System.Drawing.Point(130, 25);
            this.lblDataInicio.Name = "lblDataInicio";
            this.lblDataInicio.Size = new System.Drawing.Size(69, 15);
            this.lblDataInicio.TabIndex = 2;
            this.lblDataInicio.Text = "Data Início:";
            
            // 
            // dtpDataInicio
            // 
            this.dtpDataInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpDataInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataInicio.Location = new System.Drawing.Point(130, 43);
            this.dtpDataInicio.Name = "dtpDataInicio";
            this.dtpDataInicio.Size = new System.Drawing.Size(100, 21);
            this.dtpDataInicio.TabIndex = 3;
            
            // 
            // lblDataFim
            // 
            this.lblDataFim.AutoSize = true;
            this.lblDataFim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDataFim.Location = new System.Drawing.Point(245, 25);
            this.lblDataFim.Name = "lblDataFim";
            this.lblDataFim.Size = new System.Drawing.Size(59, 15);
            this.lblDataFim.TabIndex = 4;
            this.lblDataFim.Text = "Data Fim:";
            
            // 
            // dtpDataFim
            // 
            this.dtpDataFim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpDataFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataFim.Location = new System.Drawing.Point(245, 43);
            this.dtpDataFim.Name = "dtpDataFim";
            this.dtpDataFim.Size = new System.Drawing.Size(100, 21);
            this.dtpDataFim.TabIndex = 5;
            
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnFiltrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.Location = new System.Drawing.Point(365, 40);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(80, 30);
            this.btnFiltrar.TabIndex = 6;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            
            // 
            // dgvMedicoes
            // 
            this.dgvMedicoes.AllowUserToAddRows = false;
            this.dgvMedicoes.AllowUserToDeleteRows = false;
            this.dgvMedicoes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMedicoes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicoes.Location = new System.Drawing.Point(12, 150);
            this.dgvMedicoes.Name = "dgvMedicoes";
            this.dgvMedicoes.ReadOnly = true;
            this.dgvMedicoes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicoes.Size = new System.Drawing.Size(780, 350);
            this.dgvMedicoes.TabIndex = 2;
            
            // 
            // groupBoxEstatisticas
            // 
            this.groupBoxEstatisticas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxEstatisticas.Controls.Add(this.lblTotalRegistros);
            this.groupBoxEstatisticas.Controls.Add(this.lblEstatisticas);
            this.groupBoxEstatisticas.Controls.Add(this.lblMediaPressao);
            this.groupBoxEstatisticas.Controls.Add(this.lblMediaGlicose);
            this.groupBoxEstatisticas.Controls.Add(this.lblMediaPeso);
            this.groupBoxEstatisticas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxEstatisticas.Location = new System.Drawing.Point(630, 50);
            this.groupBoxEstatisticas.Name = "groupBoxEstatisticas";
            this.groupBoxEstatisticas.Size = new System.Drawing.Size(300, 140);
            this.groupBoxEstatisticas.TabIndex = 3;
            this.groupBoxEstatisticas.TabStop = false;
            this.groupBoxEstatisticas.Text = "Estatísticas";
            
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTotalRegistros.Location = new System.Drawing.Point(10, 25);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(106, 15);
            this.lblTotalRegistros.TabIndex = 0;
            this.lblTotalRegistros.Text = "Total de registros:";
            
            // 
            // lblEstatisticas
            // 
            this.lblEstatisticas.AutoSize = true;
            this.lblEstatisticas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEstatisticas.Location = new System.Drawing.Point(10, 45);
            this.lblEstatisticas.Name = "lblEstatisticas";
            this.lblEstatisticas.Size = new System.Drawing.Size(74, 15);
            this.lblEstatisticas.TabIndex = 1;
            this.lblEstatisticas.Text = "Estatísticas:";
            
            // 
            // lblMediaPressao
            // 
            this.lblMediaPressao.AutoSize = true;
            this.lblMediaPressao.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMediaPressao.Location = new System.Drawing.Point(10, 65);
            this.lblMediaPressao.Name = "lblMediaPressao";
            this.lblMediaPressao.Size = new System.Drawing.Size(93, 15);
            this.lblMediaPressao.TabIndex = 2;
            this.lblMediaPressao.Text = "Pressão média:";
            
            // 
            // lblMediaGlicose
            // 
            this.lblMediaGlicose.AutoSize = true;
            this.lblMediaGlicose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMediaGlicose.Location = new System.Drawing.Point(10, 85);
            this.lblMediaGlicose.Name = "lblMediaGlicose";
            this.lblMediaGlicose.Size = new System.Drawing.Size(89, 15);
            this.lblMediaGlicose.TabIndex = 3;
            this.lblMediaGlicose.Text = "Glicose média:";
            
            // 
            // lblMediaPeso
            // 
            this.lblMediaPeso.AutoSize = true;
            this.lblMediaPeso.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMediaPeso.Location = new System.Drawing.Point(10, 105);
            this.lblMediaPeso.Name = "lblMediaPeso";
            this.lblMediaPeso.Size = new System.Drawing.Size(79, 15);
            this.lblMediaPeso.TabIndex = 4;
            this.lblMediaPeso.Text = "Peso médio:";
            
            // 
            // groupBoxExportacao
            // 
            this.groupBoxExportacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxExportacao.Controls.Add(this.btnExportarExcel);
            this.groupBoxExportacao.Controls.Add(this.btnExportarPDF);
            this.groupBoxExportacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxExportacao.Location = new System.Drawing.Point(12, 520);
            this.groupBoxExportacao.Name = "groupBoxExportacao";
            this.groupBoxExportacao.Size = new System.Drawing.Size(300, 80);
            this.groupBoxExportacao.TabIndex = 4;
            this.groupBoxExportacao.TabStop = false;
            this.groupBoxExportacao.Text = "Exportação";
            
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.btnExportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnExportarExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportarExcel.Location = new System.Drawing.Point(15, 30);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(120, 35);
            this.btnExportarExcel.TabIndex = 0;
            this.btnExportarExcel.Text = "Exportar Excel";
            this.btnExportarExcel.UseVisualStyleBackColor = false;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            
            // 
            // btnExportarPDF
            // 
            this.btnExportarPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(20)))), ((int)(((byte)(60)))));
            this.btnExportarPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnExportarPDF.ForeColor = System.Drawing.Color.White;
            this.btnExportarPDF.Location = new System.Drawing.Point(150, 30);
            this.btnExportarPDF.Name = "btnExportarPDF";
            this.btnExportarPDF.Size = new System.Drawing.Size(120, 35);
            this.btnExportarPDF.TabIndex = 1;
            this.btnExportarPDF.Text = "Exportar PDF";
            this.btnExportarPDF.UseVisualStyleBackColor = false;
            this.btnExportarPDF.Click += new System.EventHandler(this.btnExportarPDF_Click);
            
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.Location = new System.Drawing.Point(717, 570);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(75, 30);
            this.btnFechar.TabIndex = 5;
            this.btnFechar.Text = "Fechar";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            
            // 
            // FormRelatorios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.groupBoxExportacao);
            this.Controls.Add(this.groupBoxEstatisticas);
            this.Controls.Add(this.dgvMedicoes);
            this.Controls.Add(this.groupBoxFiltros);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormRelatorios";
            this.Text = "Relatórios - Controle de Saúde";
            this.groupBoxFiltros.ResumeLayout(false);
            this.groupBoxFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicoes)).EndInit();
            this.groupBoxEstatisticas.ResumeLayout(false);
            this.groupBoxEstatisticas.PerformLayout();
            this.groupBoxExportacao.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}