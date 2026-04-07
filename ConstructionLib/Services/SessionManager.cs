using ConstructionLib.Models;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Менеджер сессии - хранит текущего авторизованного пользователя
    /// </summary>
    public static class SessionManager
    {
        public static SystemUser? CurrentUser { get; set; }

        public static bool IsAuthenticated => CurrentUser != null;

        public static UserRole? CurrentUserRole => CurrentUser?.Role;

        public static void Login(SystemUser user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        /// <summary>
        /// Проверка, имеет ли текущий пользователь указанную роль или выше
        /// </summary>
        public static bool HasRole(UserRole requiredRole)
        {
            if (!IsAuthenticated) return false;

            // Admin имеет доступ ко всему
            if (CurrentUserRole == UserRole.Admin) return true;

            return CurrentUserRole == requiredRole;
        }

        /// <summary>
        /// Может ли пользователь управлять проектами
        /// </summary>
        public static bool CanManageProjects()
        {
            return IsAuthenticated && (
                CurrentUserRole == UserRole.Admin ||
                CurrentUserRole == UserRole.Manager);
        }

        /// <summary>
        /// Может ли пользователь управлять финансами
        /// </summary>
        public static bool CanManageFinances()
        {
            return IsAuthenticated && (
                CurrentUserRole == UserRole.Admin ||
                CurrentUserRole == UserRole.Accountant);
        }

        /// <summary>
        /// Может ли пользователь управлять сотрудниками
        /// </summary>
        public static bool CanManageEmployees()
        {
            return IsAuthenticated && (
                CurrentUserRole == UserRole.Admin ||
                CurrentUserRole == UserRole.Manager);
        }

        /// <summary>
        /// Может ли пользователь просматривать отчеты
        /// </summary>
        public static bool CanViewReports()
        {
            return IsAuthenticated && (
                CurrentUserRole == UserRole.Admin ||
                CurrentUserRole == UserRole.Accountant ||
                CurrentUserRole == UserRole.Manager);
        }

        /// <summary>
        /// Может ли пользователь управлять материалами
        /// </summary>
        public static bool CanManageMaterials()
        {
            return IsAuthenticated && (
                CurrentUserRole == UserRole.Admin ||
                CurrentUserRole == UserRole.Manager ||
                CurrentUserRole == UserRole.Foreman);
        }

        /// <summary>
        /// Может ли пользователь управлять этапами работ
        /// </summary>
        public static bool CanManageWorkStages()
        {
            return IsAuthenticated && (
                CurrentUserRole == UserRole.Admin ||
                CurrentUserRole == UserRole.Manager ||
                CurrentUserRole == UserRole.Foreman);
        }

        /// <summary>
        /// Может ли пользователь просматривать прогресс проектов (для заказчика)
        /// </summary>
        public static bool CanViewProjectProgress()
        {
            return IsAuthenticated && (
                CurrentUserRole == UserRole.Admin ||
                CurrentUserRole == UserRole.Manager ||
                CurrentUserRole == UserRole.Client ||
                CurrentUserRole == UserRole.User);
        }
    }
}
