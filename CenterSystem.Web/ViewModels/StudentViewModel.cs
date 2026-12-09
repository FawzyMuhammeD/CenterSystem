namespace CenterSystem.Web.ViewModels
{
    public class StudentViewModel
    {
       // public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string ParentPhone { get; set; }  = string.Empty;
        public string Grade { get; set; } = string.Empty;
    }
}
