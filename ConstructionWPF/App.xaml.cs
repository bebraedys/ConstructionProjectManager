using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories;
using ConstructionLib.Repositories.Interfaces;
using ConstructionLib.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ConstructionWPF
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                base.OnStartup(e);

                var services = new ServiceCollection();
                ConfigureServices(services);
                ServiceProvider = services.BuildServiceProvider();

                using var scope = ServiceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ConstructionDbContext>();

                System.Diagnostics.Debug.WriteLine("🔄 Подключение к БД...");

                // Пересоздаём БД с нуля по текущей модели
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                System.Diagnostics.Debug.WriteLine("✅ БД подключена");

                // Создаём пользователей (admin/client)
                SeedUsers(context);

                // ✅ Показываем MainWindow
                var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                System.Diagnostics.Debug.WriteLine("✅ MainWindow запущен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска:\n{ex.Message}\n\n{ex.InnerException?.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        private void SeedUsers(ConstructionDbContext context)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"👥 Пользователей в БД: {context.SystemUsers.Count()}");

                // Находим клиента "Иванов Сергей Петрович" для привязки
                var ivanovClient = context.Clients.FirstOrDefault(c => c.Name.Contains("Иванов"));
                int? ivanovId = ivanovClient?.Id;

                // Всегда пересоздаём admin и client
                foreach (var username in new[] { "admin", "client" })
                {
                    var existing = context.SystemUsers.FirstOrDefault(u => u.Username == username);
                    if (existing != null)
                    {
                        context.SystemUsers.Remove(existing);
                        context.SaveChanges();
                        System.Diagnostics.Debug.WriteLine($"  🗑️ Удалён старый {username}");
                    }

                    var password = username == "admin" ? "admin123" : "client123";
                    var fullName = username == "admin" ? "Администратор" : "Иванов Сергей Петрович";
                    var email = username == "admin" ? "admin@local.local" : "ivanov@mail.ru";
                    var role = username == "admin" ? UserRole.Admin : UserRole.Client;
                    int? clientId = username == "client" ? ivanovId : null;

                    using var sha256 = System.Security.Cryptography.SHA256.Create();
                    var salt = Guid.NewGuid().ToByteArray();
                    var passBytes = System.Text.Encoding.UTF8.GetBytes(password);
                    var combined = new byte[salt.Length + passBytes.Length];
                    System.Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
                    System.Buffer.BlockCopy(passBytes, 0, combined, salt.Length, passBytes.Length);
                    var hash = sha256.ComputeHash(combined);
                    var result = new byte[salt.Length + hash.Length];
                    System.Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
                    System.Buffer.BlockCopy(hash, 0, result, salt.Length, hash.Length);

                    context.SystemUsers.Add(new SystemUser
                    {
                        Username = username,
                        PasswordHash = Convert.ToBase64String(result),
                        FullName = fullName,
                        Email = email,
                        Role = role,
                        ClientId = clientId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    });
                    context.SaveChanges();
                    System.Diagnostics.Debug.WriteLine($"  ✅ Создан {username} ({password}), ClientId={clientId}");
                }

                System.Diagnostics.Debug.WriteLine($"👥 Итого пользователей: {context.SystemUsers.Count()}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ SeedUsers ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"  Inner: {ex.InnerException?.Message}");
            }
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContextFactory<ConstructionDbContext>(options =>
                options.UseNpgsql("Host=localhost;Database=construction_manager;Username=postgres;Password=postgres"));

            services.AddDbContext<ConstructionDbContext>(options =>
                options.UseNpgsql("Host=localhost;Database=construction_manager;Username=postgres;Password=postgres"));

            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IContractorRepository, ContractorRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IWorkStageRepository, WorkStageRepository>();
            services.AddScoped<IMaterialRepository, MaterialRepository>();
            services.AddScoped<IUserRepository, SystemUserRepository>();

            services.AddScoped<ProjectService>();
            services.AddScoped<ClientService>();
            services.AddScoped<ContractorService>();
            services.AddScoped<EmployeeService>();
            services.AddScoped<WorkStageService>();
            services.AddScoped<MaterialService>();
            services.AddScoped<UserService>();
            services.AddScoped<DependencyService>();
            services.AddScoped<CriticalPathService>();
            services.AddScoped<ProductionCalendarService>();
            services.AddScoped<KS2Service>();
            services.AddScoped<AttachmentService>();
            services.AddScoped<VarianceAnalysisService>();
            services.AddScoped<MaterialTransactionService>();
            services.AddScoped<ForecastService>();
            services.AddScoped<ReportService>();

            services.AddTransient<MainWindow>();
        }
    }
}
