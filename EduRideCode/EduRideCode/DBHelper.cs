using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Services
{
    public class DatabaseService
    {
        private readonly EduRideDbContext _context;  // ← Uses DbContext
        private readonly IAppLogger _logger;

        public DatabaseService(EduRideDbContext context, IAppLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        // Example: Get all students
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        // Example: Get student by ID
        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        // Example: Add student
        public async Task<Student> AddStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }
    }
}