using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using System.Text.Json;

namespace StudentManagement.Controllers
{
    public class StudentsController : Controller
    {
        private readonly string _filePath;

        public StudentsController()
        {
            var dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, "students.json");

            if (!System.IO.File.Exists(_filePath))
                System.IO.File.WriteAllText(_filePath, "[]");
        }

        private List<Student> ReadFromFile()
        {
            try
            {
                var json = System.IO.File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Student>();

                return JsonSerializer.Deserialize<List<Student>>(json)
                       ?? new List<Student>();
            }
            catch
            {
                return new List<Student>();
            }
        }

        private void WriteToFile(List<Student> students)
        {
            var json = JsonSerializer.Serialize(students,
                new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, json);
        }

        // ================= READ =================

        public IActionResult Index()
        {
            var students = ReadFromFile();
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = ReadFromFile().FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // ================= CREATE =================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentForCreating model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var students = ReadFromFile();

            var newStudent = new Student
            {
                Id = students.Any() ? students.Max(s => s.Id) + 1 : 1,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Age = model.Age,
                Email = model.Email
            };

            students.Add(newStudent);
            WriteToFile(students);

            TempData["Success"] = $"{newStudent.FirstName} {newStudent.LastName} u shtua me sukses!";
            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT =================

        public IActionResult Edit(int id)
        {
            var student = ReadFromFile().FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();

            var model = new StudentForModification
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Age = student.Age,
                Email = student.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(StudentForModification model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var students = ReadFromFile();
            var student = students.FirstOrDefault(s => s.Id == model.Id);

            if (student == null) return NotFound();

            student.FirstName = model.FirstName;
            student.LastName = model.LastName;
            student.Age = model.Age;
            student.Email = model.Email;

            WriteToFile(students);

            TempData["Success"] = $"{student.FirstName} {student.LastName} u përditësua me sukses!";
            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE =================

        public IActionResult Delete(int id)
        {
            var student = ReadFromFile().FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var students = ReadFromFile();
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student != null)
            {
                students.Remove(student);
                WriteToFile(students);
                TempData["Success"] = $"{student.FirstName} {student.LastName} u fshi me sukses!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
