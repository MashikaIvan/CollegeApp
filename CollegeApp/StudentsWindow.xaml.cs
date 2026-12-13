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
    /// Логика взаимодействия для StudentsWindow.xaml
    /// </summary>
    public partial class StudentsWindow : Window
    {
        private int? _editingId = null;

        public StudentsWindow()
        {
            InitializeComponent();
            Loaded += (s, e) =>
            {
                try
                {
                    LoadGroups();
                    LoadStudents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных:\n" + ex.Message,
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
        }

        private void LoadGroups()
        {
            var query = App.Context.Groups.AsNoTracking().AsQueryable();

            if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
            {
                int tid = Session.CurrentTeacherId.Value;
                var teacherGroupIds = App.Context.DisciplineGroups
                    .AsNoTracking()
                    .Where(dg => dg.Disciplines.TeacherId == tid)
                    .Select(dg => dg.GroupId)
                    .Distinct()
                    .ToList();

                query = query.Where(g => teacherGroupIds.Contains(g.Id));
            }

            var groups = query
                .OrderBy(g => g.Name)
                .Select(g => new { g.Id, g.Name })
                .ToList();

            cmbGroupFilter.ItemsSource = groups;
            cmbGroupFilter.DisplayMemberPath = "Name";
            cmbGroupFilter.SelectedValuePath = "Id";

            cmbEditGroup.ItemsSource = groups;
            cmbEditGroup.DisplayMemberPath = "Name";
            cmbEditGroup.SelectedValuePath = "Id";
        }

        private void LoadStudents()
        {
            var query = App.Context.Students.AsNoTracking().AsQueryable();

            if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
            {
                int tid = Session.CurrentTeacherId.Value;
                var teacherGroupIds = App.Context.DisciplineGroups
                    .AsNoTracking()
                    .Where(dg => dg.Disciplines.TeacherId == tid)
                    .Select(dg => dg.GroupId)
                    .Distinct()
                    .ToList();

                query = query.Where(s => teacherGroupIds.Contains(s.GroupId));
            }

            var search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.FullName.Contains(search));

            if (cmbGroupFilter.SelectedValue is int groupId)
                query = query.Where(s => s.GroupId == groupId);

            var data = query
                .OrderBy(s => s.FullName)
                .Select(s => new StudentRow
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    GroupName = s.Groups.Name,
                    SpecialtyName = s.Groups.Specialties.Name,
                    BirthDate = s.BirthDate,
                    GroupId = s.GroupId
                })
                .ToList();

            dgStudents.ItemsSource = data;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) LoadStudents();
        }

        private void cmbGroupFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadStudents();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbGroupFilter.SelectedIndex = -1;
            LoadStudents();
        }

        private void dgStudents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgStudents.SelectedItem is StudentRow row)
            {
                _editingId = row.Id;
                txtEditName.Text = row.FullName;
                cmbEditGroup.SelectedValue = row.GroupId;
                dpBirthDate.SelectedDate = row.BirthDate;
            }
        }

        private void btnNew_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void ClearForm()
        {
            _editingId = null;
            txtEditName.Clear();
            cmbEditGroup.SelectedIndex = -1;
            dpBirthDate.SelectedDate = null;
            dgStudents.SelectedItem = null;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditName.Text))
            {
                MessageBox.Show("Введите ФИО студента.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbEditGroup.SelectedValue == null)
            {
                MessageBox.Show("Выберите группу.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dpBirthDate.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату рождения.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_editingId == null)
                {
                    App.Context.Students.Add(new Students
                    {
                        FullName = txtEditName.Text.Trim(),
                        GroupId = (int)cmbEditGroup.SelectedValue,
                        BirthDate = dpBirthDate.SelectedDate.Value
                    });
                }
                else
                {
                    var student = App.Context.Students.Find(_editingId.Value);
                    if (student == null)
                    {
                        MessageBox.Show("Студент не найден в базе.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    student.FullName = txtEditName.Text.Trim();
                    student.GroupId = (int)cmbEditGroup.SelectedValue;
                    student.BirthDate = dpBirthDate.SelectedDate.Value;
                }

                App.Context.SaveChanges();
                LoadStudents();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_editingId == null)
            {
                MessageBox.Show("Выберите студента для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show(
                    "Удалить выбранного студента? Все его оценки тоже будут удалены.",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question)
                != MessageBoxResult.Yes)
                return;

            try
            {
                var grades = App.Context.Grades
                    .Where(g => g.StudentId == _editingId.Value)
                    .ToList();
                App.Context.Grades.RemoveRange(grades);

                var student = App.Context.Students.Find(_editingId.Value);
                if (student != null)
                    App.Context.Students.Remove(student);

                App.Context.SaveChanges();
                LoadStudents();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
