using G_ASP_NET_83_MVC06.Entities.Enums;

namespace G_ASP_NET_83_MVC06.Entities
{
    public class Trainer : GymUser
    {
        // CreatedAt --> HireDate
        public Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }
    }
}
