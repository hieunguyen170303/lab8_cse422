using FitnessCenter.Core.Members;
using FitnessCenter.Core.Repositories;
using FitnessCenter.Core.Services;

namespace FitnessCenter.Web;

/// <summary>Sample data, so the application can be tried right away.</summary>
public static class SeedData
{
    public static void Initialize(IServiceProvider services)
    {
        var trainers = services.GetRequiredService<IRepository<Trainer>>();
        var lan = new Trainer("Tran Thi Lan", new ContactInfo("lan@fit.vn", "0901000001"), "Yoga");
        var minh = new Trainer("Le Van Minh", new ContactInfo("minh@fit.vn", "0901000002"), "Strength");
        trainers.Add(lan);
        trainers.Add(minh);

        var members = services.GetRequiredService<MemberService>();
        var memberships = services.GetRequiredService<MembershipService>();
        var an = members.Add("M001", "Nguyen Van An", "an@mail.vn", "0912000001", NotificationChannel.Email);
        var binh = members.Add("M002", "Pham Thi Binh", "binh@mail.vn", "0912000002", NotificationChannel.Sms);
        members.Add("M003", "Hoang Quoc Cuong", "cuong@mail.vn", "0912000003", NotificationChannel.Push);
        memberships.Purchase(an.Id, "BASIC", 3, "Cash");
        memberships.Purchase(binh.Id, "VIP", 12, "Card");

        var classes = services.GetRequiredService<ClassService>();
        var tomorrow = DateTime.Today.AddDays(1);
        classes.Add("Morning Yoga", lan.Id, tomorrow.AddHours(7), 60, 15);
        classes.Add("Power Lifting", minh.Id, tomorrow.AddHours(18), 90, 10);
    }
}
