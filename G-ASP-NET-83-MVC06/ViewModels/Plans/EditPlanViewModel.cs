using System.ComponentModel.DataAnnotations;

namespace G_ASP_NET_83_MVC06.ViewModels.Plans
{
    public class EditPlanViewModel
    {
        [Display(Name ="Name")]
        public string PlanName { get; set; }


        [Required(ErrorMessage="Description is required !")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description length must between 5 and 200 !")]
        public string Description { get; set; }

        [Required(ErrorMessage ="DurationDays is required !")]
        [Range(1,365,ErrorMessage ="DurationDays must between 1 and 365 !")]
        [Display(Name ="Duration (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage ="Price is required !")]
        [Range(0.01,10000,ErrorMessage ="Price must be greater than 0.01 and less than 10000 !")]
        [Display(Name ="Price (EGP)")]
        public decimal Price { get; set; }
    }
}
