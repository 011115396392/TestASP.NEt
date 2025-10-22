namespace Lab.Controllers.DTOS
{
    public class BorrowerDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        // Optional
        public int ActiveLoansCount { get; set; }
    }
}
