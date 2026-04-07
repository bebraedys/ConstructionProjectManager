using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Dialogs;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ConstructionWPF.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly ProjectService _projectService;
        private readonly MaterialService _materialService;
        private readonly ClientService? _clientService;
        private readonly ContractorService? _contractorService;
        private readonly EmployeeService? _employeeService;

        public DashboardView(
            ProjectService projectService,
            MaterialService materialService,
            ClientService? clientService = null,
            ContractorService? contractorService = null,
            EmployeeService? employeeService = null)
        {
            InitializeComponent();
            _projectService = projectService;
            _materialService = materialService;
            _clientService = clientService;
            _contractorService = contractorService;
            _employeeService = employeeService;

            // Приветствие и дата
            WelcomeText.Text = $"Добро пожаловать, {SessionManager.CurrentUser?.FullName}!";
            CurrentDateText.Text = $"Сегодня: {DateTime.Now:dd MMMM yyyy, dddd}";

            // Скрыть кнопки для роли Client
            ApplyRolePermissions();

            LoadData();
        }

        private void ApplyRolePermissions()
        {
            var role = SessionManager.CurrentUserRole;

            // Клиент не может добавлять проекты, клиентов, материалы
            if (role == UserRole.Client)
            {
                BtnAddProject.Visibility = Visibility.Collapsed;
                BtnAddClient.Visibility = Visibility.Collapsed;
                BtnAddMaterial.Visibility = Visibility.Collapsed;
            }
        }

        private async void LoadData()
        {
            try
            {
                // Загрузка статистики
                var stats = await _projectService.GetStatisticsAsync();
                TotalProjectsText.Text = stats.TotalProjects.ToString();
                ActiveProjectsText.Text = stats.ActiveProjects.ToString();
                TotalBudgetText.Text = $"{stats.TotalBudget:N0} ₽";

                // Критические остатки
                var lowStockMaterials = await _materialService.GetLowStockMaterialsAsync();
                LowStockText.Text = lowStockMaterials.Count().ToString();

                // Проекты с учётом роли (клиент видит только свои)
                var currentUser = SessionManager.CurrentUser;
                var projects = await _projectService.GetProjectsForUserAsync(currentUser?.Id, currentUser?.Role ?? UserRole.User);
                var activeProjects = projects.Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.InProgress).ToList();
                ActiveProjectsGrid.ItemsSource = activeProjects;

                // Обновить счётчик проектов
                var count = activeProjects.Count;
                var projectWord = GetProjectWord(count);
                ProjectCountText.Text = $"{count} {projectWord}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddProject_Click(object sender, RoutedEventArgs e)
        {
            if (_clientService == null || _contractorService == null || _employeeService == null)
            {
                MessageBox.Show("Сервисы не инициализированы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var dialog = new ProjectEditDialog(_projectService, _clientService, _contractorService, _employeeService);
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ClientEditDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnAddMaterial_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new MaterialEditDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private string GetProjectWord(int count)
        {
            var mod10 = count % 10;
            var mod100 = count % 100;

            if (mod100 >= 11 && mod100 <= 19) return "проектов";
            if (mod10 == 1) return "проект";
            if (mod10 >= 2 && mod10 <= 4) return "проекта";
            return "проектов";
        }
    }
}
