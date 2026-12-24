using System.Reflection.Metadata;
using LmsApi.models;
using LmsApi.Services.NotificationServices;
using Microsoft.AspNetCore.Mvc;

namespace LmsApi.Controller;

[ApiController]
[Route("v1/api/[controller]")]

public class NotificationController(INotificationServicce _servicce) : ControllerBase
{
    [HttpGet()]
    public IActionResult GetAll()
    {

        var result = _servicce.GetAllNotifications();
        return Ok(result);  

    }
}