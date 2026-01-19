namespace ProjetExamen.DTOs
{
    public class AuthResponseDTO
    {
        public string Token { get; set; }
        public string UserId { get; set; }
        public int? PharmacistId { get; set; }
        public string Email { get; set; }
        public IEnumerable<string> Roles { get; set; }
    }
}
