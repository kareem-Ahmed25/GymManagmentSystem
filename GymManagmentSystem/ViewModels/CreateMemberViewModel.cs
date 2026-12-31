using GymManagmentSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage ="Name is Required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name Must be between 2 and 500")]
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage ="Name can only contain letters and spaces")]
   
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Email is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Email cant be longer than 100")]
        [EmailAddress(ErrorMessage ="Invalid Email Format")]
        public string Email { get; set; }=default!;

        [Required(ErrorMessage = "Phone is Required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",ErrorMessage ="phone number must be valid Egyption mobile number")]
        public string Phone { get; set; }=default!;

        [Required(ErrorMessage = "Date of birth is Required")]
        [DataType(DataType.Date)]
        [Display(Name="Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender is required [Female , Male]")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "BuildingNumber is required")]
        [Range(1, 9000, ErrorMessage = "BuildingNumber must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }


        [Required(ErrorMessage = "City is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City cant be longer than 100")]

        public string City { get; set; }=default!;

        [Required(ErrorMessage = "Street is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters and spaces")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Street cant be longer than 100")]

        public string Street { get; set; }=default!;


    }
}
