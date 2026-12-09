using System.ComponentModel.DataAnnotations;

namespace G_ASP_NET_83_MVC06.ViewModel.Membership
{
    public class CreateMembershipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please Select Plan")]
        [Display( Name = "Plan")]
        public int PlanId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please Select Plan")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
