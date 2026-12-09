using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymManagementContext _dbContext=new GymManagementContext();
        //Index 
        public async Task<IActionResult> Index()
        {
            
            //Get data from DATABASE
            
            var plans=await _dbContext.Plans.ToListAsync(); //iquerable of plans

            //return View(); //return view same as action name 
            return View(plans); //return view with the same action name & passing the model
            //return View("viewer"); //return view with name viewer
            //return View("viewer",plans); //return view with name view & passing the model
        }
    }
}
