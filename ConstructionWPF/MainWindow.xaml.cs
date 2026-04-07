using ConstructionLib.Models;
using ConstructionLib.Services;
using ConstructionWPF.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ConstructionWPF
{
    public partial class MainWindow : Window
    {
        private readonly ProjectService _projectService;
        private readonly ClientService? _clientService;
        private readonly ContractorService? _contractorService;
        private readonly EmployeeService? _employeeService;
        private readonly MaterialService _materialService;
        private readonly UserService _userService;

        private TextBlock? PageTitle;
        private ContentControl? MainContentControl;

        public MainWindow(
            ProjectService projectService,
            ClientService? clientService = null,
            ContractorService? contractorService = null,
            EmployeeService? employeeService = null,
            MaterialService? materialService = null,
            UserService? userService = null)
        {
            InitializeComponent();
            _projectService = projectService;
            _clientService = clientService;
            _contractorService = contractorService;
            _employeeService = employeeService;
            _materialService = materialService ?? throw new ArgumentNullException(nameof(materialService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));

            LoginUsernameTextBox.Focus();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var username = LoginUsernameTextBox.Text.Trim();
            var password = LoginPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowLoginError("Введите имя пользователя");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowLoginError("Введите пароль");
                return;
            }

            BtnLogin.IsEnabled = false;
            BtnLogin.Content = "⏳ Проверка...";
            HideLoginError();

            try
            {
                var user = await _userService.AuthenticateAsync(username, password);

                if (user != null)
                {
                    SessionManager.Login(user);
                    ShowMainContent();
                }
                else
                {
                    ShowLoginError("❌ Неверный логин или пароль\n\nПопробуйте:\n• Логин: admin\n• Пароль: admin123");
                }
            }
            catch (Exception ex)
            {
                ShowLoginError($"Ошибка: {ex.Message}");
            }
            finally
            {
                BtnLogin.IsEnabled = true;
                BtnLogin.Content = "Войти";
            }
        }

        private void LoginPasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnLogin_Click(this, new RoutedEventArgs());
            }
        }

        private void ShowLoginError(string message)
        {
            LoginErrorText.Text = message;
            LoginErrorText.Visibility = Visibility.Visible;
        }

        private void HideLoginError()
        {
            LoginErrorText.Text = "";
            LoginErrorText.Visibility = Visibility.Collapsed;
        }

        private void ShowMainContent()
        {
            LoginScreen.Visibility = Visibility.Collapsed;

            var mainGrid = new Grid();
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Sidebar
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Content
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header

            var header = CreateHeader();
            Grid.SetColumnSpan(header, 2);
            Grid.SetRow(header, 0);
            mainGrid.Children.Add(header);

            var sidebar = CreateSidebar();
            Grid.SetColumn(sidebar, 0);
            Grid.SetRow(sidebar, 1);
            mainGrid.Children.Add(sidebar);

            var contentArea = new ContentControl { Margin = new Thickness(25) };
            Grid.SetColumn(contentArea, 1);
            Grid.SetRow(contentArea, 1);

            var contentGrid = new Grid();
            contentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            contentGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            PageTitle = new TextBlock
            {
                Text = "Панель управления",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 15),
                Foreground = new SolidColorBrush(Color.FromRgb(50, 50, 70))
            };
            Grid.SetRow(PageTitle, 0);
            contentGrid.Children.Add(PageTitle);

            MainContentControl = new ContentControl { Margin = new Thickness(0, 10, 0, 0) };
            Grid.SetRow(MainContentControl, 1);
            contentGrid.Children.Add(MainContentControl);

            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(255, 255, 255)),
                CornerRadius = new CornerRadius(12),
                BorderBrush = new SolidColorBrush(Color.FromRgb(224, 224, 224)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(20),
                Child = contentGrid
            };
            contentArea.Content = border;
            mainGrid.Children.Add(contentArea);

            Content = mainGrid;
            LoadDashboard();
        }

        private Border CreateSidebar()
        {
            var border = new Border
            {
                Width = 220,
                Background = new SolidColorBrush(Color.FromRgb(245, 247, 250)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(220, 225, 230)),
                BorderThickness = new Thickness(0, 1, 1, 0)
            };

            var panel = new StackPanel { Margin = new Thickness(0, 15, 0, 15) };
            var role = SessionManager.CurrentUserRole;

            // Кнопки навигации слева
            AddSidebarButton(panel, "📊 Панель управления", BtnDashboard_Click, role);
            AddSidebarButton(panel, "📋 Проекты", BtnProjects_Click, role);
            AddSidebarButton(panel, "👥 Клиенты", BtnClients_Click, role);
            AddSidebarButton(panel, "🏢 Подрядчики", BtnContractors_Click, role);
            AddSidebarButton(panel, "👷 Сотрудники", BtnEmployees_Click, role);
            AddSidebarButton(panel, "📦 Материалы", BtnMaterials_Click, role);
            AddSidebarButton(panel, "📊 Диаграмма Ганта", BtnGantt_Click, role);
            AddSidebarButton(panel, "🔗 Зависимости", BtnDependencies_Click, role);
            AddSidebarButton(panel, "📄 КС-2/КС-3", BtnKS2_Click, role);
            AddSidebarButton(panel, "🚚 Движение мат.", BtnMaterialMovements_Click, role);
            AddSidebarButton(panel, "📈 Аналитика", BtnAnalytics_Click, role);
            AddSidebarButton(panel, "📉 Статистика", BtnStatistics_Click, role);

            border.Child = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            return border;
        }

        private void AddSidebarButton(StackPanel panel, string text, RoutedEventHandler clickHandler, UserRole? role)
        {
            // Клиент видит только Проекты
            if (role == UserRole.Client && text != "📋 Проекты") return;
            if (role == UserRole.User && text != "📋 Проекты") return;

            // Бухгалтер: Проекты, КС-2, Аналитика
            if (role == UserRole.Accountant &&
                text != "📋 Проекты" && text != "📄 КС-2/КС-3" && text != "📈 Аналитика" && text != "📊 Панель управления") return;

            // Прораб: Проекты, Материалы, Гант
            if (role == UserRole.Foreman &&
                text != "📋 Проекты" && text != "📦 Материалы" && text != "📊 Диаграмма Ганта" && text != "📊 Панель управления") return;

            var btn = new Button
            {
                Content = text,
                Background = Brushes.Transparent,
                Foreground = new SolidColorBrush(Color.FromRgb(60, 60, 80)),
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 10, 15, 10),
                Margin = new Thickness(0, 0, 0, 2),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Cursor = Cursors.Hand,
                FontSize = 13,
                FontWeight = FontWeights.Normal
            };
            btn.Click += clickHandler;
            btn.MouseEnter += (s, e) => btn.Background = new SolidColorBrush(Color.FromRgb(230, 235, 245));
            btn.MouseLeave += (s, e) => btn.Background = Brushes.Transparent;
            panel.Children.Add(btn);
        }

        private Border CreateHeader()
        {
            var border = new Border { Height = 55 };
            border.Background = new LinearGradientBrush(Color.FromRgb(102, 126, 234), Color.FromRgb(118, 75, 162), new Point(0, 0), new Point(1, 0));

            var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(20, 0, 20, 0), VerticalAlignment = VerticalAlignment.Center };

            var logoBorder = new Border
            {
                Width = 32, Height = 32, CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            logoBorder.Child = new TextBlock { Text = "🏗️", FontSize = 18, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            panel.Children.Add(logoBorder);

            panel.Children.Add(new TextBlock
            {
                Text = "Construction Manager",
                FontSize = 16, FontWeight = FontWeights.Bold,
                Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center
            });

            var userPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(20, 0, 0, 0) };

            userPanel.Children.Add(new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10, 5, 10, 5),
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Children = {
                        new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), Background = Brushes.White, Margin = new Thickness(0, 0, 8, 0), Child = new TextBlock { Text = "👤", FontSize = 14, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } },
                        new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = {
                            new TextBlock { Text = SessionManager.CurrentUser?.FullName ?? "Пользователь", Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeights.SemiBold },
                            new TextBlock { Text = GetRoleName(SessionManager.CurrentUser?.Role), Foreground = Brushes.LightGray, FontSize = 10 }
                        }}
                    }
                }
            });

            var logoutBtn = new Button
            {
                Content = "🚪 Выйти",
                Background = new SolidColorBrush(Color.FromArgb(80, 220, 53, 69)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(1, 1, 1, 1),
                BorderBrush = Brushes.White,
                Cursor = Cursors.Hand,
                Padding = new Thickness(10, 5, 10, 5),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            logoutBtn.Click += BtnLogout_Click;
            userPanel.Children.Add(logoutBtn);

            panel.Children.Add(userPanel);
            border.Child = panel;
            return border;
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Панель управления";
            if (MainContentControl != null)
                LoadDashboard();
        }

        private string GetRoleName(ConstructionLib.Models.UserRole? role)
        {
            return role switch
            {
                ConstructionLib.Models.UserRole.Admin => "Администратор",
                ConstructionLib.Models.UserRole.Manager => "Менеджер",
                ConstructionLib.Models.UserRole.Foreman => "Прораб",
                ConstructionLib.Models.UserRole.Accountant => "Бухгалтер",
                ConstructionLib.Models.UserRole.Client => "Заказчик",
                ConstructionLib.Models.UserRole.User => "Наблюдатель",
                _ => "Пользователь"
            };
        }

        private void LoadDashboard()
        {
            try
            {
                if (PageTitle != null) PageTitle.Text = "Панель управления";
                if (MainContentControl != null)
                {
                    var dashboard = new DashboardView(_projectService, _materialService, _clientService, _contractorService, _employeeService);
                    MainContentControl.Content = dashboard;
                }
            }
            catch (Exception ex)
            {
                if (PageTitle != null) PageTitle.Text = "Ошибка";
                if (MainContentControl != null)
                {
                    MainContentControl.Content = new TextBlock
                    {
                        Text = $"Ошибка загрузки:\n\n{ex.Message}\n\n{ex.InnerException?.Message}",
                        Foreground = Brushes.Red, FontSize = 14,
                        TextWrapping = TextWrapping.Wrap, Margin = new Thickness(20)
                    };
                }
            }
        }

        private void BtnProjects_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Управление проектами";
            if (MainContentControl != null)
                MainContentControl.Content = new ProjectsView(_projectService, _clientService, _contractorService, _employeeService);
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Клиенты";
            if (MainContentControl != null && _clientService != null)
                MainContentControl.Content = new ClientsView(_clientService);
        }

        private void BtnContractors_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Подрядчики";
            if (MainContentControl != null && _contractorService != null)
                MainContentControl.Content = new ContractorsView(_contractorService);
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Сотрудники";
            if (MainContentControl != null && _employeeService != null)
                MainContentControl.Content = new EmployeesView(_employeeService);
        }

        private void BtnMaterials_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Материалы";
            if (MainContentControl != null)
                MainContentControl.Content = new MaterialsView(_materialService);
        }

        private void BtnGantt_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Диаграмма Ганта";
            if (MainContentControl != null)
                MainContentControl.Content = new GanttChartView();
        }

        private void BtnDependencies_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Зависимости между этапами";
            if (MainContentControl != null)
                MainContentControl.Content = new DependenciesView();
        }

        private void BtnKS2_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Акты выполненных работ (КС-2/КС-3)";
            if (MainContentControl != null)
                MainContentControl.Content = new KS2View();
        }

        private void BtnMaterialMovements_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Движение материалов";
            if (MainContentControl != null)
                MainContentControl.Content = new MaterialMovementsView();
        }

        private void BtnAnalytics_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Аналитика и прогнозы";
            if (MainContentControl != null)
                MainContentControl.Content = new AnalyticsDashboardView();
        }

        private void BtnStatistics_Click(object sender, RoutedEventArgs e)
        {
            if (PageTitle != null) PageTitle.Text = "Статистика";
            if (MainContentControl != null)
                MainContentControl.Content = new StatisticsView(_projectService);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SessionManager.Logout();
                Application.Current.Shutdown();
            }
        }
    }
}
