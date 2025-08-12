namespace ReactCrudDemo.Models.Users
{
    public class AuthenticateResponse
    {
        public int Id { get; set; }
        public string email { get; set; }
        public string JwtToken { get; set; }
    }
}