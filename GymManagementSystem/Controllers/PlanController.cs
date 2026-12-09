using GymManagementSystem.Entities;
using Microsoft.AspNetCore.Mvc;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        public IActionResult IndexTest()
        {
            List<Plan> plans = new List<Plan>
            {
                new Plan() {Id=10,Description ="TestPlan01"}
            };
            return View(plans);
        }
    }
}
