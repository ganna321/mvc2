using mvc2.Entities.Enums;

namespace mvc2.Entities
{
    public class Trainer:GymUser
    {
        public Specialities Specailty {  get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
