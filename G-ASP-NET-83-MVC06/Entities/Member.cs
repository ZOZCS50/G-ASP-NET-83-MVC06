using G_ASP_NET_83_MVC06.Entities.Enums;

namespace G_ASP_NET_83_MVC06.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public ICollection<Membership> Plans { get; set; }
    }
}
