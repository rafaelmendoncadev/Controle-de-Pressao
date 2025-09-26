using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controle_de_Pressão.Data;
using Controle_de_Pressão.Models;

namespace Controle_de_Pressão
{
    public partial class FormDashboard : Form
    {
        private readonly MedicaoRepository _medicaoRepository;
        private readonly UsuarioRepository _usuarioRepository;

        public FormDashboard()
        {
            InitializeComponent();
            _medicaoRepository = new MedicaoRepository();
            _usuarioRepository = new UsuarioRepository();
            this.StartPosition = FormStartPosition.CenterScreen;
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                // Removido requisito de estar logado: o aplicativo inicia diretamente no dashboard
                var usuarioId = SessaoUsuario.GetUsuarioId();
                lblBoasVindas.Text = $"Bem-vindo(a), {SessaoUsuario.GetNomeUsuario()}!";

                // Carregar resumos das últimas medições
                CarregarResumoMedicoes(usuarioId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarResumoMedicoes(int usuarioId)
        {
            // Última pressão
            var ultimaPressao = _medicaoRepository.GetUltimaPorTipo(usuarioId, TipoMedicao.Pressao);
            if (ultimaPressao != null)
            {
                lblUltimaPressao.Text = $"Última Pressão: {ultimaPressao.PressaoFormatada}";
                lblCategoriaPressao.Text = $"Categoria: {ultimaPressao.CategoriaPressao}";
                lblDataPressao.Text = $"Data: {ultimaPressao.DataHora:dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblUltimaPressao.Text = "Nenhuma medição de pressão registrada";
                lblCategoriaPressao.Text = "";
                lblDataPressao.Text = "";
            }

            // Última glicose
            var ultimaGlicose = _medicaoRepository.GetUltimaPorTipo(usuarioId, TipoMedicao.Glicose);
            if (ultimaGlicose != null)
            {
                lblUltimaGlicose.Text = $"Última Glicose: {ultimaGlicose.ValorGlicose:0} mg/dL";
                lblCategoriaGlicose.Text = $"Categoria: {ultimaGlicose.CategoriaGlicose}";
                lblDataGlicose.Text = $"Data: {ultimaGlicose.DataHora:dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblUltimaGlicose.Text = "Nenhuma medição de glicose registrada";
                lblCategoriaGlicose.Text = "";
                lblDataGlicose.Text = "";
            }

            // Último peso/altura
            var ultimoPeso = _medicaoRepository.GetUltimaPorTipo(usuarioId, TipoMedicao.Peso);
            if (ultimoPeso != null)
            {
                lblUltimoPeso.Text = $"Peso: {ultimoPeso.Peso:0.0}kg | Altura: {ultimoPeso.Altura:0.0}cm";
                lblIMC.Text = $"IMC: {ultimoPeso.IMC:0.0} ({ultimoPeso.CategoriaIMC})";
                lblDataPeso.Text = $"Data: {ultimoPeso.DataHora:dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblUltimoPeso.Text = "Nenhuma medição de peso registrada";
                lblIMC.Text = "";
                lblDataPeso.Text = "";
            }

            // Estatísticas
            var totalMedicoes = _medicaoRepository.GetTotalMedicoesPorUsuario(usuarioId);
            lblTotalMedicoes.Text = $"Total de medições: {totalMedicoes}";
        }

        private void btnNovaPressao_Click(object sender, EventArgs e)
        {
            var form = new FormNovaMedicao(TipoMedicao.Pressao);
            if (form.ShowDialog() == DialogResult.OK)
            {
                CarregarDados();
            }
        }

        private void btnNovaGlicose_Click(object sender, EventArgs e)
        {
            var form = new FormNovaMedicao(TipoMedicao.Glicose);
            if (form.ShowDialog() == DialogResult.OK)
            {
                CarregarDados();
            }
        }

        private void btnNovoPeso_Click(object sender, EventArgs e)
        {
            var form = new FormNovaMedicao(TipoMedicao.Peso);
            if (form.ShowDialog() == DialogResult.OK)
            {
                CarregarDados();
            }
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            var form = new FormHistorico();
            form.ShowDialog();
        }

        private void btnRelatorios_Click(object sender, EventArgs e)
        {
            var form = new FormRelatorios();
            form.ShowDialog();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Deseja realmente sair do sistema?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Encerra a aplicação sem voltar para a tela de login
                SessaoUsuario.Logout();
                Application.Exit();
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarDados();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Deseja realmente sair do sistema?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SessaoUsuario.Logout();
                Application.Exit();
            }
            else
            {
                e.Cancel = true;
            }

            base.OnFormClosing(e);
        }
    }
}