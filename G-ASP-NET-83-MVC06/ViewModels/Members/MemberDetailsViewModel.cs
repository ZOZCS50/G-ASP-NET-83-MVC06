namespace G_ASP_NET_83_MVC06.ViewModels.Members
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }

        // Current Plan
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }


    }
}
