using GymManagementSystem.Entities.Enums;
using GymManagementSystem.ViewModels.MemberViewModels;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class CreateTrainerViewModel : CreateMemberViewModel
    {

        [Required(ErrorMessage = "Speciality is Required")]
        [EnumDataType(typeof(Specialities), ErrorMessage = "Speciality must be GeneralFitness, Yoga, Boxing or CrossFit")]
        public Specialities Speciality { get; set; }

    }
}
