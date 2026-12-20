
using System.Collections.Generic;

namespace Baitapbuoi04.Model
{
    public class Class
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        // Navigation Property: 1 lớp có nhiều sinh viên
        public List<Student> Students { get; set; }
            = new List<Student>();
    }
}
