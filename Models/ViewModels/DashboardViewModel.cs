namespace OnlinePetAdoption.Models.ViewModels;

public class DashboardViewModel
{
    public int TotalPets { get; set; }
    public int AvailablePets { get; set; }
    public int AdoptedPets { get; set; }
    public int TotalUsers { get; set; }
    public int TotalRequests { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int MyPets { get; set; }
    public int MyRequests { get; set; }
}
