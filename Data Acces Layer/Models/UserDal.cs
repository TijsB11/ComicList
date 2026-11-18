namespace Data_Access.Models
{
    public class UserDal
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }

        public UserDal(int userId, string userName, string email)
        {
            this.UserId = userId;
            this.UserName = userName;
            this.Email = email;
        }
    }
}
