using System;

namespace Controle_de_Pressão.Models
{
    public enum TipoMedicao
    {
        Pressao,
        Glicose,
        Peso
    }

    public class Medicao
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public TipoMedicao Tipo { get; set; }
        
        // Para pressão arterial
        public int? PressaoSistolica { get; set; }
        public int? PressaoDiastolica { get; set; }
        
        // Para glicose
        public decimal? ValorGlicose { get; set; }
        
        // Para peso e altura
        public decimal? Peso { get; set; }
        public decimal? Altura { get; set; }
        
        public DateTime DataHora { get; set; }
        public string? Observacoes { get; set; }
        
        // Propriedades calculadas
        public decimal? IMC
        {
            get
            {
                if (Peso.HasValue && Altura.HasValue && Altura.Value > 0)
                {
                    var alturaMetros = Altura.Value / 100; // Converter cm para metros
                    return Math.Round(Peso.Value / (alturaMetros * alturaMetros), 2);
                }
                return null;
            }
        }
        
        public string CategoriaPressao
        {
            get
            {
                if (Tipo != TipoMedicao.Pressao || !PressaoSistolica.HasValue || !PressaoDiastolica.HasValue)
                    return "N/A";
                    
                if (PressaoSistolica < 120 && PressaoDiastolica < 80)
                    return "Normal";
                else if ((PressaoSistolica >= 120 && PressaoSistolica <= 139) || 
                         (PressaoDiastolica >= 80 && PressaoDiastolica <= 89))
                    return "Pré-hipertensão";
                else if ((PressaoSistolica >= 140 && PressaoSistolica <= 159) || 
                         (PressaoDiastolica >= 90 && PressaoDiastolica <= 99))
                    return "Hipertensão estágio 1";
                else if (PressaoSistolica >= 160 || PressaoDiastolica >= 100)
                    return "Hipertensão estágio 2";
                else
                    return "Indefinido";
            }
        }
        
        public string CategoriaIMC
        {
            get
            {
                if (!IMC.HasValue) return "N/A";
                
                var imc = IMC.Value;
                if (imc < 18.5m) return "Abaixo do peso";
                else if (imc < 25m) return "Peso normal";
                else if (imc < 30m) return "Sobrepeso";
                else if (imc < 35m) return "Obesidade grau I";
                else if (imc < 40m) return "Obesidade grau II";
                else return "Obesidade grau III";
            }
        }
        
        public string CategoriaGlicose
        {
            get
            {
                if (Tipo != TipoMedicao.Glicose || !ValorGlicose.HasValue)
                    return "N/A";
                    
                var glicose = ValorGlicose.Value;
                if (glicose < 70) return "Hipoglicemia";
                else if (glicose <= 99) return "Normal";
                else if (glicose <= 125) return "Pré-diabetes";
                else return "Diabetes";
            }
        }
        
        public string PressaoFormatada => 
            (PressaoSistolica.HasValue && PressaoDiastolica.HasValue) 
                ? $"{PressaoSistolica}/{PressaoDiastolica}" 
                : "N/A";
                
        public string ValorFormatado
        {
            get
            {
                return Tipo switch
                {
                    TipoMedicao.Pressao => PressaoFormatada,
                    TipoMedicao.Glicose => ValorGlicose?.ToString("0") + " mg/dL" ?? "N/A",
                    TipoMedicao.Peso => $"Peso: {Peso:0.0}kg | Altura: {Altura:0.0}cm | IMC: {IMC:0.0}" ?? "N/A",
                    _ => "N/A"
                };
            }
        }
    }
}