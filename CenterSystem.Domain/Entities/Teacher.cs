namespace CenterSystem.Domain.Entities
{
    public class Teacher : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int SubjectId { get; set; }
        //public string SubjectName { get; set; } = string.Empty;

        public int GroupsCount { get; set; }    

        // Relationships
        public virtual Subject? Subject { get; set; }
        public virtual  ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}
