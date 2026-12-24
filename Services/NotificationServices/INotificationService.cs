using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Enums;

namespace LmsApi.Services.NotificationServices;

public interface INotificationServicce
{
    List<Notification> GetAllNotifications();

    

}