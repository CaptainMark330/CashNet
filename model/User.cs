namespace CashNet.Models
{
    public class User
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Pin { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }
}
