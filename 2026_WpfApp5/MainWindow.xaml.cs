using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace _2026_WpfApp5
{
    public partial class MainWindow : Window
    {
        List<Student> students = new List<Student>();
        List<Teacher> teachers = new List<Teacher>();
        List<Course> courses = new List<Course>();
        List<Record> records = new List<Record>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // 新增學生資料
            students.Add(new Student { StudentId = "S001", StudentName = "陳小明" });
            students.Add(new Student { StudentId = "S002", StudentName = "蔣小安" });
            students.Add(new Student { StudentId = "S003", StudentName = "沈小洋" });

            StudentComboBox.ItemsSource = students;
            StudentComboBox.SelectedIndex = 0;

            // 新增教師資料
            Teacher teacher1 = new Teacher("陳定宏");

            teacher1.TeachingCourses.Add(new Course
            {
                CourseName = "視窗程式設計",
                OpeningClass = "五專三甲",
                Point = 2,
                Tutor = teacher1,
                Type = "必修"
            });

            teacher1.TeachingCourses.Add(new Course
            {
                CourseName = "資料結構",
                OpeningClass = "資工二丙",
                Point = 3,
                Tutor = teacher1,
                Type = "必修"
            });

            teacher1.TeachingCourses.Add(new Course
            {
                CourseName = "計算機程式",
                OpeningClass = "資工一丙",
                Point = 3,
                Tutor = teacher1,
                Type = "必修"
            });

            Teacher teacher2 = new Teacher("李育強");

            teacher2.TeachingCourses.Add(new Course
            {
                CourseName = "普通數學",
                OpeningClass = "教育學程",
                Point = 2,
                Tutor = teacher2,
                Type = "必修"
            });

            teacher2.TeachingCourses.Add(new Course
            {
                CourseName = "微積分",
                OpeningClass = "資工二甲",
                Point = 3,
                Tutor = teacher2,
                Type = "必修"
            });

            teacher2.TeachingCourses.Add(new Course
            {
                CourseName = "程式設計",
                OpeningClass = "資工一甲",
                Point = 3,
                Tutor = teacher2,
                Type = "必修"
            });

            Teacher teacher3 = new Teacher("林怡君");

            teacher3.TeachingCourses.Add(new Course
            {
                CourseName = "資料庫系統",
                OpeningClass = "資工三甲",
                Point = 3,
                Tutor = teacher3,
                Type = "必修"
            });

            teacher3.TeachingCourses.Add(new Course
            {
                CourseName = "作業系統",
                OpeningClass = "資工三乙",
                Point = 3,
                Tutor = teacher3,
                Type = "必修"
            });

            teacher3.TeachingCourses.Add(new Course
            {
                CourseName = "人工智慧",
                OpeningClass = "資工四甲",
                Point = 3,
                Tutor = teacher3,
                Type = "選修"
            });

            teachers.Add(teacher1);
            teachers.Add(teacher2);
            teachers.Add(teacher3);

            // 將所有課程加入 courses
            foreach (var teacher in teachers)
            {
                foreach (var course in teacher.TeachingCourses)
                {
                    courses.Add(course);
                }
            }

            CourseListBox.ItemsSource = courses;

            // 建立教師分類 TreeView
            foreach (var teacher in teachers)
            {
                TreeViewItem teacherNode = new TreeViewItem();
                teacherNode.Header = teacher.TeacherName;

                foreach (var course in teacher.TeachingCourses)
                {
                    TreeViewItem courseNode = new TreeViewItem();
                    courseNode.Header = course.CourseName;
                    courseNode.Tag = course;

                    teacherNode.Items.Add(courseNode);
                }

                TeacherTreeView.Items.Add(teacherNode);
            }

            RefreshSelectedCourses();
        }

        // 取得目前選擇的課程
        private Course GetSelectedCourse()
        {
            if (CourseListBox.SelectedItem is Course course)
            {
                return course;
            }

            if (TeacherTreeView.SelectedItem is TreeViewItem item
                && item.Tag is Course treeCourse)
            {
                return treeCourse;
            }

            return null;
        }

        // 清除 TreeView 的選擇
        private void ClearTreeSelection(ItemsControl parent)
        {
            foreach (var item in parent.Items)
            {
                if (item is TreeViewItem node)
                {
                    node.IsSelected = false;
                    ClearTreeSelection(node);
                }
            }
        }

        // 點選所有課程時清除 TreeView 選擇
        private void CourseListBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (CourseListBox.SelectedItem != null)
            {
                ClearTreeSelection(TeacherTreeView);
            }
        }

        // 點選教師分類課程時清除所有課程選擇
        private void TeacherTreeView_SelectedItemChanged(
            object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            CourseListBox.SelectedItem = null;
        }

        // 選課
        private void AddCourseButton_Click(object sender, RoutedEventArgs e)
        {
            Student student = StudentComboBox.SelectedItem as Student;
            Course course = GetSelectedCourse();

            if (student == null)
            {
                MessageBox.Show("請先選擇學生！");
                return;
            }

            if (course == null)
            {
                MessageBox.Show("請先選擇課程！");
                return;
            }

            // 檢查是否已經選過
            bool exists = records.Any(r =>
                r.SelectedStudent == student &&
                r.SelectedCourse == course);

            if (exists)
            {
                MessageBox.Show("這門課程已經選過了！");
                return;
            }

            records.Add(new Record
            {
                SelectedStudent = student,
                SelectedCourse = course
            });

            RefreshSelectedCourses();

            StatusTextBlock.Text = "選課成功！";

            MessageBox.Show("選課成功！");
        }

        // 退選
        private void DeleteCourseButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCourseListView.SelectedItem is Record record)
            {
                records.Remove(record);

                RefreshSelectedCourses();

                StatusTextBlock.Text = "退選成功！";

                MessageBox.Show("退選成功！");
            }
            else
            {
                MessageBox.Show("請先選擇要退選的課程！");
            }
        }

        // 更新右側已選課程
        private void RefreshSelectedCourses()
        {
            Student student = StudentComboBox.SelectedItem as Student;

            if (student == null)
            {
                SelectedCourseListView.ItemsSource = null;
                return;
            }

            var selectedRecords = records
                .Where(r => r.SelectedStudent == student)
                .ToList();

            SelectedCourseListView.ItemsSource = selectedRecords;
        }

        // 切換學生
        private void StudentComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            RefreshSelectedCourses();

            StatusTextBlock.Text = "已切換學生";
        }

        // 存檔
        private void SaveCourseButton_Click(object sender, RoutedEventArgs e)
        {
            Student student = StudentComboBox.SelectedItem as Student;

            if (student == null)
            {
                MessageBox.Show("請先選擇學生！");
                return;
            }

            var selectedRecords = records
                .Where(r => r.SelectedStudent == student)
                .ToList();

            if (selectedRecords.Count == 0)
            {
                MessageBox.Show("目前沒有選課資料！");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Title = "儲存選課資料";
            saveFileDialog.Filter = "文字檔案 (*.txt)|*.txt";
            saveFileDialog.FileName = student.StudentId + "_選課紀錄.txt";

            if (saveFileDialog.ShowDialog() == true)
            {
                using (StreamWriter writer =
                    new StreamWriter(saveFileDialog.FileName, false,
                    System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("學生：" + student.StudentName);
                    writer.WriteLine("學號：" + student.StudentId);
                    writer.WriteLine("--------------------------");

                    foreach (var record in selectedRecords)
                    {
                        Course course = record.SelectedCourse;

                        writer.WriteLine("課程名稱：" + course.CourseName);
                        writer.WriteLine("授課教師：" + course.Tutor.TeacherName);
                        writer.WriteLine("學分：" + course.Point);
                        writer.WriteLine("課程類別：" + course.Type);
                        writer.WriteLine("開課班級：" + course.OpeningClass);
                        writer.WriteLine("--------------------------");
                    }
                }

                StatusTextBlock.Text = "存檔成功！";

                MessageBox.Show("選課資料儲存成功！");
            }
        }
    }
}
