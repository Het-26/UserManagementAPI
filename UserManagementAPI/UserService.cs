using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        // In-memory store seeded with sample data
        private readonly List<User> _users = new()
        {
            new User { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", Role = "Admin",   CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new User { Id = 2, Name = "Bob Smith",     Email = "bob@example.com",   Role = "User",    CreatedAt = DateTime.UtcNow.AddDays(-5)  },
            new User { Id = 3, Name = "Carol White",   Email = "carol@example.com", Role = "Manager", CreatedAt = DateTime.UtcNow.AddDays(-2)  },
        };

        private int _nextId = 4;

        public IEnumerable<User> GetAll() => _users.ToList();

        public User? GetById(int id) =>
            _users.FirstOrDefault(u => u.Id == id);

        public User Create(UserDto dto)
        {
            var user = new User
            {
                Id        = _nextId++,
                Name      = dto.Name.Trim(),
                Email     = dto.Email.Trim().ToLower(),
                Role      = dto.Role.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _users.Add(user);
            return user;
        }

        public User? Update(int id, UserDto dto)
        {
            var user = GetById(id);
            if (user is null) return null;

            user.Name  = dto.Name.Trim();
            user.Email = dto.Email.Trim().ToLower();
            user.Role  = dto.Role.Trim();
            return user;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user is null) return false;
            _users.Remove(user);
            return true;
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            var normalized = email.Trim().ToLower();
            return _users.Any(u =>
                u.Email == normalized &&
                (excludeId == null || u.Id != excludeId));
        }
    }
}
