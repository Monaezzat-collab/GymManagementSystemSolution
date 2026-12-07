namespace GymManagementSystem.Entities
{
    public class Member:GymUser
    {
        public string? Photo { get; set; } = default!;


        #region Relationship (With memberPlans)
        //EFCore Know "the default 1:M"
        public ICollection<MemberShip> MemberSubscritptions { get; set; } = new HashSet<MemberShip>();
        #endregion
    }
}
