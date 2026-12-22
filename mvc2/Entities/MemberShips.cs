using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2.Entities
{
    public class MemberShips:BaseEntity
    {
        public int MemberId { get; set; }
        public  Member Member { get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcomming"
            : EndDate > DateTime.Now ? "IsActive"
            : "Expired";

    }
}
