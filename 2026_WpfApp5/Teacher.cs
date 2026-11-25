using System.Collections.ObjectModel;

namespace _2026_WpfApp5
{
    internal class Teacher
    {
        public string TeacherName { get; set; } = "";

        public ObservableCollection<Course> TeachingCourses { get; set; }

        public Teacher(string name)
        {
            TeacherName = name;
            TeachingCourses = new ObservableCollection<Course>();
        }
    }
}
