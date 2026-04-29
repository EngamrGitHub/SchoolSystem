using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;

namespace SchoolSystem.API.Controllers;

public class RolesController : BaseController<Role>
{
    public RolesController(IGenericService<Role> service) : base(service)
    {
    }
}
