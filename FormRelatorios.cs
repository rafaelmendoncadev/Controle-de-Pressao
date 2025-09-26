using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controle_de_Pressão.Data;
using Controle_de_Pressão.Models;
using ClosedXML.Excel;
using iText.Kernel.Pdf;
using iText.Kernel.Colors;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace Controle_de_Pressão
{
    public partial class FormRelatorios : Form
    {
        private readonly MedicaoRepository _medicaoRepository;
        private readonly UsuarioRepository _usuarioRepository;
        private List<Medicao> _medicoesFiltradas;

        public FormRelatorios()
        {
            InitializeComponent();
            _medicaoRepository = new MedicaoRepository();
            _usuarioRepository = new UsuarioRepository();
            _medicoesFiltradas = new List<Medicao>();
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            InicializarFiltros();
            CarregarDados();
        }

        private void InicializarFiltros()
        {
            // Configurar combo de tipos de medição
            cmbTipoMedicao.Items.Add("Todos");
            cmbTipoMedicao.Items.Add("Pressão");
            cmbTipoMedicao.Items.Add("Glicose");
            cmbTipoMedicao.Items.Add("Peso");
            cmbTipoMedicao.SelectedIndex = 0;

            // Configurar datas
            dtpDataInicio.Value = DateTime.Today.AddMonths(-1);
            dtpDataFim.Value = DateTime.Today;
        }

        private void CarregarDados()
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
                var medicoes = _medicaoRepository.GetByUsuario(usuarioId);

                // Aplicar filtros
                _medicoesFiltradas = AplicarFiltros(medicoes);

                // Configurar DataGridView
                ConfigurarDataGridView();

                // Preencher dados
                PreencherDataGridView();

                // Atualizar estatísticas
                AtualizarEstatisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Medicao> AplicarFiltros(List<Medicao> medicoes)
        {
            var filtradas = medicoes.AsEnumerable();

            // Filtrar por tipo
            if (cmbTipoMedicao.SelectedIndex > 0)
            {
                var tipoSelecionado = (TipoMedicao)(cmbTipoMedicao.SelectedIndex - 1);
                filtradas = filtradas.Where(m => m.Tipo == tipoSelecionado);
            }

            // Filtrar por data
            filtradas = filtradas.Where(m => m.DataHora.Date >= dtpDataInicio.Value.Date &&
                                           m.DataHora.Date <= dtpDataFim.Value.Date);

            return filtradas.OrderByDescending(m => m.DataHora).ToList();
        }

        private void ConfigurarDataGridView()
        {
            dgvMedicoes.Columns.Clear();
            dgvMedicoes.AutoGenerateColumns = false;

            dgvMedicoes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 60,
                Visible = false
            });

            dgvMedicoes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tipo",
                DataPropertyName = "Tipo",
                HeaderText = "Tipo",
                Width = 80
            });

            dgvMedicoes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ValorFormatado",
                DataPropertyName = "ValorFormatado",
                HeaderText = "Valor",
                Width = 200
            });

            dgvMedicoes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DataHora",
                DataPropertyName = "DataHora",
                HeaderText = "Data/Hora",
                Width = 130,
                DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
            });

            dgvMedicoes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Categoria",
                HeaderText = "Categoria",
                Width = 150
            });

            dgvMedicoes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Observacoes",
                DataPropertyName = "Observacoes",
                HeaderText = "Observações",
                Width = 250
            });

            dgvMedicoes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void PreencherDataGridView()
        {
            dgvMedicoes.DataSource = null;
            dgvMedicoes.Rows.Clear();

            foreach (var medicao in _medicoesFiltradas)
            {
                var categoria = medicao.Tipo switch
                {
                    TipoMedicao.Pressao => medicao.CategoriaPressao,
                    TipoMedicao.Glicose => medicao.CategoriaGlicose,
                    TipoMedicao.Peso => medicao.CategoriaIMC,
                    _ => "N/A"
                };

                dgvMedicoes.Rows.Add(medicao.Id, medicao.Tipo, medicao.ValorFormatado,
                    medicao.DataHora, categoria, medicao.Observacoes);
            }
        }

        private void AtualizarEstatisticas()
        {
            lblTotalRegistros.Text = $"Total de registros: {_medicoesFiltradas.Count}";

            var pressoes = _medicoesFiltradas.Where(m => m.Tipo == TipoMedicao.Pressao).ToList();
            var glicoses = _medicoesFiltradas.Where(m => m.Tipo == TipoMedicao.Glicose).ToList();
            var pesos = _medicoesFiltradas.Where(m => m.Tipo == TipoMedicao.Peso).ToList();

            lblEstatisticas.Text = $"Pressões: {pressoes.Count} | Glicoses: {glicoses.Count} | Pesos: {pesos.Count}";

            // Médias
            if (pressoes.Any())
            {
                var mediaSistolica = pressoes.Where(p => p.PressaoSistolica.HasValue)
                    .Average(p => p.PressaoSistolica.Value);
                var mediaDiastolica = pressoes.Where(p => p.PressaoDiastolica.HasValue)
                    .Average(p => p.PressaoDiastolica.Value);
                lblMediaPressao.Text = $"Pressão média: {mediaSistolica:0}/{mediaDiastolica:0}";
            }
            else
            {
                lblMediaPressao.Text = "Pressão média: N/A";
            }

            if (glicoses.Any())
            {
                var mediaGlicose = glicoses.Where(g => g.ValorGlicose.HasValue)
                    .Average(g => g.ValorGlicose.Value);
                lblMediaGlicose.Text = $"Glicose média: {mediaGlicose:0} mg/dL";
            }
            else
            {
                lblMediaGlicose.Text = "Glicose média: N/A";
            }

            if (pesos.Any())
            {
                var mediaPeso = pesos.Where(p => p.Peso.HasValue).Average(p => p.Peso.Value);
                var mediaIMC = pesos.Where(p => p.IMC.HasValue).Average(p => p.IMC.Value);
                lblMediaPeso.Text = $"Peso médio: {mediaPeso:0.0}kg | IMC médio: {mediaIMC:0.0}";
            }
            else
            {
                lblMediaPeso.Text = "Peso médio: N/A";
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using var saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Arquivos Excel (*.xlsx)|*.xlsx";
                saveDialog.Title = "Salvar relatório em Excel";
                saveDialog.FileName = $"Relatorio_Medicoes_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportarParaExcel(saveDialog.FileName);
                    MessageBox.Show("Relatório exportado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao exportar para Excel: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (_medicoesFiltradas == null || !_medicoesFiltradas.Any())
                {
                    MessageBox.Show("Não há dados para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Arquivos PDF (*.pdf)|*.pdf|Arquivos de Texto (*.txt)|*.txt";
                saveDialog.Title = "Salvar relatório";
                saveDialog.FileName = $"Relatorio_Medicoes_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    if (Path.GetExtension(saveDialog.FileName).ToLower() == ".pdf")
                    {
                        ExportarParaPDF(saveDialog.FileName);
                        MessageBox.Show("Relatório PDF exportado com sucesso!", "Sucesso",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        ExportarParaTXT(saveDialog.FileName);
                        MessageBox.Show("Relatório TXT exportado com sucesso!", "Sucesso",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                // Se falhar com PDF, oferecer alternativa TXT
                var result = MessageBox.Show($"Erro ao exportar PDF: {ex.Message}\n\nDeseja exportar como arquivo de texto (.txt) em vez disso?", 
                    "Erro na Exportação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using var saveDialog = new SaveFileDialog();
                        saveDialog.Filter = "Arquivos de Texto (*.txt)|*.txt";
                        saveDialog.Title = "Salvar relatório como texto";
                        saveDialog.FileName = $"Relatorio_Medicoes_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";

                        if (saveDialog.ShowDialog() == DialogResult.OK)
                        {
                            ExportarParaTXT(saveDialog.FileName);
                            MessageBox.Show("Relatório exportado como arquivo de texto com sucesso!", "Sucesso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception txtEx)
                    {
                        MessageBox.Show($"Erro ao exportar arquivo de texto: {txtEx.Message}", "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExportarParaExcel(string caminho)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Medições");

            // Cabeçalhos
            worksheet.Cell(1, 1).Value = "Tipo";
            worksheet.Cell(1, 2).Value = "Valor";
            worksheet.Cell(1, 3).Value = "Data/Hora";
            worksheet.Cell(1, 4).Value = "Categoria";
            worksheet.Cell(1, 5).Value = "Observações";

            // Formatação do cabeçalho
            var headerRange = worksheet.Range(1, 1, 1, 5);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

            // Dados
            for (int i = 0; i < _medicoesFiltradas.Count; i++)
            {
                var medicao = _medicoesFiltradas[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = medicao.Tipo.ToString();
                worksheet.Cell(row, 2).Value = medicao.ValorFormatado;
                worksheet.Cell(row, 3).Value = medicao.DataHora.ToString("dd/MM/yyyy HH:mm");
                worksheet.Cell(row, 4).Value = medicao.Tipo switch
                {
                    TipoMedicao.Pressao => medicao.CategoriaPressao,
                    TipoMedicao.Glicose => medicao.CategoriaGlicose,
                    TipoMedicao.Peso => medicao.CategoriaIMC,
                    _ => "N/A"
                };
                worksheet.Cell(row, 5).Value = medicao.Observacoes ?? "";
            }

            // Ajustar largura das colunas
            worksheet.ColumnsUsed().AdjustToContents();

            // Adicionar estatísticas
            var lastRow = _medicoesFiltradas.Count + 3;
            worksheet.Cell(lastRow, 1).Value = "Estatísticas:";
            worksheet.Cell(lastRow, 1).Style.Font.Bold = true;

            worksheet.Cell(lastRow + 1, 1).Value = lblTotalRegistros.Text;
            worksheet.Cell(lastRow + 2, 1).Value = lblEstatisticas.Text;
            worksheet.Cell(lastRow + 3, 1).Value = lblMediaPressao.Text;
            worksheet.Cell(lastRow + 4, 1).Value = lblMediaGlicose.Text;
            worksheet.Cell(lastRow + 5, 1).Value = lblMediaPeso.Text;

            workbook.SaveAs(caminho);
        }

        private void ExportarParaPDF(string caminho)
        {
            PdfWriter writer = null;
            PdfDocument pdf = null;
            Document document = null;
            
            try
            {
                // Verificar se o diretório existe
                var directory = Path.GetDirectoryName(caminho);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Criar PDF com configurações básicas
                writer = new PdfWriter(caminho);
                pdf = new PdfDocument(writer);
                document = new Document(pdf);

                // Título
                document.Add(new Paragraph("RELATORIO DE MEDICOES DE SAUDE")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(16));

                document.Add(new Paragraph("\n"));

                // Informações básicas
                document.Add(new Paragraph($"Usuario: {SessaoUsuario.GetNomeUsuario()}"));
                document.Add(new Paragraph($"Periodo: {dtpDataInicio.Value:dd/MM/yyyy} a {dtpDataFim.Value:dd/MM/yyyy}"));
                document.Add(new Paragraph($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}"));

                document.Add(new Paragraph("\n"));

                // Estatísticas
                document.Add(new Paragraph("ESTATISTICAS:"));
                document.Add(new Paragraph(lblTotalRegistros.Text ?? ""));
                document.Add(new Paragraph(lblEstatisticas.Text ?? ""));
                document.Add(new Paragraph(lblMediaPressao.Text ?? ""));
                document.Add(new Paragraph(lblMediaGlicose.Text ?? ""));
                document.Add(new Paragraph(lblMediaPeso.Text ?? ""));

                document.Add(new Paragraph("\n"));

                // Tabela simples
                if (_medicoesFiltradas != null && _medicoesFiltradas.Any())
                {
                    document.Add(new Paragraph("MEDICOES:"));
                    
                    // Criar tabela com 4 colunas
                    Table table = new Table(4);
                    table.UseAllAvailableWidth();

                    // Cabeçalhos
                    table.AddHeaderCell("Tipo");
                    table.AddHeaderCell("Valor");
                    table.AddHeaderCell("Data/Hora");
                    table.AddHeaderCell("Categoria");

                    // Dados limitados a 25 registros
                    var registros = _medicoesFiltradas.Take(25);
                    
                    foreach (var medicao in registros)
                    {
                        var categoria = medicao.Tipo switch
                        {
                            TipoMedicao.Pressao => medicao.CategoriaPressao ?? "N/A",
                            TipoMedicao.Glicose => medicao.CategoriaGlicose ?? "N/A",
                            TipoMedicao.Peso => medicao.CategoriaIMC ?? "N/A",
                            _ => "N/A"
                        };

                        table.AddCell(medicao.Tipo.ToString());
                        table.AddCell(medicao.ValorFormatado ?? "N/A");
                        table.AddCell(medicao.DataHora.ToString("dd/MM/yyyy HH:mm"));
                        table.AddCell(categoria);
                    }

                    document.Add(table);

                    if (_medicoesFiltradas.Count > 25)
                    {
                        document.Add(new Paragraph($"\nNota: Exibindo apenas os primeiros 25 registros de {_medicoesFiltradas.Count} total."));
                    }
                }
                else
                {
                    document.Add(new Paragraph("Nenhuma medicao encontrada."));
                }
            }
            finally
            {
                // Sempre fechar recursos
                document?.Close();
                pdf?.Close();
                writer?.Close();
            }
        }

        private void ExportarParaTXT(string caminho)
        {
            using var writer = new StreamWriter(caminho, false, System.Text.Encoding.UTF8);
            
            writer.WriteLine("RELATÓRIO DE MEDIÇÕES DE SAÚDE");
            writer.WriteLine("=====================================");
            writer.WriteLine();
            writer.WriteLine($"Usuário: {SessaoUsuario.GetNomeUsuario()}");
            writer.WriteLine($"Período: {dtpDataInicio.Value:dd/MM/yyyy} a {dtpDataFim.Value:dd/MM/yyyy}");
            writer.WriteLine($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}");
            writer.WriteLine();
            
            writer.WriteLine("ESTATÍSTICAS:");
            writer.WriteLine("=============");
            writer.WriteLine(lblTotalRegistros.Text);
            writer.WriteLine(lblEstatisticas.Text);
            writer.WriteLine(lblMediaPressao.Text);
            writer.WriteLine(lblMediaGlicose.Text);
            writer.WriteLine(lblMediaPeso.Text);
            writer.WriteLine();
            
            if (_medicoesFiltradas != null && _medicoesFiltradas.Any())
            {
                writer.WriteLine("MEDIÇÕES:");
                writer.WriteLine("=========");
                writer.WriteLine("Tipo           | Valor                    | Data/Hora          | Categoria");
                writer.WriteLine("---------------|--------------------------|--------------------|-----------------");
                
                foreach (var medicao in _medicoesFiltradas)
                {
                    var categoria = medicao.Tipo switch
                    {
                        TipoMedicao.Pressao => medicao.CategoriaPressao ?? "N/A",
                        TipoMedicao.Glicose => medicao.CategoriaGlicose ?? "N/A",
                        TipoMedicao.Peso => medicao.CategoriaIMC ?? "N/A",
                        _ => "N/A"
                    };

                    writer.WriteLine($"{medicao.Tipo.ToString().PadRight(15)}| " +
                                   $"{(medicao.ValorFormatado ?? "N/A").PadRight(25)}| " +
                                   $"{medicao.DataHora.ToString("dd/MM/yyyy HH:mm").PadRight(19)}| " +
                                   $"{categoria}");

                    if (!string.IsNullOrEmpty(medicao.Observacoes))
                    {
                        writer.WriteLine($"               Observações: {medicao.Observacoes}");
                    }
                    writer.WriteLine();
                }
            }
            else
            {
                writer.WriteLine("Nenhuma medição encontrada para o período selecionado.");
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}