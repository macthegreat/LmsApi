using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Data;

namespace LmsApi.Services.NotificationServices;

public class NotificationService : INotificationServicce
{
    private readonly LmsDbContext _context;

    public NotificationService(LmsDbContext dbContext)
    {
        _context = dbContext;
    }

    public List<Notification> GetAllNotifications()
    {
        var mekdi = _context.Notifications.ToList();
        return mekdi;
    }
    
}

