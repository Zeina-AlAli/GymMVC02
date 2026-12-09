using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class UpdateMemberViewModel
    {
        public string Name { get; set; } = default!;


        [Required(ErrorMessage = "Email is Required")]
        [StringLength(maximumLength: 100, ErrorMessage = "Email at max is 100 Chars")]
        [EmailAddress(ErrorMessage = "Wrong Email Format")]
        public string Email { get; set; } = default!;


        [Required(ErrorMessage = "Phone is Required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(pattern: @"^(010|011|012|015)\d{8}$")]
        public string Phone { get; set; } = default!;


        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "BuildingNumber must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int Building { get; set; }


        [Required(ErrorMessage = "City is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(pattern: @"^[a-zA-Z\s]+$", ErrorMessage = "Name must be letters or spaces only")]
        public string City { get; set; } = default!;


        [Required(ErrorMessage = "Street is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 100 characters")]
        [RegularExpression(pattern: @"^[a-zA-Z\s]+$", ErrorMessage = "Name must be letters or spaces only")]
        public string Street { get; set; } = default!;
    }
}
