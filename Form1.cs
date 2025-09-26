using Controle_de_Pressão.Data;
using Controle_de_Pressão.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Controle_de_Pressão
{
    public partial class Form1 : Form
    {
        private readonly MedicaoRepository _repository;

        public Form1()
        {
            InitializeComponent();
            _repository = new MedicaoRepository();
            this.Text = "Controle de Pressão Arterial";
            AtualizarResumo();
        }

        private void AtualizarResumo()
        {
            try
            {
                var ultimaMedicao = _repository.GetUltima();
                var totalMedicoes = _repository.GetTotalMedicoes();

                lblTotalMedicoes.Text = $"Total de medições: {totalMedicoes}";

                if (ultimaMedicao != null)
                {
                    lblUltimaMedicao.Text = $"Última medição: {ultimaMedicao.ValorFormatado}";
                    lblDataUltimaMedicao.Text = $"Data: {ultimaMedicao.DataHora:dd/MM/yyyy HH:mm}";
                    
                    var categoria = ultimaMedicao.Tipo switch
                    {
                        TipoMedicao.Pressao => ultimaMedicao.CategoriaPressao,
                        TipoMedicao.Glicose => ultimaMedicao.CategoriaGlicose,
                        TipoMedicao.Peso => ultimaMedicao.CategoriaIMC,
                        _ => "N/A"
                    };
                    
                    lblCategoriaUltimaMedicao.Text = $"Categoria: {categoria}";
                    
                    // Definir cor da categoria
                    switch (categoria)
                    {
                        case "Normal":
                            lblCategoriaUltimaMedicao.ForeColor = Color.Green;
                            break;
                        case "Pré-hipertensão":
                        case "Pré-diabetes":
                            lblCategoriaUltimaMedicao.ForeColor = Color.Orange;
                            break;
                        case "Hipertensão estágio 1":
                        case "Diabetes":
                            lblCategoriaUltimaMedicao.ForeColor = Color.Red;
                            break;
                        case "Hipertensão estágio 2":
                            lblCategoriaUltimaMedicao.ForeColor = Color.DarkRed;
                            break;
                        case "Hipoglicemia":
                            lblCategoriaUltimaMedicao.ForeColor = Color.Blue;
                            break;
                        default:
                            lblCategoriaUltimaMedicao.ForeColor = Color.Black;
                            break;
                    }
                }
                else
                {
                    lblUltimaMedicao.Text = "Nenhuma medição registrada";
                    lblDataUltimaMedicao.Text = "";
                    lblCategoriaUltimaMedicao.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNovaMedicao_Click(object sender, EventArgs e)
        {
            var formNovaMedicao = new FormNovaMedicao();
            if (formNovaMedicao.ShowDialog() == DialogResult.OK)
            {
                AtualizarResumo();
            }
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            var formHistorico = new FormHistorico();
            formHistorico.ShowDialog();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AtualizarResumo();
        }
    }
}
