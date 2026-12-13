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
    /// Логика взаимодействия для GroupReportWindow.xaml
    /// </summary>
    public partial class GroupReportWindow : Window
    {
        public GroupReportWindow()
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

            if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
            {
                int tid = Session.CurrentTeacherId.Value;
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

            cmbSemester.ItemsSource = new byte[] { 1, 2 };
            cmbSemester.SelectedItem = (byte)1;

            if (groups.Count > 0) cmbGroup.SelectedIndex = 0;
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) BuildReport();
        }

        private void btnBuild_Click(object sender, RoutedEventArgs e)
            => BuildReport();

        private void BuildReport()
        {
            try
            {
                if (cmbGroup.SelectedValue == null || cmbSemester.SelectedItem == null)
                {
                    dgReport.ItemsSource = null;
                    lblHeader.Text = "Выберите группу и семестр";
                    lblSubHeader.Text = "";
                    lblStudents.Text = lblGroupAvg.Text =
                        lblGroupQuality.Text = lblGroupSuccess.Text = "—";
                    return;
                }

                int groupId = (int)cmbGroup.SelectedValue;
                byte semester = (byte)cmbSemester.SelectedItem;

                var students = App.Context.Students.AsNoTracking()
                    .Where(s => s.GroupId == groupId)
                    .OrderBy(s => s.FullName)
                    .Select(s => new { s.Id, s.FullName })
                    .ToList();

                var gradesQuery = App.Context.Grades.AsNoTracking()
                    .Where(g => g.Students.GroupId == groupId && g.Semester == semester);

                if (Session.IsTeacher && Session.CurrentTeacherId.HasValue)
                {
                    int tid = Session.CurrentTeacherId.Value;
                    gradesQuery = gradesQuery.Where(g => g.Disciplines.TeacherId == tid);
                }

                var grades = gradesQuery
                    .Select(g => new { g.StudentId, g.Grade })
                    .ToList();

                var rows = new List<GroupReportRow>();
                int n = 1;
                foreach (var st in students)
                {
                    var stGrades = grades.Where(g => g.StudentId == st.Id).ToList();
                    int cnt = stGrades.Count;

                    double avg = cnt > 0
                        ? Math.Round(stGrades.Average(g => (double)g.Grade), 2)
                        : 0;

                    int quality = cnt > 0
                        ? (int)Math.Round(stGrades.Count(g => g.Grade >= 4) * 100.0 / cnt)
                        : 0;

                    int success = cnt > 0
                        ? (int)Math.Round(stGrades.Count(g => g.Grade >= 3) * 100.0 / cnt)
                        : 0;

                    rows.Add(new GroupReportRow
                    {
                        Number = n++,
                        StudentName = st.FullName,
                        GradesCount = cnt,
                        AverageGrade = avg,
                        QualityPercent = quality,
                        SuccessPercent = success
                    });
                }

                dgReport.ItemsSource = rows;

                string groupName = ((dynamic)cmbGroup.SelectedItem).Name;
                lblHeader.Text = $"Отчёт об успеваемости — группа {groupName}";
                lblSubHeader.Text = $"Семестр: {semester}   |   " +
                                    $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";

                var withGrades = rows.Where(r => r.GradesCount > 0).ToList();
                if (withGrades.Count > 0)
                {
                    double groupAvg = withGrades.Average(r => r.AverageGrade);

                    int totalGrades = withGrades.Sum(r => r.GradesCount);
                    int qualityCount = grades.Count(g => g.Grade >= 4);
                    int successCount = grades.Count(g => g.Grade >= 3);

                    lblStudents.Text = withGrades.Count.ToString();
                    lblGroupAvg.Text = groupAvg.ToString("F2");
                    lblGroupQuality.Text = (int)Math.Round(qualityCount * 100.0 / totalGrades) + "%";
                    lblGroupSuccess.Text = (int)Math.Round(successCount * 100.0 / totalGrades) + "%";
                }
                else
                {
                    lblStudents.Text = "0";
                    lblGroupAvg.Text = lblGroupQuality.Text = lblGroupSuccess.Text = "—";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка формирования отчёта:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            var rows = dgReport.ItemsSource as List<GroupReportRow>;
            if (rows == null || rows.Count == 0)
            {
                MessageBox.Show("Нечего экспортировать — сформируйте отчёт.",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                Filter = "CSV-файл (*.csv)|*.csv",
                FileName = $"Отчёт_по_группе_{DateTime.Now:yyyy-MM-dd_HH-mm}.csv"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("№;ФИО студента;Кол-во оценок;Средний балл;" +
                              "Качество знаний %;Успеваемость %");
                foreach (var r in rows)
                {
                    sb.AppendLine($"{r.Number};{r.StudentName};{r.GradesCount};" +
                                  $"{r.AverageGrade:F2};{r.QualityPercent};{r.SuccessPercent}");
                }
                sb.AppendLine();
                sb.AppendLine($"Студентов в отчёте:;{lblStudents.Text}");
                sb.AppendLine($"Средний балл по группе:;{lblGroupAvg.Text}");
                sb.AppendLine($"Качество знаний:;{lblGroupQuality.Text}");
                sb.AppendLine($"Успеваемость:;{lblGroupSuccess.Text}");

                File.WriteAllText(dlg.FileName, sb.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show("Отчёт экспортирован:\n" + dlg.FileName,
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
