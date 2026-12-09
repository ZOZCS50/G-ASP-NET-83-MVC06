using G_ASP_NET_83_MVC06.Entities.Enums;

namespace G_ASP_NET_83_MVC06.Entities
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }
    }
}
