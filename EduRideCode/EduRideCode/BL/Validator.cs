using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Org.BouncyCastle.Asn1.Mozilla;
using System.ComponentModel.DataAnnotations;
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
            if (string.IsNullOrEmpty(location))
            {
                _logger.Warning("Location is null or empty");
                return false;
            }
            if (location.Length >= 3 && location.Length <= 100)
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
            string[] shifts = { "morning", "Morning", "Evening", "evening" };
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
        public bool isValidAmount(decimal amount)
        {
            if (amount > 0)
            {
                _logger.Debug($"amount validation passed {amount}");
                return true;
            }
            else
            {
                _logger.Warning($"Invalid amount {amount} must be greater than 0"); return false;
            }
        }
        public bool IsValidSalary(decimal salary)
        {

            if (salary > 0)
            {
                _logger.Debug($"salary validation passed {salary}"); return true;
            }
            else
            {
                _logger.Warning($"Invalid salary {salary} must be greater than 0"); return false;
            }


        }
        public bool IsValidBusNumber(string busNumber)
        {
            if (string.IsNullOrWhiteSpace(busNumber))
            {
                _logger.Warning("Bus number is empty");
                return false;
            }
            if (busNumber.Length >= 3 && busNumber.Length <= 10)
            {
                _logger.Debug($"bus number validation passed {busNumber}");
                return true;

            }
            else
            {
                _logger.Warning("Invalid bus number format");
                return false;
            }

        }
        public bool IsValidRouteNumber(string routeNumber)
        {
            if (string.IsNullOrWhiteSpace(routeNumber))
            {
                _logger.Warning("Route number is empty");
                return false;
            }

            if (routeNumber.Length >= 2 && routeNumber.Length <= 20)
            {
                _logger.Debug($"route number validation passed {routeNumber}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid route number format");
                return false;
            }
        }
        public bool IsValidOccupancy(int currentOccupancy, int capacity)
        {


            if (currentOccupancy >= 0 && currentOccupancy <= capacity)
            {
                _logger.Debug($"occupancy validation passed {currentOccupancy}/{capacity}");
                return true;
            }
            else
            {
                _logger.Warning("Invalid occupancy: {Current}/{Capacity}", currentOccupancy, capacity);
                return false;
            }
        }
        public bool IsValidStopOrder(int stopOrder)
        {
            bool isValid = stopOrder >= 1;

            if (!isValid)
                _logger.Warning("Invalid stop order: {StopOrder}. Must be 1 or greater", stopOrder);

            return isValid;
        }
        public ValidationResult ValidateStudent(Student student)
        {
            _logger.Information("Starting student validation for: {Name}", student.Name);

            var result = new ValidationResult();

            // Validate email
            if (!isValidEmail(student.Email))
                result.AddError("Email", "Invalid email format. Example: name@domain.com");

            // Validate registration number
            if (!isValidRegistrationNumber(student.RegistrationNumber))
                result.AddError("RegistrationNumber", "Registration number must be 5-20 characters");

            // Validate name
            if (string.IsNullOrWhiteSpace(student.Name))
                result.AddError("Name", "Student name is required");
            else if (student.Name.Length < 2)
                result.AddError("Name", "Name must be at least 2 characters");

            // Validate phone
            if (!string.IsNullOrWhiteSpace(student.PhoneNumber))
            {
                if (!isValidPhoneNumber(student.PhoneNumber))
                    result.AddError("PhoneNumber", "Phone number must be 11 digits");
            }

            // Validate address (optional but if provided, must be reasonable)
            if (!string.IsNullOrWhiteSpace(student.Address) && student.Address.Length > 200)
                result.AddError("Address", "Address cannot exceed 200 characters");

            // Log result
            if (result.IsValid)
                _logger.Information("✅ Student {Name} validated successfully", student.Name);
            else
                _logger.Warning("❌ Student validation failed for {Name}: {Errors}",
                    student.Name, result.GetErrorMessage());

            return result;
        }
        public ValidationResult ValidateDriver(Driver driver)
        {
            _logger.Information("Starting driver validation for: {Name}", driver.Name);

            var result = new ValidationResult();

            // Validate email
            if (!isValidEmail(driver.Email))
                result.AddError("Email", "Invalid email format");

            // Validate phone
            if (!isValidPhoneNumber(driver.PhoneNumber))
                result.AddError("PhoneNumber", "Phone number must be 11 digits");

            // Validate license
            if (!isValidLicenseNumber(driver.LicenseNumber))
                result.AddError("LicenseNumber", "Valid license number is required");

            // Validate age
            if (!isValidDriverAge(driver.Age))
                result.AddError("Age", "Driver age must be between 21 and 65");

            // Validate name
            if (string.IsNullOrWhiteSpace(driver.Name))
                result.AddError("Name", "Driver name is required");

            // Validate address
            if (!string.IsNullOrWhiteSpace(driver.Address) && driver.Address.Length > 200)
                result.AddError("Address", "Address cannot exceed 200 characters");

            // Validate salary (if provided)
            if (driver.Salary > 0 && !IsValidSalary(driver.Salary))
                result.AddError("Salary", "Salary must be greater than 0");

            // Log result
            if (result.IsValid)
                _logger.Information("✅ Driver {Name} validated successfully", driver.Name);
            else
                _logger.Warning("❌ Driver validation failed for {Name}: {Errors}",
                    driver.Name, result.GetErrorMessage());

            return result;
        }
        public ValidationResult ValidateAdmin(Admin admin)
        {
            var result = new ValidationResult();

            if (!isValidEmail(admin.Email))
                result.AddError("Email", "Invalid email format");

            if (string.IsNullOrWhiteSpace(admin.Name))
                result.AddError("Name", "Admin name is required");

            if (string.IsNullOrWhiteSpace(admin.Password))
                result.AddError("Password", "Password is required");
            else if (admin.Password.Length < 6)
                result.AddError("Password", "Password must be at least 6 characters");

            return result;
        }
        public ValidationResult ValidateBus(Bus bus)
        {
            var result = new ValidationResult();

            if (!IsValidBusNumber(bus.BusNumber))
                result.AddError("BusNumber", "Valid bus number is required");

            if (bus.Capacity <= 0)
                result.AddError("Capacity", "Capacity must be greater than 0");
            else if (bus.Capacity > 100)
                result.AddError("Capacity", "Capacity cannot exceed 100");

            if (bus.CurrentOccupancy < 0)
                result.AddError("CurrentOccupancy", "Occupancy cannot be negative");
            else if (bus.CurrentOccupancy > bus.Capacity)
                result.AddError("CurrentOccupancy", "Occupancy cannot exceed capacity");

            return result;
        }
        public ValidationResult ValidateRouteMerge(EduRideCode.Models.Route route1, EduRideCode.Models.Route route2)
        {
            var result = new ValidationResult();

            if (route1 == null)
                result.AddError("Route1", "First route is null");

            if (route2 == null)
                result.AddError("Route2", "Second route is null");

            if (route1?.RouteId == route2?.RouteId)
                result.AddError("SameRoute", "Cannot merge a route with itself");

            if (route1?.Shift != route2?.Shift)
                result.AddError("Shift", "Cannot merge routes with different shifts");

            return result;
        }
    }

    public class ValidationResult
    {
        private readonly List<string> _fields = new List<string>();
        private readonly List<string> _messages = new List<string>();

        public bool IsValid
        {
            get { return _fields.Count == 0; }
        }

        public void AddError(string field, string message)
        {
            _fields.Add(field);
            _messages.Add(message);
        }

        public string GetErrorMessage()
        {
            if (_fields.Count == 0)
            {
                return "No errors";
            }

            string result = "";
            for (int i = 0; i < _fields.Count; i++)
            {
                if (i > 0)
                {
                    result = result + "; ";
                }
                result = result + _fields[i] + ": " + _messages[i];
            }
            return result;
        }

        public List<string> GetAllFields()
        {
            List<string> copy = new List<string>();
            for (int i = 0; i < _fields.Count; i++)
            {
                copy.Add(_fields[i]);
            }
            return copy;
        }

        public List<string> GetAllMessages()
        {
            List<string> copy = new List<string>();
            for (int i = 0; i < _messages.Count; i++)
            {
                copy.Add(_messages[i]);
            }
            return copy;
        }

        public List<string> GetErrorsForField(string field)
        {
            List<string> errors = new List<string>();
            for (int i = 0; i < _fields.Count; i++)
            {
                if (_fields[i] == field)
                {
                    errors.Add(_messages[i]);
                }
            }
            return errors;
        }

        public int GetErrorCount()
        {
            return _fields.Count;
        }

        public void ClearErrors()
        {
            _fields.Clear();
            _messages.Clear();
        }
    }
}


