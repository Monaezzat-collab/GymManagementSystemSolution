using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        //private readonly GymManagementContext _dbContext=new GymManagementContext();
        //private readonly IPlanRepository _planRepository= new PlanRepository();

        //ask for obj"CLR" not create it
        private readonly IPlanRepository _planRepository;
        public PlanController(IPlanRepository planRepository)
        {
            _planRepository=planRepository;
        }

        public async Task<IActionResult> Index()
        {
            
            //Get data from DATABASE
            
            var plans=await _planRepository.GetAllPlanAsync(); //iquerable of plans

            //return View(); //return view same as action name 
            return View(plans); //return view with the same action name & passing the model
            //return View("viewer"); //return view with name viewer
            //return View("viewer",plans); //return view with name view & passing the model
        }
    }
}
