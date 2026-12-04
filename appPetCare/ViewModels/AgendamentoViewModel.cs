using System.ComponentModel.DataAnnotations;

namespace appPetCare.ViewModels
{
    public class AgendamentoViewModel
    {
        [Required(ErrorMessage = "Selecione o pet.")]
        [Display(Name = "Pet")]
        public int? PetId { get; set; }

        [Required(ErrorMessage = "Informe a data e a hora.")]
        [Display(Name = "Data e hora")]
        public DateTime? DataHora { get; set; }

        [Required(ErrorMessage = "Informe o serviço.")]
        [StringLength(100)]
        [Display(Name = "Serviço")]
        public string Servico { get; set; } = string.Empty;
    }

    public class EditarDataViewModel
    {
        public int Codigo { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataAtual { get; set; }

        [Required(ErrorMessage = "Informe a nova data.")]
        [Display(Name = "Nova data")]
        public DateTime? NovaData { get; set; }
    }
    public class AgendamentoListaItem
    {
        public int Codigo { get; set; }
        public DateTime DataHora { get; set; }
        public string Servico { get; set; } = string.Empty;
        public string StatusServico { get; set; } = string.Empty;

        public string PetNome { get; set; } = string.Empty;
        public string PetEspecie { get; set; } = string.Empty;
        public string? PetRaca { get; set; }
        public DateOnly? PetDataNascimento { get; set; }

        public string TutorNome { get; set; } = string.Empty;
        public string TutorCpfMascarado { get; set; } = string.Empty;
        public string TutorTelefone { get; set; } = string.Empty;
        public string? TutorEmail { get; set; }
        public string? TutorEndereco { get; set; }
    }
}