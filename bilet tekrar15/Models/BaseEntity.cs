namespace bilet_tekrar15.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; } 
        public bool IsDeleted { get; set; } 

    }
}
