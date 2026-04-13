using System.ComponentModel.DataAnnotations;

namespace Workout.Model
{
    public class WorkoutLog
    {
        //Primary Key
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;

        //Foreign Key
        [Display(Name = "User")]
        public int UserID { get; set; }
        public User? user { get; set; }

        //Foreign Key
        [Display(Name = "Exercise")]
        public int ExerciseID { get; set; }
        public Exercise? Exercise { get; set; }

    }
}
