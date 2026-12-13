using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для StatementWindow.xaml
    /// </summary>
    public partial class StatementWindow : Window
    {
        public StatementWindow()
        {
            InitializeComponent();
            Loaded += (s, e) =>
            {
                try
                {
                    LoadFilters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки:\n" + ex.Message,
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
        }

        private void LoadFilters()
        {
            var groupQuery = App.Context.Groups.AsNoTracking().AsQueryable();
            var discQuery = App.Context.Disciplines.AsNoTracking().AsQueryable();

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

            var groups = groupQuery.OrderBy(g => g.Name)
                .Select(g => new { g.Id, g.Name }).ToList();
            cmbGroup.ItemsSource = groups;
            cmbGroup.DisplayMemberPath = "Name";
            cmbGroup.SelectedValuePath = "Id";

            var disciplines = discQuery.OrderBy(d => d.Name)
                .Select(d => new { d.Id, d.Name }).ToList();
            cmbDiscipline.ItemsSource = disciplines;
            cmbDiscipline.DisplayMemberPath = "Name";
            cmbDiscipline.SelectedValuePath = "Id";

            cmbSemester.ItemsSource = new byte[] { 1, 2 };
            cmbSemester.SelectedItem = (byte)1;

            if (groups.Count > 0) cmbGroup.SelectedIndex = 0;
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) BuildStatement();
        }

        private void btnBuild_Click(object sender, RoutedEventArgs e)
            => BuildStatement();

        private void BuildStatement()
        {
            try
            {
                if (cmbGroup.SelectedValue == null || cmbSemester.SelectedItem == null)
                {
                    dgStatement.ItemsSource = null;
                    lblHeader.Text = "Выберите группу и семестр";
                    lblSubHeader.Text = "";
                    lblTotal.Text = lblAverage.Text = lblQuality.Text = "—";
                    return;
                }

                int groupId = (int)cmbGroup.SelectedValue;
                byte semester = (byte)cmbSemester.SelectedItem;

                var query = App.Context.Grades.AsNoTracking()
                    .Where(g => g.Students.GroupId == groupId && g.Semester == semester);

                if (cmbDiscipline.SelectedValue is int discId)
                    query = query.Where(g => g.DisciplineId == discId);

                if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
                {
                    int tid = Session.CurrentTeacherId.Value;
                    query = query.Where(g => g.Disciplines.TeacherId == tid);
                }

                var raw = query
                    .OrderBy(g => g.Students.FullName)
                    .ThenBy(g => g.Disciplines.Name)
                    .ThenBy(g => g.Date)
                    .Select(g => new
                    {
                        StudentName = g.Students.FullName,
                        DisciplineName = g.Disciplines.Name,
                        GradeDate = g.Date,
                        Grade = g.Grade
                    })
                    .ToList();

                int n = 1;
                var rows = raw.Select(r => new StatementRow
                {
                    Number = n++,
                    StudentName = r.StudentName,
                    DisciplineName = r.DisciplineName,
                    GradeDate = r.GradeDate,
                    Grade = r.Grade
                }).ToList();

                dgStatement.ItemsSource = rows;

                string groupName = ((dynamic)cmbGroup.SelectedItem).Name;
                string discName = cmbDiscipline.SelectedValue != null
                    ? ((dynamic)cmbDiscipline.SelectedItem).Name
                    : "все дисциплины";
                lblHeader.Text = $"Ведомость успеваемости — группа {groupName}";
                lblSubHeader.Text = $"Семестр: {semester}   |   Дисциплина: {discName}   |   " +
                                    $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";

                if (rows.Count > 0)
                {
                    double avg = rows.Average(r => (double)r.Grade);
                    int quality = (int)Math.Round(
                        rows.Count(r => r.Grade >= 4) * 100.0 / rows.Count);

                    lblTotal.Text = rows.Count.ToString();
                    lblAverage.Text = avg.ToString("F2");
                    lblQuality.Text = quality + "%";
                }
                else
                {
                    lblTotal.Text = "0";
                    lblAverage.Text = "—";
                    lblQuality.Text = "—";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка формирования ведомости:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            var rows = dgStatement.ItemsSource as List<StatementRow>;
            if (rows == null || rows.Count == 0)
            {
                MessageBox.Show("Нечего экспортировать — сформируйте ведомость.",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                Filter = "CSV-файл (*.csv)|*.csv",
                FileName = $"Ведомость_{DateTime.Now:yyyy-MM-dd_HH-mm}.csv"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("№;ФИО студента;Дисциплина;Дата;Оценка");
                foreach (var r in rows)
                {
                    sb.AppendLine($"{r.Number};{r.StudentName};{r.DisciplineName};" +
                                  $"{r.GradeDate:dd.MM.yyyy};{r.Grade}");
                }
                sb.AppendLine();
                sb.AppendLine($"Итого оценок:;{rows.Count}");
                sb.AppendLine($"Средний балл:;{rows.Average(x => (double)x.Grade):F2}");

                File.WriteAllText(dlg.FileName, sb.ToString(),
                    new UTF8Encoding(true));  

                MessageBox.Show("Ведомость экспортирована:\n" + dlg.FileName,
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
