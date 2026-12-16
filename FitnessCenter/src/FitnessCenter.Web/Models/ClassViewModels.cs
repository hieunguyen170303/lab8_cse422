using System.ComponentModel.DataAnnotations;
using FitnessCenter.Core.Bookings;
using FitnessCenter.Core.Classes;
using FitnessCenter.Core.Members;

namespace FitnessCenter.Web.Models;

public class ClassForm
{
    public Guid Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Required, Display(Name = "Trainer")]
    public Guid? TrainerId { get; set; }

    [Required]
    public DateTime? Start { get; set; }

    [Range(15, 240), Display(Name = "Duration (minutes)")]
    public int Minutes { get; set; } = 60;

    [Range(1, 200)]
    public int Capacity { get; set; } = 20;

    public IReadOnlyList<Trainer> Trainers { get; set; } = [];
}

public record ClassList(
    IReadOnlyList<FitnessClass> Classes,
    IReadOnlyList<Trainer> Trainers,
    Guid? TrainerId,
    DateTime? Date);

public record ClassDetails(
    FitnessClass Class,
    IReadOnlyList<Booking> Bookings,
    IReadOnlyList<Member> Members);
