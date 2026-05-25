using EduRideCode.BL.Logging;
using EduRideCode.Models;
using System.Text.RegularExpressions;
using BusRoute = EduRideCode.Models.Route;

namespace EduRideCode.BL
{
    public class Validator
    {
        private readonly IAppLogger _logger;

        public Validator(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("Validator Service Initialized");
        }

        // Email validation using MailAddress (from User object)
        public bool isValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                _logger.Warning("Email is null or empty");
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                _logger.Warning("Invalid email format: " + email);
                return false;
            }
        }

        // Phone validation
        public bool isValidPhoneNumber(string phone)
        {
            if (string.IsNullOrEmpty(phone))
            {
                _logger.Warning("Phone number is null or empty");
                return false;
            }
            if (phone.Length == 11 && phone.All(char.IsDigit))
            {
                return true;
            }
            else
            {
                _logger.Warning("Invalid phone number format: " + phone);
                return false;
            }
        }

        // Registration number validation
        public bool isValidRegistrationNumber(string regNum)
        {
            if (string.IsNullOrEmpty(regNum))
            {
                _logger.Warning("Registration number is null or empty");
                return false;
            }
            if (regNum.Length >= 5 && regNum.Length <= 20)
            {
                return true;
            }
            else
            {
                _logger.Warning("Invalid registration number format: " + regNum);
                return false;
            }
        }

        // License number validation
        public bool isValidLicenseNumber(string licenseNum)
        {
            if (string.IsNullOrEmpty(licenseNum))
            {
                _logger.Warning("License number is null or empty");
                return false;
            }
            if (licenseNum.Length >= 5 && licenseNum.Length <= 20)
            {
                return true;
            }
            else
            {
                _logger.Warning("Invalid license number format: " + licenseNum);
                return false;
            }
        }

        // Driver age validation
        public bool isValidDriverAge(int age)
        {
            if (age >= 21 && age <= 60)
            {
                return true;
            }
            else
            {
                _logger.Warning("Invalid driver age: " + age);
                return false;
            }
        }

        // ==========================================
        // VALIDATION METHODS USING User OBJECT
        // ==========================================

        // Validate Student with its associated User
        public ValidationResult ValidateStudent(Student student, User user)
        {
            _logger.Information("Starting student validation for: " + student.Name);

            var result = new ValidationResult();

            // Validate email from User object (not Student)
            if (!isValidEmail(user.Email))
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

            // Validate address (optional)
            if (!string.IsNullOrWhiteSpace(student.Address) && student.Address.Length > 200)
                result.AddError("Address", "Address cannot exceed 200 characters");

            if (result.IsValid)
                _logger.Information("Student validated successfully: " + student.Name);
            else
                _logger.Warning("Student validation failed: " + result.GetErrorMessage());

            return result;
        }

        // Validate Driver with its associated User
        public ValidationResult ValidateDriver(Driver driver, User user)
        {
            _logger.Information("Starting driver validation for: " + driver.Name);

            var result = new ValidationResult();

            // Validate email from User object
            if (!isValidEmail(user.Email))
                result.AddError("Email", "Invalid email format");

            // Validate phone
            if (!isValidPhoneNumber(driver.PhoneNumber))
                result.AddError("PhoneNumber", "Phone number must be 11 digits");

            // Validate license
            if (!isValidLicenseNumber(driver.LicenseNumber))
                result.AddError("LicenseNumber", "Valid license number is required");

            // Validate age
            if (!isValidDriverAge(driver.Age))
                result.AddError("Age", "Driver age must be between 21 and 60");

            // Validate name
            if (string.IsNullOrWhiteSpace(driver.Name))
                result.AddError("Name", "Driver name is required");

            // Validate address
            if (!string.IsNullOrWhiteSpace(driver.Address) && driver.Address.Length > 200)
                result.AddError("Address", "Address cannot exceed 200 characters");

            if (result.IsValid)
                _logger.Information("Driver validated successfully: " + driver.Name);
            else
                _logger.Warning("Driver validation failed: " + result.GetErrorMessage());

            return result;
        }

        // Validate Admin with its associated User
        public ValidationResult ValidateAdmin(Admin admin, User user)
        {
            var result = new ValidationResult();

            // Validate email from User object
            if (!isValidEmail(user.Email))
                result.AddError("Email", "Invalid email format");

            // Validate admin name
            if (string.IsNullOrWhiteSpace(admin.Name))
                result.AddError("Name", "Admin name is required");

            // Validate password from User object
            if (string.IsNullOrWhiteSpace(user.Password))
                result.AddError("Password", "Password is required");
            else if (user.Password.Length < 6)
                result.AddError("Password", "Password must be at least 6 characters");

            // Validate designation (optional)
            if (string.IsNullOrWhiteSpace(admin.Designation))
                admin.Designation = "Administrator";

            return result;
        }

        // Bus validation (no User needed)
        public ValidationResult ValidateBus(Bus bus)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(bus.BusNumber))
                result.AddError("BusNumber", "Bus number is required");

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

        // Route merge validation
        public ValidationResult ValidateRouteMerge(BusRoute route1, BusRoute route2)
        {
            var result = new ValidationResult();

            if (route1 == null)
                result.AddError("Route1", "First route is null");

            if (route2 == null)
                result.AddError("Route2", "Second route is null");

            if (route1 != null && route2 != null)
            {
                if (route1.RouteId == route2.RouteId)
                    result.AddError("SameRoute", "Cannot merge a route with itself");

                if (route1.Shift != route2.Shift)
                    result.AddError("Shift", "Cannot merge routes with different shifts");
            }

            return result;
        }
    }

    // Validation Result Class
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
    }
}