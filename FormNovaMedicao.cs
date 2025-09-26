using Controle_de_Pressão.Data;
using Controle_de_Pressão.Models;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Controle_de_Pressão
{
    public partial class FormNovaMedicao : Form
    {
        private readonly MedicaoRepository _repository;
        private readonly TipoMedicao _tipoMedicao;

        public FormNovaMedicao(TipoMedicao tipoMedicao = TipoMedicao.Pressao)
        {
            InitializeComponent();
            _repository = new MedicaoRepository();
            _tipoMedicao = tipoMedicao;
            
            // Configurar DateTimePicker para data/hora atual
            dateTimePickerMedicao.Value = DateTime.Now;
            
            ConfigurarFormularioPorTipo();
        }

        private void ConfigurarFormularioPorTipo()
        {
            switch (_tipoMedicao)
            {
                case TipoMedicao.Pressao:
                    ConfigurarFormularioPressao();
                    break;
                case TipoMedicao.Glicose:
                    ConfigurarFormularioGlicose();
                    break;
                case TipoMedicao.Peso:
                    ConfigurarFormularioPeso();
                    break;
            }
        }

        private void ConfigurarFormularioPressao()
        {
            this.Text = "Nova Medição de Pressão";
            lblTitulo.Text = "Registrar Pressão Arterial";
            
            // Mostrar campos de pressão
            lblSistolica.Visible = true;
            txtSistolica.Visible = true;
            lblDiastolica.Visible = true;
            txtDiastolica.Visible = true;
            lblPressaoExemplo.Visible = true;
            
            // Ocultar campos de glicose e peso
            lblGlicose.Visible = false;
            txtGlicose.Visible = false;
            lblPeso.Visible = false;
            txtPeso.Visible = false;
            lblAltura.Visible = false;
            txtAltura.Visible = false;
            lblIMC.Visible = false;
            lblResultadoIMC.Visible = false;
        }

        private void ConfigurarFormularioGlicose()
        {
            this.Text = "Nova Medição de Glicose";
            lblTitulo.Text = "Registrar Glicemia";
            
            // Ocultar campos de pressão
            lblSistolica.Visible = false;
            txtSistolica.Visible = false;
            lblDiastolica.Visible = false;
            txtDiastolica.Visible = false;
            lblPressaoExemplo.Visible = false;
            
            // Mostrar campo de glicose
            lblGlicose.Visible = true;
            txtGlicose.Visible = true;
            
            // Ocultar campos de peso
            lblPeso.Visible = false;
            txtPeso.Visible = false;
            lblAltura.Visible = false;
            txtAltura.Visible = false;
            lblIMC.Visible = false;
            lblResultadoIMC.Visible = false;
        }

        private void ConfigurarFormularioPeso()
        {
            this.Text = "Nova Medição de Peso/Altura";
            lblTitulo.Text = "Registrar Peso e Altura";
            
            // Ocultar campos de pressão
            lblSistolica.Visible = false;
            txtSistolica.Visible = false;
            lblDiastolica.Visible = false;
            txtDiastolica.Visible = false;
            lblPressaoExemplo.Visible = false;
            
            // Ocultar campo de glicose
            lblGlicose.Visible = false;
            txtGlicose.Visible = false;
            
            // Mostrar campos de peso
            lblPeso.Visible = true;
            txtPeso.Visible = true;
            lblAltura.Visible = true;
            txtAltura.Visible = true;
            lblIMC.Visible = true;
            lblResultadoIMC.Visible = true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SessaoUsuario.IsLogado)
                {
                    MessageBox.Show("Usuário não está logado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validar campos
                if (!ValidarCampos())
                    return;

                var medicao = new Medicao
                {
                    UsuarioId = SessaoUsuario.GetUsuarioId(),
                    Tipo = _tipoMedicao,
                    DataHora = dateTimePickerMedicao.Value,
                    Observacoes = string.IsNullOrWhiteSpace(txtObservacoes.Text) ? null : txtObservacoes.Text.Trim()
                };

                // Configurar valores específicos por tipo
                switch (_tipoMedicao)
                {
                    case TipoMedicao.Pressao:
                        medicao.PressaoSistolica = int.Parse(txtSistolica.Text);
                        medicao.PressaoDiastolica = int.Parse(txtDiastolica.Text);
                        break;
                    case TipoMedicao.Glicose:
                        medicao.ValorGlicose = decimal.Parse(txtGlicose.Text, CultureInfo.InvariantCulture);
                        break;
                    case TipoMedicao.Peso:
                        medicao.Peso = decimal.Parse(txtPeso.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                        medicao.Altura = decimal.Parse(txtAltura.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                        break;
                }

                _repository.Insert(medicao);

                MessageBox.Show("Medição salva com sucesso!", "Sucesso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar medição: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidarCampos()
        {
            switch (_tipoMedicao)
            {
                case TipoMedicao.Pressao:
                    return ValidarCamposPressao();
                case TipoMedicao.Glicose:
                    return ValidarCamposGlicose();
                case TipoMedicao.Peso:
                    return ValidarCamposPeso();
                default:
                    return false;
            }
        }

        private bool ValidarCamposPressao()
        {
            // Validar pressão sistólica
            if (string.IsNullOrWhiteSpace(txtSistolica.Text))
            {
                MessageBox.Show("Por favor, informe a pressão sistólica.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSistolica.Focus();
                return false;
            }

            if (!int.TryParse(txtSistolica.Text, out int sistolica) || sistolica <= 0 || sistolica > 300)
            {
                MessageBox.Show("Pressão sistólica deve ser um número válido entre 1 e 300.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSistolica.Focus();
                return false;
            }

            // Validar pressão diastólica
            if (string.IsNullOrWhiteSpace(txtDiastolica.Text))
            {
                MessageBox.Show("Por favor, informe a pressão diastólica.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiastolica.Focus();
                return false;
            }

            if (!int.TryParse(txtDiastolica.Text, out int diastolica) || diastolica <= 0 || diastolica > 200)
            {
                MessageBox.Show("Pressão diastólica deve ser um número válido entre 1 e 200.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiastolica.Focus();
                return false;
            }

            // Validar se sistólica é maior que diastólica
            if (sistolica <= diastolica)
            {
                MessageBox.Show("A pressão sistólica deve ser maior que a diastólica.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSistolica.Focus();
                return false;
            }

            return true;
        }

        private bool ValidarCamposGlicose()
        {
            if (string.IsNullOrWhiteSpace(txtGlicose.Text))
            {
                MessageBox.Show("Por favor, informe o valor da glicose.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGlicose.Focus();
                return false;
            }

            if (!decimal.TryParse(txtGlicose.Text, out decimal glicose) || glicose <= 0 || glicose > 1000)
            {
                MessageBox.Show("Glicose deve ser um número válido entre 1 e 1000 mg/dL.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGlicose.Focus();
                return false;
            }

            return true;
        }

        private bool ValidarCamposPeso()
        {
            if (string.IsNullOrWhiteSpace(txtPeso.Text))
            {
                MessageBox.Show("Por favor, informe o peso.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeso.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPeso.Text.Replace(",", "."), CultureInfo.InvariantCulture, out decimal peso) || peso <= 0 || peso > 500)
            {
                MessageBox.Show("Peso deve ser um número válido entre 1 e 500 kg.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeso.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAltura.Text))
            {
                MessageBox.Show("Por favor, informe a altura.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAltura.Focus();
                return false;
            }

            if (!decimal.TryParse(txtAltura.Text.Replace(",", "."), CultureInfo.InvariantCulture, out decimal altura) || altura <= 0 || altura > 300)
            {
                MessageBox.Show("Altura deve ser um número válido entre 1 e 300 cm.", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAltura.Focus();
                return false;
            }

            return true;
        }

        private void txtSistolica_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir apenas números e teclas de controle
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDiastolica_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir apenas números e teclas de controle
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtGlicose_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir números, vírgula, ponto e teclas de controle
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void txtPeso_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir números, vírgula, ponto e teclas de controle
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void txtAltura_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir números, vírgula, ponto e teclas de controle
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void CalcularIMC()
        {
            if (decimal.TryParse(txtPeso.Text.Replace(",", "."), CultureInfo.InvariantCulture, out decimal peso) && 
                decimal.TryParse(txtAltura.Text.Replace(",", "."), CultureInfo.InvariantCulture, out decimal altura) &&
                peso > 0 && altura > 0)
            {
                var alturaMetros = altura / 100;
                var imc = peso / (alturaMetros * alturaMetros);
                
                string categoria = imc switch
                {
                    < 18.5m => "Abaixo do peso",
                    < 25m => "Peso normal",
                    < 30m => "Sobrepeso",
                    < 35m => "Obesidade grau I",
                    < 40m => "Obesidade grau II",
                    _ => "Obesidade grau III"
                };

                lblResultadoIMC.Text = $"IMC: {imc:0.0} ({categoria})";
            }
            else
            {
                lblResultadoIMC.Text = "IMC: -";
            }
        }

        private void txtPeso_TextChanged(object sender, EventArgs e)
        {
            if (_tipoMedicao == TipoMedicao.Peso)
                CalcularIMC();
        }

        private void txtAltura_TextChanged(object sender, EventArgs e)
        {
            if (_tipoMedicao == TipoMedicao.Peso)
                CalcularIMC();
        }
    }
}