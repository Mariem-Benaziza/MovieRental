using System.ComponentModel.DataAnnotations;

namespace MovieRental.ViewModels
{
    // TP3 : formulaire « Donner un avis »
    public class ReviewInputViewModel
    {
        [Required(ErrorMessage = "Votre nom est obligatoire.")]
        [StringLength(100)]
        [Display(Name = "Nom")]
        public string CustomerName { get; set; } = "";

        [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
        [Display(Name = "Note")]
        public int Rating { get; set; } = 5;

        [StringLength(1000)]
        [Display(Name = "Commentaire")]
        public string? Comment { get; set; }

        [Display(Name = "Étiquettes (séparées par des virgules)")]
        public string? Tags { get; set; }

        [Display(Name = "Contient un spoiler")]
        public bool Spoiler { get; set; }

        [StringLength(20)]
        [Display(Name = "Langue")]
        public string? Language { get; set; }
    }
}
