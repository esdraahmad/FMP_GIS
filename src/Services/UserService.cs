using UnifierGISModule.Models;

namespace UnifierGISModule.Services
{
    public class UserService
    {
        private readonly List<UserConfig>    _users;
        private readonly List<ProjectConfig> _projects;

        private static readonly Dictionary<string, string> RoleToUserType = new()
        {
            { "Contractor", "contractor" },
            { "Consultant", "consultant" },
            { "Reviewer",   "reviewer"   },
        };

        public UserService(List<UserConfig> users, List<ProjectConfig> projects)
        {
            _users    = users;
            _projects = projects;
        }

        public UserConfig? Authenticate(string username, string password) =>
            _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

        public UserConfig? GetUser(string username) =>
            _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

        public List<ProjectConfig> GetUserProjects(UserConfig user) =>
            _projects.Where(p => user.AssignedProjects.Contains(p.Id)).ToList();

        public static string GetUserType(string role) =>
            RoleToUserType.TryGetValue(role, out var t) ? t : "viewer";
    }
}
