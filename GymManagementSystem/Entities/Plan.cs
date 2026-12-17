using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public PlanName Name { get; set; }
        [Required(ErrorMessage ="Description Is Required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description Must be between 5 and 200")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage ="DurationDays Is Required")]
        [Range(1,365,ErrorMessage = "DurationDays Must be between 1 and 365")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price Is Required")]
        [Range(0.1, 10000, ErrorMessage = "DurationDays Must be Greater than 0")]
        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        #region Relationship (With memberPlans)
        //EFCore Know "the default 1:M"
        public ICollection<MemberShip> PlanSubscritptions { get; set; } = new HashSet<MemberShip>();
       #endregion
    }
}
