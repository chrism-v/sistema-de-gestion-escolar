using System.Text.Json;

namespace SistemaGestionEscolar.Helpers
{
    public static class SessionHelper
    {
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }

        public static int GetCurrentUserId(this ISession session)
        {
            return session.GetInt32("UserId") ?? 0;
        }

        public static void SetCurrentUserId(this ISession session, int userId)
        {
            session.SetInt32("UserId", userId);
        }

        public static string GetCurrentUserRole(this ISession session)
        {
            return session.GetString("UserRole") ?? "";
        }

        public static void SetCurrentUserRole(this ISession session, string role)
        {
            session.SetString("UserRole", role);
        }
    }
}
