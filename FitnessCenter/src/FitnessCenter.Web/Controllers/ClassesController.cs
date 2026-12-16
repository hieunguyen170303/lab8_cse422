using FitnessCenter.Core.Classes;
using FitnessCenter.Core.Services;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public class ClassesController : AppController
{
    private readonly ClassService _classes;
    private readonly IClassQueryService _queries;
    private readonly BookingService _bookings;
    private readonly MemberService _members;

    public ClassesController(ClassService classes, IClassQueryService queries,
        BookingService bookings, MemberService members)
    {
        _classes = classes;
        _queries = queries;
        _bookings = bookings;
        _members = members;
    }

    public IActionResult Index(Guid? trainerId, DateTime? date) => View(new ClassList(
        _queries.Search(trainerId, date), _classes.GetTrainers(), trainerId, date));

    public IActionResult Details(Guid id) => ViewOrNotFound(() => new ClassDetails(
        _classes.Get(id), _bookings.GetForClass(id), _members.Search()));

    public IActionResult Create() => View(WithTrainers(new ClassForm()));

    [HttpPost]
    public IActionResult Create(ClassForm form)
    {
        if (ModelState.IsValid && TryRun(
                () => _classes.Add(form.Title, form.TrainerId!.Value, form.Start!.Value, form.Minutes, form.Capacity),
                "Class added."))
            return RedirectToAction(nameof(Index));
        return View(WithTrainers(form));
    }

    public IActionResult Edit(Guid id) => ViewOrNotFound(() =>
    {
        var c = _classes.Get(id);
        return WithTrainers(new ClassForm
        {
            Id = c.Id, Title = c.Title, TrainerId = c.Trainer.Id, Start = c.Slot.Start,
            Minutes = (int)(c.Slot.End - c.Slot.Start).TotalMinutes, Capacity = c.Capacity
        });
    });

    [HttpPost]
    public IActionResult Edit(Guid id, ClassForm form)
    {
        if (ModelState.IsValid && TryRun(
                () => _classes.Update(id, form.Title, form.TrainerId!.Value, form.Start!.Value, form.Minutes, form.Capacity),
                "Class updated."))
            return RedirectToAction(nameof(Index));
        return View(WithTrainers(form));
    }

    [HttpPost]
    public IActionResult Cancel(Guid id)
    {
        TryRun(() => _classes.Cancel(id), "Class cancelled. Booked members were notified.");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public IActionResult Delete(Guid id)
    {
        TryRun(() => _classes.Delete(id), "Class deleted.");
        return RedirectToAction(nameof(Index));
    }

    private ClassForm WithTrainers(ClassForm form)
    {
        form.Trainers = _classes.GetTrainers();
        return form;
    }
}
