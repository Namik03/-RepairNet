namespace RepairNet.API.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool Status { get; set; }
        public int RoleId { get; set; }

    }


    public class CreateUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
    }

    public class UpdateUserDto 
    { 
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool Status { get; set; }
        public string Email { get; set; }
        public int RoleId { get; set; }

    
    }
}
