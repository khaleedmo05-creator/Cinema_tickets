namespace Cinema_tickets.Models
{
    public class ApplicationUserOTP
    {
        public string Id {  get; set; }
        public string ApplicationUserId {  get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public string OTP {  get; set; }
        public bool IsValid { get; set; }
        public DateTime IsValidtTo { get; set; }
        public DateTime CreatedAt { get; set; }

        public ApplicationUserOTP() { }
        public ApplicationUserOTP(string ApplicationUserId, string OTP)
        {
            this.ApplicationUserId = ApplicationUserId;
            this.OTP = OTP;
            IsValid = true;
            Id = Guid.NewGuid().ToString();
            IsValidtTo = DateTime.UtcNow.AddMinutes(10);

        }
    }
}
