using System.ComponentModel.DataAnnotations;

namespace Workout.Model
{
    public class User
    {
        //Primary Key
        public int Id { get; set; }

        [Required]
        [StringLength (100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        //Navigation Property
        public ICollection<WorkoutLog> workoutLog { get; set; } = new List<WorkoutLog> ();
    }
}
