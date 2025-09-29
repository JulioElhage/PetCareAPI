namespace PetCareAPI.Models;

public class Appointment
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public int VetId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Scheduled";
    public string Notes { get; set; } = string.Empty;
}