namespace ServiceCenterManagement.DTOs.Auth
{
    public class VerifyOtpResultDto
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
