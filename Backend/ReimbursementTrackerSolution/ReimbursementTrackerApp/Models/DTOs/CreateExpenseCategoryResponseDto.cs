namespace ReimbursementTrackerApp.Models.DTOs
{
    public class CreateExpenseCategoryResponseDto
    {
        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal MaxLimit { get; set; }
    }
}
