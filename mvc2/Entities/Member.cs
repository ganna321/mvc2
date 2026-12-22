namespace mvc2.Entities
{
    public class Member:GymUser
    {
        public string? Photo {  get; set; }
        public ICollection<MemberShips> MemberSubscription { get; set; } = default!;

    }
}
