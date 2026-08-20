using Microsoft.AspNetCore.Mvc;
using NewLifeHospital.ServiceLayer;
using NewLifeHospital.Web.Models;
using NewLifeHospital.DataAccessLayer.Models;

namespace Web.Controllers
{
    public class PatientController : Controller
    {
        private readonly IService _service;
        public PatientController(IService service)
        {
            _service = service;
        }
        public IActionResult Index()
        {
            List<PatientInfoDetail> patientInfoDetails = _service.GetAllPatients();
            List<PatientInfo> patientInfos = new List<PatientInfo>();
            foreach(PatientInfoDetail patientInfo in patientInfoDetails)
            {
                PatientInfo patient = new PatientInfo();
                patient.RegistrationId = patientInfo.RegistrationId;
                patient.PatientName = patientInfo.PatientName;
                patient.Age = patientInfo.Age;
                patient.Gender = patientInfo.Gender;
                patient.BloodGroup = patientInfo.BloodGroup;
                patient.ContactNumber = patientInfo.ContactNumber;
                patient.EmailID = patientInfo.EmailID;
                patientInfos.Add(patient);
            }
            return View(patientInfos);
        }
        [HttpGet]
        public IActionResult RegisterForMembership()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegisterForMembership(PatientInfo pObj)
        {
            try
            {
                PatientInfoDetail patientInfo = new PatientInfoDetail();
                patientInfo.RegistrationId = pObj.RegistrationId;
                patientInfo.PatientName = pObj.PatientName;
                patientInfo.Gender = pObj.Gender;
                patientInfo.Age = pObj.Age;
                patientInfo.ContactNumber = pObj.ContactNumber;
                patientInfo.BloodGroup= pObj.BloodGroup;
                patientInfo.EmailID = pObj.EmailID;

                bool result = _service.RegisterForMembership(patientInfo);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                return View(pObj);
            }
            catch (Exception)
            {
                return View(pObj);
            }
        }
        [HttpGet]
        public IActionResult CancelMembership()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CancelMembership(int registrationId)
        {
            try
            {
                bool status = _service.CancelMembership(registrationId);
                if (status)
                {
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }
            catch (Exception)
            {
                return NotFound();
            }

        }
        [HttpGet]
        public IActionResult UpdateEmail()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UpdateEmail(int registrationId, string emailId)
        {
            try
            {
                bool status = _service.UpdateEmail(registrationId, emailId);
                if (status)
                {
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
    }
}
