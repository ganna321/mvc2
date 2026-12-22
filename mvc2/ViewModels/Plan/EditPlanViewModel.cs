using System.ComponentModel.DataAnnotations;

namespace mvc2.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage ="Description Is Required")]
        public string Description { get; set; }
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1,365,ErrorMessage ="Duration must between 1 and 365 days")]
        [Required(ErrorMessage ="Duration is required")]
        public int DurationDate { get; set; }
    }
}
