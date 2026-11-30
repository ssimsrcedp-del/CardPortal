using System.ComponentModel.DataAnnotations;
namespace CardPortal.Models;

public class LoginVm {
    [Required(ErrorMessage = "Enter your user name")] public string UserName { get; set; }
    [Required(ErrorMessage = "Enter your password")] public string Password { get; set; }
}
public class CardHolder {
    public int CardHolderId { get; set; }
    [Required(ErrorMessage = "Card number is required"), StringLength(30)] public string CardNumber { get; set; }
    [Required(ErrorMessage = "Holder name is required"), StringLength(100)] public string HolderName { get; set; }
    [DataType(DataType.Date)] public DateTime? DateOfBirth { get; set; }
    public string Gender { get; set; }
    [Phone] public string Phone { get; set; }
    [EmailAddress] public string Email { get; set; }
    public string Address { get; set; }
    [DataType(DataType.Date), Required] public DateTime RegistrationDate { get; set; } = DateTime.Today;
    public List<FamilyMember> Family { get; set; } = new();
}
public class FamilyMember {
    public int FamilyMemberId { get; set; }
    public int CardHolderId { get; set; }
    [Required(ErrorMessage = "Member name is required"), StringLength(100)] public string MemberName { get; set; }
    [Required(ErrorMessage = "Select a relationship")] public string Relationship { get; set; }
    [DataType(DataType.Date)] public DateTime? DateOfBirth { get; set; }
    public string Gender { get; set; }
    [Phone] public string Phone { get; set; }
}
public class SearchVm {
    public string Name { get; set; }
    public string CardNumber { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public List<CardHolder> Results { get; set; } = new();
    public List<string> Relationships => new() { "Spouse", "Son", "Daughter", "Father", "Mother", "Brother", "Sister", "Other" };
}
