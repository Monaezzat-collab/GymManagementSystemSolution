using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Drawing.Text;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        //private readonly GymManagementContext _dbContext=new GymManagementContext();
        //private readonly IPlanRepository _planRepository= new PlanRepository();

        //ask for obj"CLR" not create it
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            this._membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index()
        {

            //Get data from DATABASE

            var plans = await _planRepository.GetAllPlanAsync(); //iquerable of plans

            //return View(); //return view same as action name 
            return View(plans); //return view with the same action name & passing the model
                                //return View("viewer"); //return view with name viewer
                                //return View("viewer",plans); //return view with name view & passing the model

        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planRepository.GetPlanbyIdAsync(id, ct); //Nullable plan

            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";

                return RedirectToAction(nameof(Index));

            }
            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";

                return RedirectToAction(nameof(Index));

            }

            //Check it has Active membership or not >>controller X repository who check >> membership Repository

            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)

                if (plan.IsActive)
                {
                    TempData["ErrorMessage"] = "Plan Can Not Be Edited";

                    return RedirectToAction(nameof(Index));
                }


            //viewData :Dictionary
            ViewData["Message"] = "Hello";
            //viewBag :Dynamic
            ViewBag.Message = "hello from view bag";
            //tempData :for Redirection
            //Send data from ACTION >> VIEW
            return View(plan);


        }


        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Plan updatedPlan,CancellationToken ct)
        {
            //Check that userData is Valid
            //1st >> ModelBinder Bind form Data into Object Properties "Parameters" & Checks PlanValidation (DataAnnotation)
            //2nd >> ModelState Set IsValid Value
            if (!ModelState.IsValid) //isValid=false !false: true
            {
                return View(updatedPlan);
            }

            var plan =await _planRepository.GetPlanbyIdAsync(id,ct);
            if (plan==null||!plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Updated";
                return RedirectToAction(nameof(Index));
            }
            var hasActiveMembership =await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "This Plan Can Not be Updated";
                RedirectToAction(nameof(Index));
            }
            //Manually Update >> Only mentioned Properties will marked as Modified

            plan.Price= updatedPlan.Price;
            plan.Description= updatedPlan.Description;
            plan.DurationDays= updatedPlan.DurationDays;
            plan.UpdatedAt= DateTime.UtcNow;
            //Update Plan >> save changes >> Repository

          var result=await  _planRepository.UpdatedAsync(plan,ct); //Returns the count of Affected rows
            if (result==0) //there is no updated Plans
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update"); //Key,error
                return View (updatedPlan);
            }
            else
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

        }
            #endregion
    }
}
