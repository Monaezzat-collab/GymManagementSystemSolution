namespace GymManagementSystem.Entities
{
    public class MemberShip:BaseEntity
    {
        //Primary Key composite>>Means that member not allowed to renew subscripion >> creates it's own id as serigate key
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }



        #region Relationships
        //memberShip assigned to one plan & one member (M, reference side)
        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;
        #endregion
    }
}
