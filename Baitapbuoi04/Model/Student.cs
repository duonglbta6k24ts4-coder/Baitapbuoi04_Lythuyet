using System.ComponentModel.DataAnnotations;

namespace Baitapbuoi04.Model
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public double Grade { get; set; }
    }
}