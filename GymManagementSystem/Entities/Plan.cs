using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public PlanName Name { get; set; }
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        #region Relationship (With memberPlans)
        //EFCore Know "the default 1:M"
        public ICollection<MemberShip> PlanSubscritptions { get; set; } = new HashSet<MemberShip>();
       #endregion
    }
}
