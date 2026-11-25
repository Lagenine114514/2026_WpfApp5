namespace _2026_WpfApp5
{
    internal class Course
    {
        public string CourseName { get; set; } = "";
        public string Type { get; set; } = "";
        public int Point { get; set; }
        public string OpeningClass { get; set; } = "";
        public Teacher Tutor { get; set; } = null!;

        public override string ToString()
        {
            return CourseName;
        }
    }
}
