using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CollegeApp
{
    /// <summary>
    /// Логика взаимодействия для GradesWindow.xaml
    /// </summary>
    public partial class GradesWindow : Window
    {
        public GradesWindow()
        {
            InitializeComponent();
            Loaded += (s, e) =>
            {
                try
                {
                    LoadFilters();
                    LoadGrades();

                    cmbGrade.ItemsSource = new byte[] { 2, 3, 4, 5 };
                    cmbGrade.SelectedItem = (byte)5;

                    cmbSemester.ItemsSource = new byte[] { 1, 2 };
                    cmbSemester.SelectedItem = (byte)1;

                    dpGradeDate.SelectedDate = DateTime.Today;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных:\n" + ex.Message,
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
        }

        private void LoadFilters()
        {
            var discQuery = App.Context.Disciplines.AsNoTracking().AsQueryable();
            var groupQuery = App.Context.Groups.AsNoTracking().AsQueryable();

            if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
            {
                int tid = Session.CurrentTeacherId.Value;

                discQuery = discQuery.Where(d => d.TeacherId == tid);

                var teacherGroupIds = App.Context.DisciplineGroups
                    .AsNoTracking()
                    .Where(dg => dg.Disciplines.TeacherId == tid)
                    .Select(dg => dg.GroupId)
                    .Distinct()
                    .ToList();

                groupQuery = groupQuery.Where(g => teacherGroupIds.Contains(g.Id));
            }

            var groups = groupQuery
                .OrderBy(g => g.Name)
                .Select(g => new { g.Id, g.Name })
                .ToList();

            cmbGroupFilter.ItemsSource = groups;
            cmbGroupFilter.DisplayMemberPath = "Name";
            cmbGroupFilter.SelectedValuePath = "Id";

            var disciplines = discQuery
                .OrderBy(d => d.Name)
                .Select(d => new { d.Id, d.Name })
                .ToList();

            cmbDiscFilter.ItemsSource = disciplines;
            cmbDiscFilter.DisplayMemberPath = "Name";
            cmbDiscFilter.SelectedValuePath = "Id";

            cmbDiscipline.ItemsSource = disciplines;
            cmbDiscipline.DisplayMemberPath = "Name";
            cmbDiscipline.SelectedValuePath = "Id";

            var studentsQuery = App.Context.Students.AsNoTracking().AsQueryable();

            if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
            {
                int tid = Session.CurrentTeacherId.Value;
                var teacherGroupIds = App.Context.DisciplineGroups
                    .AsNoTracking()
                    .Where(dg => dg.Disciplines.TeacherId == tid)
                    .Select(dg => dg.GroupId)
                    .Distinct()
                    .ToList();

                studentsQuery = studentsQuery.Where(s => teacherGroupIds.Contains(s.GroupId));
            }

            var students = studentsQuery
                .OrderBy(s => s.FullName)
                .Select(s => new
                {
                    s.Id,
                    Display = s.FullName + " (" + s.Groups.Name + ")"
                })
                .ToList();

            cmbStudent.ItemsSource = students;
            cmbStudent.DisplayMemberPath = "Display";
            cmbStudent.SelectedValuePath = "Id";
        }

        private void LoadGrades()
        {
            var query = App.Context.Grades.AsNoTracking().AsQueryable();

            if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
            {
                int tid = Session.CurrentTeacherId.Value;

                query = query.Where(g =>
                    App.Context.DisciplineGroups.Any(dg =>
                        dg.Disciplines.TeacherId == tid &&
                        dg.DisciplineId == g.DisciplineId &&
                        dg.GroupId == g.Students.GroupId));
            }

            if (cmbDiscFilter.SelectedValue is int discId)
                query = query.Where(g => g.DisciplineId == discId);

            if (cmbGroupFilter.SelectedValue is int groupId)
                query = query.Where(g => g.Students.GroupId == groupId);

            var data = query
                .OrderByDescending(g => g.Date)
                .ThenBy(g => g.Students.FullName)
                .Select(g => new GradeRow
                {
                    Id = g.Id,
                    StudentName = g.Students.FullName,
                    GroupName = g.Students.Groups.Name,
                    DisciplineName = g.Disciplines.Name,
                    GradeDate = g.Date,
                    Grade = g.Grade,
                    Semester = g.Semester
                })
                .ToList();

            dgGrades.ItemsSource = data;
        }

        private void cmbDiscFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadGrades();
        }

        private void cmbGroupFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadGrades();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            cmbDiscFilter.SelectedIndex = -1;
            cmbGroupFilter.SelectedIndex = -1;
            LoadGrades();
        }

        private void btnAddGrade_Click(object sender, RoutedEventArgs e)
        {
            if (cmbStudent.SelectedValue == null)
            {
                MessageBox.Show("Выберите студента.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbDiscipline.SelectedValue == null)
            {
                MessageBox.Show("Выберите дисциплину.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dpGradeDate.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbGrade.SelectedItem == null || cmbSemester.SelectedItem == null)
            {
                MessageBox.Show("Выберите оценку и семестр.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                App.Context.Grades.Add(new Grades
                {
                    StudentId = (int)cmbStudent.SelectedValue,
                    DisciplineId = (int)cmbDiscipline.SelectedValue,
                    Date = dpGradeDate.SelectedDate.Value,
                    Grade = (byte)cmbGrade.SelectedItem,
                    Semester = (byte)cmbSemester.SelectedItem
                });

                App.Context.SaveChanges();
                LoadGrades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления оценки:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
