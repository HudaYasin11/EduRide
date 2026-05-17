using EduRideCode.BL.Logging;
using Org.BouncyCastle.Asn1.Mozilla;
using System.Globalization;

namespace EduRideCode.BL
{
    public class Validator
    {
        private readonly IAppLogger _logger;
        public Validator(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("validator service initialized");

        }
        public bool isValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                _logger.Warning("Email is null or empty");
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email); //this is actually better approach because it actually checks if the email is in a valid format, not just if it contains "@" and "."
                return addr.Address == email;
            }
            catch
            {
                _logger.Warning("Invalid email format");
                return false;
            }
        }
        public bool isValidPhoneNumber(string phone)
        {
            if (string.IsNullOrEmpty(phone))
            {
                _logger.Warning("Phone number is null or empty");
                return false;
            }
            if (phone.Length == 11 && phone.All(char.IsDigit))
            {
                _logger.Debug($"phone validation passed {phone}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid phone number format");
                return false;
            }
        }
        public bool isValidRegistrationNumber(string regNum)
        {
            if (string.IsNullOrEmpty(regNum))
            {
                _logger.Warning("Registration number is null or empty");
                return false;
            }
            if ((regNum.Length >= 5 && regNum.Length <= 20) && regNum.All(char.IsLetterOrDigit))
            {
                _logger.Debug($"registration number validation passed {regNum}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid registration number format");
                return false;
            }
        }
        public bool isValidLicenseNumber(string licenseNum)
        {
            if (string.IsNullOrEmpty(licenseNum))
            {
                _logger.Warning("License number is null or empty");
                return false;
            }
            if ((licenseNum.Length >= 5 && licenseNum.Length <= 20) && licenseNum.All(char.IsLetterOrDigit))
            {
                _logger.Debug($"license number validation passed {licenseNum}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid license number format");
                return false;
            }
        }
        public bool isValidDriverAge(int age) //for driver age
        {
            if (age >= 21 && age <= 60)
            {
                _logger.Debug($"driver age validation passed {age}");
                return true;

            }
            else
            {
                _logger.Warning("Invalid driver age");
                return false;
            }
        }
        public bool isValidLocation(string location) //for route finder logic
        {
            if (string.IsNullOrEmpty(location)) { 
            _logger.Warning("Location is null or empty");
                return false;
            }
            if (location.Length>=3&& location.Length<=100)
            {
                _logger.Debug($"location validation passed {location}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid location format");
                return false;
            }
        }
        public bool isValidShift(string shift) // bus schedules and assigned route
        {
            if (string.IsNullOrWhiteSpace(shift))
            {
                _logger.Warning("Shift is null or empty");
                return false;
            }
            string[] shifts ={ "morning","Morning", "Evening", "evening"};
            if (shifts.Contains(shift))
            {
                _logger.Debug($"shift validation passed {shift}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid shift format");
                return false;
            }
        }
        public bool isValidComplaint(string complainType, string description)
        {
            string validComplainTypes = "Driver Behavior,bus Late, OverCrowded, route Issues, Missed Stop, Others";
            if (string.IsNullOrEmpty(complainType))
            {
                _logger.Warning("Complaint type  is null or empty");
                return false;
            }
            if (string.IsNullOrEmpty(description))
            {
                _logger.Warning("Complaint description  is null or empty");
                return false;
            }
            if (validComplainTypes.Contains(complainType) && complainType.Length >= 3 && complainType.Length <= 50)
            {
                _logger.Debug($"complaint type validation passed {complainType}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid complaint format");
                return false;
            }
           
        }
           
    }
}
