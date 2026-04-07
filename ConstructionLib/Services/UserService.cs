using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Сервис для работы с пользователями и аутентификации
    /// </summary>
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Аутентификация пользователя
        /// </summary>
        public async Task<SystemUser?> AuthenticateAsync(string username, string password)
        {
            System.Diagnostics.Debug.WriteLine($"🔍 Ищем пользователя: {username}");
            
            var user = await _userRepository.GetByUsernameAsync(username);
            
            if (user == null)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Пользователь '{username}' не найден");
                
                // Покажем всех пользователей в БД
                var allUsers = await _userRepository.GetAllAsync();
                System.Diagnostics.Debug.WriteLine($"📋 Все пользователи в БД:");
                foreach (var u in allUsers)
                {
                    System.Diagnostics.Debug.WriteLine($"   - {u.Username}: {u.FullName} (роль: {u.Role}, активен: {u.IsActive})");
                }
                
                return null;
            }
            
            System.Diagnostics.Debug.WriteLine($"✅ Пользователь найден: {user.Username}, IsActive={user.IsActive}");

            if (!user.IsActive)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Пользователь не активен");
                return null;
            }

            var isValid = VerifyPassword(password, user.PasswordHash);
            System.Diagnostics.Debug.WriteLine($"🔐 Пароль верен: {isValid}");
            
            if (!isValid)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Пароль не совпадает");
                System.Diagnostics.Debug.WriteLine($"   Введённый пароль: {password}");
                System.Diagnostics.Debug.WriteLine($"   Хэш в БД: {user.PasswordHash.Substring(0, Math.Min(30, user.PasswordHash.Length))}...");
                return null;
            }

            // Обновляем время последнего входа
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            System.Diagnostics.Debug.WriteLine($"✅ Успешная аутентификация: {user.FullName}");
            return user;
        }

        /// <summary>
        /// Регистрация нового пользователя
        /// </summary>
        public async Task<SystemUser> RegisterAsync(SystemUser user, string password)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Пароль обязателен", nameof(password));

            // Проверяем, существует ли пользователь
            var existing = await _userRepository.GetByUsernameAsync(user.Username);
            if (existing != null)
                throw new InvalidOperationException("Пользователь с таким именем уже существует");

            // Хэшируем пароль
            user.PasswordHash = HashPassword(password);
            user.CreatedAt = DateTime.Now;
            user.IsActive = true;

            return await _userRepository.AddAsync(user);
        }

        /// <summary>
        /// Изменение пароля пользователя
        /// </summary>
        public async Task ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("Пользователь не найден");

            if (!VerifyPassword(oldPassword, user.PasswordHash))
                throw new InvalidOperationException("Неверный старый пароль");

            user.PasswordHash = HashPassword(newPassword);
            await _userRepository.UpdateAsync(user);
        }

        /// <summary>
        /// Получить всех активных пользователей
        /// </summary>
        public async Task<IEnumerable<SystemUser>> GetActiveUsersAsync()
        {
            var all = await _userRepository.GetAllAsync();
            return all.Where(u => u.IsActive);
        }

        /// <summary>
        /// Получить пользователя по ID
        /// </summary>
        public async Task<SystemUser?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Обновить пользователя
        /// </summary>
        public async Task UpdateUserAsync(SystemUser user)
        {
            await _userRepository.UpdateAsync(user);
        }

        /// <summary>
        /// Удалить пользователя
        /// </summary>
        public async Task DeleteUserAsync(int id)
        {
            await _userRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Создать администратора по умолчанию (если его нет)
        /// </summary>
        public async Task SeedAdminUserAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("   Проверяем admin...");
                var existing = await _userRepository.GetByUsernameAsync("admin");
                if (existing == null)
                {
                    System.Diagnostics.Debug.WriteLine("   Создаём admin...");
                    var adminUser = new SystemUser
                    {
                        Username = "admin",
                        PasswordHash = HashPassword("admin123"),
                        FullName = "Администратор системы",
                        Email = "admin@construction.local",
                        Role = UserRole.Admin,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _userRepository.AddAsync(adminUser);
                    System.Diagnostics.Debug.WriteLine("✅ Создан пользователь admin (пароль: admin123)");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("✅ Admin уже существует");
                }

                System.Diagnostics.Debug.WriteLine("   Проверяем client...");
                var clientUser = await _userRepository.GetByUsernameAsync("client");
                if (clientUser == null)
                {
                    System.Diagnostics.Debug.WriteLine("   Создаём client...");
                    var clientTest = new SystemUser
                    {
                        Username = "client",
                        PasswordHash = HashPassword("client123"),
                        FullName = "Тестовый заказчик",
                        Email = "client@construction.local",
                        Role = UserRole.Client,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _userRepository.AddAsync(clientTest);
                    System.Diagnostics.Debug.WriteLine("✅ Создан пользователь client (пароль: client123)");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("✅ Client уже существует");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка при seed пользователей: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"   Стек: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Хэширование пароля с солью (SHA256)
        /// </summary>
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var salt = Guid.NewGuid().ToByteArray();
            var passwordBytes = Encoding.UTF8.GetBytes(password);
            
            // Соль + пароль
            var combined = new byte[salt.Length + passwordBytes.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(passwordBytes, 0, combined, salt.Length, passwordBytes.Length);
            
            var hash = sha256.ComputeHash(combined);
            
            // Соль + хэш для хранения
            var result = new byte[salt.Length + hash.Length];
            Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
            Buffer.BlockCopy(hash, 0, result, salt.Length, hash.Length);
            
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// Проверка пароля
        /// </summary>
        private bool VerifyPassword(string password, string hash)
        {
            try
            {
                var hashBytes = Convert.FromBase64String(hash);
                var salt = new byte[16]; // Guid = 16 байт
                Buffer.BlockCopy(hashBytes, 0, salt, 0, salt.Length);
                
                using var sha256 = SHA256.Create();
                var passwordBytes = Encoding.UTF8.GetBytes(password);
                
                var combined = new byte[salt.Length + passwordBytes.Length];
                Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
                Buffer.BlockCopy(passwordBytes, 0, combined, salt.Length, passwordBytes.Length);
                
                var computedHash = sha256.ComputeHash(combined);
                
                // Сравниваем хэши
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != hashBytes[salt.Length + i])
                        return false;
                }
                
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
