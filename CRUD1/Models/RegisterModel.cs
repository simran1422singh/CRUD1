namespace CRUD1.Models
{
    public class RegisterModel
    {
        public string UserId { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Mobile { get; set; } = null!;

        public int Age { get; set; }

        public string Address { get; set; } = null!;

        public string? Gender { get; set; }

        public IFormFile? PhotoUrl { get; set; }

        public string? Hobbies { get; set; }
        public string HashPassword { get; set; } = string.Empty;
    }
    public class EditUserModel
    {
        public Guid SysId { get; set; }

        public string UserId { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Mobile { get; set; } = null!;

        public int Age { get; set; }

        public string Address { get; set; } = null!;

        public string? Gender { get; set; }

        public string? PhotoUrl { get; set; }

        public string? Hobbies { get; set; }

    }
    public class UpdateUserModel

    {
        public Guid SysId { get; set; }
        public string UserId { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Mobile { get; set; } = null!;

        public int Age { get; set; }

        public string Address { get; set; } = null!;

        public string? Gender { get; set; }

        public IFormFile? PhotoUrl { get; set; }

        public string? Hobbies { get; set; }
      
    }
}
