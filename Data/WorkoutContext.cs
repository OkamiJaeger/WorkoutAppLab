using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Workout.Model;

namespace Workout.Data
{
    public class WorkoutContext : DbContext
    {
        public WorkoutContext (DbContextOptions<WorkoutContext> options)
            : base(options)
        {
        }

        public DbSet<Workout.Model.User> User { get; set; } = default!;
        public DbSet<Workout.Model.Exercise> Exercise { get; set; } = default!;
        public DbSet<Workout.Model.WorkoutLog> WorkoutLog { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Seed Data for the User table
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Airon Herman", Email = "herma145@mail.nmc.edu"},
                new User { Id = 2, Name = "Lisa Balbach", Email = "lbalbach@nmc.edu" },
                new User { Id = 3, Name = "Cookie Crumb", Email = "cookie@wherethecookiecrumbles.com" }
                );
            //Seed Data for the Exercise table
            modelBuilder.Entity<Exercise>().HasData(
                new Exercise { Id = 1, Name = "Jog", Type = Workout.Model.Type.Cardio, Duration = 30},
                new Exercise { Id = 2, Name = "Push Up", Type = Workout.Model.Type.Strength, MuscleGroup = "Chest", Reps = 10, Sets = 3 },
                new Exercise { Id = 3, Name = "Squat", Type = Workout.Model.Type.Strength, MuscleGroup = "Legs", Reps = 15, Sets = 3 },
                new Exercise { Id = 4, Name = "Yoga", Type = Workout.Model.Type.Flexibility, Duration = 30 }
                );
            //Seed data for the WorkoutLog table
            modelBuilder.Entity<WorkoutLog>().HasData(
                new WorkoutLog { Id = 1, Date = DateTime.Today, UserID = 1, ExerciseID = 1 },
                new WorkoutLog { Id = 2, Date = DateTime.Today.AddDays(-1), UserID = 2, ExerciseID = 2 },
                new WorkoutLog { Id = 3, Date = DateTime.Today.AddDays(-7), UserID = 3, ExerciseID = 3 },
                new WorkoutLog { Id = 4, Date = DateTime.Today.AddDays(-2), UserID = 1, ExerciseID = 4 }
                );
        }
    }
}
