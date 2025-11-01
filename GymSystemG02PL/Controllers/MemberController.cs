using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02BLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemG02PL.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService) 
        {
            _memberService = memberService;
        }
        #region GetAllMemers
        public IActionResult Index()
        {
            var members=_memberService.GetAllMembers();

            return View(members);
        }
        #endregion

        #region GetDetails
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";

                return RedirectToAction(nameof(Index));
            }
            var member = _memberService.GetmemberDetails(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(member);



        }
        #endregion
        #region Get Health Record Details
        public IActionResult HealthRecordDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            var healthRecord = _memberService.GetHealthRecordDetails(id);
            if (healthRecord == null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(healthRecord);
        }


        #endregion

        #region create Member
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateMember(CreateMemberViewModel createMemberViewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Feilds");
                return View(nameof(Create), createMemberViewModel);



            }


            bool Result = _memberService.CreateMembers(createMemberViewModel);
            if (Result)
            {
                TempData["SuccsessMessage"] = "Member created Successfuly";

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create member";

            }

            return RedirectToAction(nameof(Index));

        }

        #endregion
        #region Edit member
        public IActionResult MemberEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            var member = _memberService.GetMemberToUpdate(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public IActionResult MemberEdit([FromRoute]int Id ,MemberToUpdateViewModel updateMemberViewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Feilds");
                return View(updateMemberViewModel);
            }
            bool Result = _memberService.UpdateMember(Id, updateMemberViewModel);
            if (Result)
            {
                TempData["SuccsessMessage"] = "Member Updated Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Update member";
            }
            return RedirectToAction(nameof(Index));

        }
        #endregion
        #region  Delete Member
public IActionResult Delete(int id)
        {
            if(id<=0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            var member = _memberService.GetmemberDetails(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MemberId = id;
            ViewBag.MemberName = member.Name;
            return View();

            }
        public IActionResult ConfirmDeleteMember(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            bool Result = _memberService.DeleteMember(id);
            if (Result)
            {
                TempData["SuccsessMessage"] = "Member Deleted Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Delete member";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
