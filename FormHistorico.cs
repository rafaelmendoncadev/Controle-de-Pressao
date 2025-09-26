using Controle_de_Pressão.Data;
using Controle_de_Pressão.Models;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Controle_de_Pressão
{
    public partial class FormHistorico : Form
    {
        private readonly MedicaoRepository _repository;

        public FormHistorico()
        {
            InitializeComponent();
            _repository = new MedicaoRepository();
            ConfigurarDataGridView();
            CarregarHistorico();
            
            // Adicionar evento de double-click para edição rápida
            dataGridViewHistorico.CellDoubleClick += DataGridViewHistorico_CellDoubleClick;
            
            // Configurar tooltips
            ConfigurarTooltips();
        }

        private void ConfigurarDataGridView()
        {
            dataGridViewHistorico.AutoGenerateColumns = false;
            dataGridViewHistorico.AllowUserToAddRows = false;
            dataGridViewHistorico.AllowUserToDeleteRows = false;
            dataGridViewHistorico.ReadOnly = true;
            dataGridViewHistorico.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewHistorico.MultiSelect = false;

            // Configurar colunas
            var colId = new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50,
                Visible = false // Oculto mas necessário para edição/exclusão
            };

            var colData = new DataGridViewTextBoxColumn
            {
                Name = "DataHora",
                HeaderText = "Data/Hora",
                DataPropertyName = "DataHora",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            };

            var colTipo = new DataGridViewTextBoxColumn
            {
                Name = "Tipo",
                HeaderText = "Tipo",
                DataPropertyName = "Tipo",
                Width = 80
            };

            var colValor = new DataGridViewTextBoxColumn
            {
                Name = "Valor",
                HeaderText = "Valor",
                DataPropertyName = "ValorFormatado",
                Width = 150
            };

            var colCategoria = new DataGridViewTextBoxColumn
            {
                Name = "Categoria",
                HeaderText = "Categoria",
                Width = 150
            };

            var colObservacoes = new DataGridViewTextBoxColumn
            {
                Name = "Observacoes",
                HeaderText = "Observações",
                DataPropertyName = "Observacoes",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };

            dataGridViewHistorico.Columns.AddRange(colId, colData, colTipo, colValor, colCategoria, colObservacoes);
        }

        private void CarregarHistorico()
        {
            try
            {
                if (!SessaoUsuario.IsLogado)
                {
                    MessageBox.Show("Usuário não está logado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                var usuarioId = SessaoUsuario.GetUsuarioId();
                var medicoes = _repository.GetByUsuario(usuarioId);
                
                dataGridViewHistorico.Rows.Clear();

                foreach (var medicao in medicoes)
                {
                    var categoria = medicao.Tipo switch
                    {
                        TipoMedicao.Pressao => medicao.CategoriaPressao,
                        TipoMedicao.Glicose => medicao.CategoriaGlicose,
                        TipoMedicao.Peso => medicao.CategoriaIMC,
                        _ => "N/A"
                    };

                    var row = new DataGridViewRow();
                    row.CreateCells(dataGridViewHistorico);
                    row.Cells[0].Value = medicao.Id; // ID (oculto)
                    row.Cells[1].Value = medicao.DataHora;
                    row.Cells[2].Value = medicao.Tipo;
                    row.Cells[3].Value = medicao.ValorFormatado;
                    row.Cells[4].Value = categoria;
                    row.Cells[5].Value = medicao.Observacoes;

                    // Colorir linhas baseado na categoria de pressão
                    if (medicao.Tipo == TipoMedicao.Pressao)
                    {
                        switch (categoria)
                        {
                            case "Normal":
                                row.DefaultCellStyle.BackColor = Color.LightGreen;
                                break;
                            case "Pré-hipertensão":
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                                break;
                            case "Hipertensão estágio 1":
                                row.DefaultCellStyle.BackColor = Color.LightPink;
                                break;
                            case "Hipertensão estágio 2":
                                row.DefaultCellStyle.BackColor = Color.LightCoral;
                                break;
                        }
                    }
                    else if (medicao.Tipo == TipoMedicao.Glicose)
                    {
                        switch (categoria)
                        {
                            case "Normal":
                                row.DefaultCellStyle.BackColor = Color.LightGreen;
                                break;
                            case "Pré-diabetes":
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                                break;
                            case "Diabetes":
                                row.DefaultCellStyle.BackColor = Color.LightPink;
                                break;
                            case "Hipoglicemia":
                                row.DefaultCellStyle.BackColor = Color.LightBlue;
                                break;
                        }
                    }

                    dataGridViewHistorico.Rows.Add(row);
                }

                lblTotalRegistros.Text = $"Total de registros: {medicoes.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar histórico: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarHistorico();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Arquivo CSV (*.csv)|*.csv",
                    DefaultExt = "csv",
                    FileName = $"historico_medicoes_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportarParaCSV(saveFileDialog.FileName);
                    MessageBox.Show("Histórico exportado com sucesso!", "Exportação", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao exportar: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportarParaCSV(string arquivo)
        {
            var usuarioId = SessaoUsuario.GetUsuarioId();
            var medicoes = _repository.GetByUsuario(usuarioId);
            
            using var writer = new StreamWriter(arquivo, false, System.Text.Encoding.UTF8);
            
            // Cabeçalho
            writer.WriteLine("Data/Hora,Tipo,Valor,Categoria,Observações");
            
            // Dados
            foreach (var medicao in medicoes)
            {
                var categoria = medicao.Tipo switch
                {
                    TipoMedicao.Pressao => medicao.CategoriaPressao,
                    TipoMedicao.Glicose => medicao.CategoriaGlicose,
                    TipoMedicao.Peso => medicao.CategoriaIMC,
                    _ => "N/A"
                };

                var observacoes = medicao.Observacoes?.Replace(",", ";") ?? "";
                writer.WriteLine($"{medicao.DataHora:dd/MM/yyyy HH:mm},{medicao.Tipo},{medicao.ValorFormatado},{categoria},\"{observacoes}\"");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewHistorico.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecione uma medição para editar.", "Aviso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dataGridViewHistorico.SelectedRows[0];
                var medicaoId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var usuarioId = SessaoUsuario.GetUsuarioId();

                // Buscar a medição completa
                var medicao = _repository.GetById(medicaoId, usuarioId);
                if (medicao == null)
                {
                    MessageBox.Show("Medição não encontrada ou você não tem permissão para editá-la.", "Erro", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Abrir formulário de edição
                var formEdicao = new FormEditarMedicao(medicao);
                if (formEdicao.ShowDialog() == DialogResult.OK)
                {
                    CarregarHistorico(); // Recarregar dados após edição
                    MessageBox.Show("Medição editada com sucesso!", "Sucesso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao editar medição: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewHistorico.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecione uma medição para excluir.", "Aviso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dataGridViewHistorico.SelectedRows[0];
                var medicaoId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var dataHora = selectedRow.Cells["DataHora"].Value.ToString();
                var tipo = selectedRow.Cells["Tipo"].Value.ToString();
                var valor = selectedRow.Cells["Valor"].Value.ToString();

                // Confirmação de exclusão
                var resultado = MessageBox.Show(
                    $"Tem certeza que deseja excluir esta medição?\n\n" +
                    $"Tipo: {tipo}\n" +
                    $"Valor: {valor}\n" +
                    $"Data/Hora: {dataHora}\n\n" +
                    "Esta ação não pode ser desfeita!",
                    "Confirmar Exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (resultado == DialogResult.Yes)
                {
                    var usuarioId = SessaoUsuario.GetUsuarioId();
                    _repository.Delete(medicaoId, usuarioId);
                    
                    CarregarHistorico(); // Recarregar dados após exclusão
                    MessageBox.Show("Medição excluída com sucesso!", "Sucesso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir medição: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewHistorico_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chamar o método de edição quando houver double-click em uma linha válida
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, EventArgs.Empty);
            }
        }

        private void ConfigurarTooltips()
        {
            var tooltip = new ToolTip();
            tooltip.SetToolTip(btnEditar, "Editar a medição selecionada (ou clique duas vezes na linha)");
            tooltip.SetToolTip(btnExcluir, "Excluir permanentemente a medição selecionada");
            tooltip.SetToolTip(btnAtualizar, "Recarregar a lista de medições");
            tooltip.SetToolTip(btnExportar, "Exportar dados para arquivo CSV");
            tooltip.SetToolTip(dataGridViewHistorico, "Clique duas vezes em uma linha para editar a medição");
        }
    }
}