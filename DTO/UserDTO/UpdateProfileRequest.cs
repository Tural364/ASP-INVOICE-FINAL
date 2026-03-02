namespace InvoiceManager.DTO.UserDTO;

public class UpdateProfileRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
}