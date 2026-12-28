using MyApp.Server.Models;

namespace MyApp.Server.Data;

// Database ko batata hai ki abhi kis company ka user login hai
public class CurrentUser(IHttpContextAccessor accessor)
{
    public int? CompanyId => accessor.HttpContext?.User.GetCompanyId();
}
