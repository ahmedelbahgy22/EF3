using EF3.Data;
using EF3.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EF3
{

    

    public class Program
    {
      

        public static async Task<bool> ExistsAsync<T>(
            DbSet<T> dbSet,
            Expression<Func<T, bool>> predicate)
            where T : class
        {
            return await dbSet.AnyAsync(predicate);
        }

        public static async Task<T?> GetByIdAsync<T>(
            DbSet<T> dbSet,
            params object[] ids)
            where T : class
        {
            return await dbSet.FindAsync(ids);
        }

      

        public static async Task<int> AddInstructor(
            OlpDbContext olpDbContext,
            Instructor instructor)
        {
            await olpDbContext.Instructors.AddAsync(instructor);
            await olpDbContext.SaveChangesAsync();

            Console.WriteLine(
                $"Instructor added successfully. ID: {instructor.Id}");

            return instructor.Id;
        }

        public static async Task<int> AddCourse(
            OlpDbContext olpDbContext,
            int instructorId,
            int categoryId)
        {
            bool instructorExists = await ExistsAsync(
                olpDbContext.Instructors,
                i => i.Id == instructorId);

            bool categoryExists = await ExistsAsync(
                olpDbContext.Categories,
                c => c.Id == categoryId);

            if (!instructorExists || !categoryExists)
            {
                Console.WriteLine("Instructor or Category does not exist.");
                return 0;
            }

            var course = new Course
            {
                Title = "ASP.NET Core Fundamentals",
                Description = "Learn ASP.NET Core",
                Price = 500,
                Level = CourseLevel.Beginner,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            await olpDbContext.Courses.AddAsync(course);
            await olpDbContext.SaveChangesAsync();

            Console.WriteLine($"Course added successfully. ID: {course.Id}");

            return course.Id;
        }

        public static async Task<List<int>> AddStudents(
            OlpDbContext olpDbContext)
        {
            var students = new List<Student>
            {
                new Student
                {
                    FullName = "Ahmed Mohamed",
                    Email = "ahmed@gmail.com",
                    DateOfBirth = new DateTime(2004, 5, 10)
                },
                new Student
                {
                    FullName = "Omar Ali",
                    Email = "omar@gmail.com",
                    DateOfBirth = new DateTime(2003, 8, 15)
                },
                new Student
                {
                    FullName = "Mariam Hassan",
                    Email = "mariam@gmail.com",
                    DateOfBirth = new DateTime(2004, 2, 20)
                }
            };

            await olpDbContext.Students.AddRangeAsync(students);
            await olpDbContext.SaveChangesAsync();

            foreach (var student in students)
            {
                Console.WriteLine(
                    $"Student added: {student.FullName}, ID: {student.Id}");
            }

            return students.Select(s => s.Id).ToList();
        }

        public static async Task EnrollStudent(
            OlpDbContext olpDbContext,
            int studentId,
            int courseId)
        {
            bool studentExists = await ExistsAsync(
                olpDbContext.Students,
                s => s.Id == studentId);

            if (!studentExists)
            {
                Console.WriteLine("Student does not exist.");
                return;
            }

            var course = await GetByIdAsync(
                olpDbContext.Courses,
                courseId);

            if (course == null)
            {
                Console.WriteLine("Course does not exist.");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine("Cannot enroll in an unpublished course.");
                return;
            }

            bool alreadyEnrolled = await ExistsAsync(
                olpDbContext.Enrollments,
                e => e.StudentId == studentId &&
                     e.CourseId == courseId);

            if (alreadyEnrolled)
            {
                Console.WriteLine("Student is already enrolled in this course.");
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                ProgressPercentage = 0,
                Status = EnrollmentStatus.Active,
                FinalGrade = null
            };

            await olpDbContext.Enrollments.AddAsync(enrollment);
            await olpDbContext.SaveChangesAsync();

            Console.WriteLine("Student enrolled successfully.");
        }

        

        public static async Task FindCourse(
            OlpDbContext olpDbContext,
            int courseId)
        {
            var course = await GetByIdAsync(
                olpDbContext.Courses,
                courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            Console.WriteLine($"Course found: {course.Title}");

            var courseByTitle = await olpDbContext.Courses
                .FirstOrDefaultAsync(
                    c => c.Title == "ASP.NET Core Fundamentals");

            if (courseByTitle != null)
            {
                Console.WriteLine(
                    $"Course found by title: {courseByTitle.Title}");
            }
        }

        public static async Task FilterCourses(
         OlpDbContext olpDbContext,
         decimal minPrice,
         decimal maxPrice)
        {
            var courses = await olpDbContext.Courses
                .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                .ToListAsync();

            foreach (var course in courses)
            {
                Console.WriteLine($"{course.Title} | {course.Level} | {course.Price}");
            }
        }

        public static async Task PrintCategories(
            OlpDbContext olpDbContext,
            int categoryId)
        {
            bool categoryExists = await ExistsAsync(
                olpDbContext.Categories,
                c => c.Id == categoryId);

            if (!categoryExists)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            var subCategories = await olpDbContext.Categories
                .Where(c => c.ParentCategoryId == categoryId)
                .ToListAsync();

            Console.WriteLine("Subcategories:");

            foreach (var category in subCategories)
            {
                Console.WriteLine(category.Name);
            }

            var topLevelCategories = await olpDbContext.Categories
                .Where(c => c.ParentCategoryId == null)
                .ToListAsync();

            Console.WriteLine("Top Level Categories:");

            foreach (var category in topLevelCategories)
            {
                Console.WriteLine(category.Name);
            }
        }

        public static async Task PrintCourseRoster(
            OlpDbContext olpDbContext,
            int courseId)
        {
            bool courseExists = await ExistsAsync(
                olpDbContext.Courses,
                c => c.Id == courseId);

            if (!courseExists)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            var studentIds = await olpDbContext.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToListAsync();

            var students = await olpDbContext.Students
                .Where(s => studentIds.Contains(s.Id))
                .ToListAsync();

            Console.WriteLine($"Total Enrolled Students: {students.Count}");

            foreach (var student in students)
            {
                Console.WriteLine(student.FullName);
            }
        }

        

        public static async Task ChangeCoursePrice(
            OlpDbContext olpDbContext,
            int courseId,
            decimal newPrice)
        {
            if (newPrice < 0)
            {
                Console.WriteLine("Price cannot be negative.");
                return;
            }

            var course = await GetByIdAsync(
                olpDbContext.Courses,
                courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            course.Price = newPrice;

            await olpDbContext.SaveChangesAsync();

            Console.WriteLine("Course price updated successfully.");
        }

        public static async Task UpdateProgress(
            OlpDbContext olpDbContext,
            int studentId,
            int courseId,
            decimal progress)
        {
            if (progress < 0 || progress > 100)
            {
                Console.WriteLine("Progress must be between 0 and 100.");
                return;
            }

            var enrollment = await GetByIdAsync(
                olpDbContext.Enrollments,
                studentId,
                courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            enrollment.ProgressPercentage = progress;

            if (progress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }

            await olpDbContext.SaveChangesAsync();

            Console.WriteLine("Progress updated successfully.");
        }

        public static async Task PublishCourse(
            OlpDbContext olpDbContext,
            int courseId)
        {
            var course = await GetByIdAsync(
                olpDbContext.Courses,
                courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            if (course.IsPublished)
            {
                Console.WriteLine("Course is already published.");
                return;
            }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;

            await olpDbContext.SaveChangesAsync();

            Console.WriteLine("Course published successfully.");
        }

       

        public static async Task UnenrollStudent(
            OlpDbContext olpDbContext,
            int studentId,
            int courseId)
        {
            var enrollment = await GetByIdAsync(
                olpDbContext.Enrollments,
                studentId,
                courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            olpDbContext.Enrollments.Remove(enrollment);

            await olpDbContext.SaveChangesAsync();

            Console.WriteLine("Student unenrolled successfully.");
        }

        public static async Task TryDeleteCategory(
            OlpDbContext olpDbContext,
            int categoryId)
        {
            var category = await GetByIdAsync(
                olpDbContext.Categories,
                categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            olpDbContext.Categories.Remove(category);

            try
            {
                await olpDbContext.SaveChangesAsync();

                Console.WriteLine("Category deleted successfully.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(
                    "Cannot delete category because it has related records.");

                Console.WriteLine(ex.GetBaseException().Message);

                olpDbContext.Entry(category).State = EntityState.Unchanged;
            }
        }

        public static async Task SafeDeleteCategory(
            OlpDbContext olpDbContext,
            int categoryId)
        {
            var category = await GetByIdAsync(
                olpDbContext.Categories,
                categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            bool hasSubCategories = await ExistsAsync(
                olpDbContext.Categories,
                c => c.ParentCategoryId == categoryId);

            if (hasSubCategories)
            {
                Console.WriteLine(
                    "Cannot delete category because it has subcategories.");
                return;
            }

            bool hasCourses = await ExistsAsync(
                olpDbContext.Courses,
                c => c.CategoryId == categoryId);

            if (hasCourses)
            {
                Console.WriteLine(
                    "Cannot delete category because it has courses.");
                return;
            }

            olpDbContext.Categories.Remove(category);

            await olpDbContext.SaveChangesAsync();

            Console.WriteLine("Category deleted successfully.");
        }

        public static async Task DeleteCourse(
            OlpDbContext olpDbContext,
            int courseId)
        {
            var course = await GetByIdAsync(
                olpDbContext.Courses,
                courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            int enrollmentsBefore = await olpDbContext.Enrollments
                .CountAsync(e => e.CourseId == courseId);

            olpDbContext.Courses.Remove(course);

            await olpDbContext.SaveChangesAsync();

            int enrollmentsAfter = await olpDbContext.Enrollments
                .CountAsync(e => e.CourseId == courseId);

            Console.WriteLine("Course deleted successfully.");

            Console.WriteLine(
                $"Enrollments before deletion: {enrollmentsBefore}");

            Console.WriteLine(
                $"Enrollments after deletion: {enrollmentsAfter}");
        }

       

        static async Task Main(string[] args)
        {
            await using var olpDbContext = new OlpDbContext();

            // 1. Add Instructor

            var instructor = new Instructor
            {
                FullName = "Ahmed Elbahgy",
                Email = "ahmed@gmail.com",
                Bio = "Backend .NET Developer",
                JoinedAt = DateTime.Now
            };

            int instructorId = await AddInstructor(
                olpDbContext,
                instructor);

            // 2. Add Course
            // Category with ID 1 must already exist.

            int courseId = await AddCourse(
                olpDbContext,
                instructorId,
                1);

            // 3. Add Students

            var studentIds = await AddStudents(olpDbContext);

            if (courseId > 0 && studentIds.Count == 3)
            {
                // 4. Publish Course

                await PublishCourse(
                    olpDbContext,
                    courseId);

                // 5. Enroll Students

                await EnrollStudent(
                    olpDbContext,
                    studentIds[0],
                    courseId);

                await EnrollStudent(
                    olpDbContext,
                    studentIds[1],
                    courseId);

                // 6. Read Operations

                await FindCourse(
                    olpDbContext,
                    courseId);

                await FilterCourses(
                    olpDbContext,
                    100,
                    1000);

                await PrintCategories(
                    olpDbContext,
                    1);

                await PrintCourseRoster(
                    olpDbContext,
                    courseId);

                // 7. Update Operations

                await ChangeCoursePrice(
                    olpDbContext,
                    courseId,
                    750);

                await UpdateProgress(
                    olpDbContext,
                    studentIds[0],
                    courseId,
                    100);

                // 8. Delete Operations

                await UnenrollStudent(
                    olpDbContext,
                    studentIds[1],
                    courseId);

                await TryDeleteCategory(
                    olpDbContext,
                    1);

                await SafeDeleteCategory(
                    olpDbContext,
                    1);

                await DeleteCourse(
                    olpDbContext,
                    courseId);
            }
        }
    }

}
