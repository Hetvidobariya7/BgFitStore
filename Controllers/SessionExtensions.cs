// Extensions/SessionExtensions.cs
using Microsoft.AspNetCore.Http;
using BgFitStore.Models; // Ensure this matches the namespace where your User model is defined
using System.Text.Json;

namespace BgFitStore.Extensions
{
    public static class SessionExtensions
    {
        private const string UserSessionKey = "AuthenticatedUser";

        // Extension method to get the current authenticated user from session
        public static User GetCurrentUser(this ISession session)
        {
            var userJson = session.GetString(UserSessionKey);
            // Use Deserialize<User> from System.Text.Json
            return userJson == null ? null : JsonSerializer.Deserialize<User>(userJson);
        }

        // Extension method to set the authenticated user in session
        public static void SetCurrentUser(this ISession session, User user)
        {
            // Use Serialize from System.Text.Json
            session.SetString(UserSessionKey, JsonSerializer.Serialize(user));
        }
    }
}