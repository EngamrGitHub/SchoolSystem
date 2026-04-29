using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;

namespace SchoolSystem.API.Controllers;

public class AttendanceController : BaseController<Attendance>
{
    public AttendanceController(IGenericService<Attendance> service) : base(service)
    {
    }
}
