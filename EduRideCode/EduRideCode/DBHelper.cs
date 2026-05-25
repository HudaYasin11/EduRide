using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq;

namespace EduRideCode
{
    public class DBHelper
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;

        public DBHelper(EduRideDbContext context, IAppLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<T> GetByIdAsync<T>(int id) where T : class
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<List<T>> GetAllAsync<T>() where T : class
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<List<T>> FindAsync<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            return await _context.Set<T>().Where(predicate).ToListAsync();
        }

        public async Task<T> AddAsync<T>(T entity) where T : class
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync<T>(T entity) where T : class
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await GetAllAsync<Student>();
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            return await AddAsync(student);
        }

        // ==========================================
        // NEW METHODS FOR NOTIFICATION SERVICE
        // ==========================================

        // Get student with User included (for Email access)
        public async Task<Student> GetStudentWithUserAsync(int id)
        {
            return await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        // Get all students with User included
        public async Task<List<Student>> GetAllStudentsWithUserAsync()
        {
            return await _context.Students
                .Include(s => s.User)
                .ToListAsync();
        }

        // Get driver with User included
        public async Task<Driver> GetDriverWithUserAsync(int id)
        {
            return await _context.Drivers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.DriverId == id);
        }

        // Get all drivers with User included
        public async Task<List<Driver>> GetAllDriversWithUserAsync()
        {
            return await _context.Drivers
                .Include(d => d.User)
                .ToListAsync();
        }

        // Generic method to get entity with User (works for Student, Driver, Admin)
        public async Task<T> GetByIdWithUserAsync<T>(int id) where T : class
        {
            if (typeof(T) == typeof(Student))
            {
                return await _context.Students
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.StudentId == id) as T;
            }
            else if (typeof(T) == typeof(Driver))
            {
                return await _context.Drivers
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.DriverId == id) as T;
            }
            else if (typeof(T) == typeof(Admin))
            {
                return await _context.Admins
                    .Include(a => a.User)
                    .FirstOrDefaultAsync(a => a.AdminId == id) as T;
            }
            else
            {
                return await GetByIdAsync<T>(id);
            }
        }

        // Generic method to get all entities with User
        public async Task<List<T>> GetAllWithUserAsync<T>() where T : class
        {
            if (typeof(T) == typeof(Student))
            {
                return await _context.Students
                    .Include(s => s.User)
                    .ToListAsync() as List<T>;
            }
            else if (typeof(T) == typeof(Driver))
            {
                return await _context.Drivers
                    .Include(d => d.User)
                    .ToListAsync() as List<T>;
            }
            else if (typeof(T) == typeof(Admin))
            {
                return await _context.Admins
                    .Include(a => a.User)
                    .ToListAsync() as List<T>;
            }
            else
            {
                return await GetAllAsync<T>();
            }
        }

        // Delete method
        public async Task<bool> DeleteAsync<T>(int id) where T : class
        {
            var entity = await GetByIdAsync<T>(id);
            if (entity == null)
            {
                return false;
            }
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}