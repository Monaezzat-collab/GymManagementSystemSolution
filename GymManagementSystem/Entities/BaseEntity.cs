namespace GymManagementSystem.Entities
{
    //abstract : EFCore not allowed to create an object from 
    public abstract class BaseEntity
    {
        //Audit column (id,createdAt,updatedAt) Not an actual Table
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
