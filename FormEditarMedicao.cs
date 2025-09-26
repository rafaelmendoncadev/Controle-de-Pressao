using System;
using System.Globalization;
using System.Windows.Forms;
using Controle_de_Pressão.Data;
using Controle_de_Pressão.Models;

namespace Controle_de_Pressão
{
    public partial class FormEditarMedicao : Form
    {
        private readonly MedicaoRepository _repository;
        private readonly Medicao _medicao;
        private readonly TipoMedicao _tipoMedicao;

        public FormEditarMedicao(Medicao medicao)
        {
            InitializeComponent();
            _repository = new MedicaoRepository();
            _medicao = medicao;
            _tipoMedicao = medicao.Tipo;
            
            ConfigurarFormularioPorTipo();
            PreencherDados();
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
            this.Text = "Editar Medição de Pressão";
            lblTitulo.Text = "Editar Pressão Arterial";
            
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
            this.Text = "Editar Medição de Glicose";
            lblTitulo.Text = "Editar Glicemia";
            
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
            this.Text = "Editar Medição de Peso/Altura";
            lblTitulo.Text = "Editar Peso e Altura";
            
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

        private void PreencherDados()
        {
            dateTimePickerMedicao.Value = _medicao.DataHora;
            txtObservacoes.Text = _medicao.Observacoes ?? "";

            switch (_tipoMedicao)
            {
                case TipoMedicao.Pressao:
                    if (_medicao.PressaoSistolica.HasValue)
                        txtSistolica.Text = _medicao.PressaoSistolica.Value.ToString();
                    if (_medicao.PressaoDiastolica.HasValue)
                        txtDiastolica.Text = _medicao.PressaoDiastolica.Value.ToString();
                    break;
                case TipoMedicao.Glicose:
                    if (_medicao.ValorGlicose.HasValue)
                        txtGlicose.Text = _medicao.ValorGlicose.Value.ToString(CultureInfo.InvariantCulture);
                    break;
                case TipoMedicao.Peso:
                    if (_medicao.Peso.HasValue)
                        txtPeso.Text = _medicao.Peso.Value.ToString(CultureInfo.InvariantCulture);
                    if (_medicao.Altura.HasValue)
                        txtAltura.Text = _medicao.Altura.Value.ToString(CultureInfo.InvariantCulture);
                    CalcularIMC();
                    break;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                // Atualizar os dados da medição
                _medicao.DataHora = dateTimePickerMedicao.Value;
                _medicao.Observacoes = string.IsNullOrWhiteSpace(txtObservacoes.Text) ? null : txtObservacoes.Text.Trim();

                // Configurar valores específicos por tipo
                switch (_tipoMedicao)
                {
                    case TipoMedicao.Pressao:
                        _medicao.PressaoSistolica = int.Parse(txtSistolica.Text);
                        _medicao.PressaoDiastolica = int.Parse(txtDiastolica.Text);
                        // Limpar outros campos
                        _medicao.ValorGlicose = null;
                        _medicao.Peso = null;
                        _medicao.Altura = null;
                        break;
                    case TipoMedicao.Glicose:
                        _medicao.ValorGlicose = decimal.Parse(txtGlicose.Text, CultureInfo.InvariantCulture);
                        // Limpar outros campos
                        _medicao.PressaoSistolica = null;
                        _medicao.PressaoDiastolica = null;
                        _medicao.Peso = null;
                        _medicao.Altura = null;
                        break;
                    case TipoMedicao.Peso:
                        _medicao.Peso = decimal.Parse(txtPeso.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                        _medicao.Altura = decimal.Parse(txtAltura.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                        // Limpar outros campos
                        _medicao.PressaoSistolica = null;
                        _medicao.PressaoDiastolica = null;
                        _medicao.ValorGlicose = null;
                        break;
                }

                _repository.Update(_medicao);

                MessageBox.Show("Medição atualizada com sucesso!", "Sucesso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar medição: {ex.Message}", "Erro", 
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

        private void txtSistolica_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDiastolica_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtGlicose_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void txtPeso_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void txtAltura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }
    }
}