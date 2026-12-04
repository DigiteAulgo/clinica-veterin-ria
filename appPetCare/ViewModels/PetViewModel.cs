using System.ComponentModel.DataAnnotations;

namespace appPetCare.ViewModels
{
    public class PetViewModel
    {
        [Required(ErrorMessage = "Selecione o tutor responsável pelo pet.")]
        [Display(Name = "Tutor responsável")]
        public int? TutorId { get; set; }

        [Required(ErrorMessage = "O nome do pet é obrigatório.")]
        [StringLength(60)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A espécie é obrigatória.")]
        [StringLength(30)]
        [Display(Name = "Espécie")]
        public string Especie { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Raça")]
        public string? Raca { get; set; }

        [Display(Name = "Data de nascimento")]
        public DateTime? DataNascimento { get; set; }
    }
}