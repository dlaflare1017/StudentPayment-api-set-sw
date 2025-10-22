using StudentPaymentApi.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentPaymentApi.Models;

namespace StudentPaymentApi.Services
{
    public class StudentService
    {
        private readonly DataContext _context;

        public StudentService(DataContext context)
        {
            _context = context;
        }

        public List<SpecialtyGroupViewModel> GetOverpaidStudentsGrouped()
        {
            return _context.Students
                .Include(s => s.Specialty)
                .Where(s => s.PaidAmount > s.Specialty.AnnualFee)
                .AsEnumerable()
                .GroupBy(s => new { s.SpecialtyCode, s.Specialty.SpecialtyName, s.Specialty.AnnualFee })
                .Select(g => new SpecialtyGroupViewModel
                {
                    SpecialtyCode = g.Key.SpecialtyCode,
                    SpecialtyName = g.Key.SpecialtyName,
                    Students = g.Select(s => new StudentPaymentViewModel
                    {
                        FullName = s.FullName,
                        AdmissionYear = s.AdmissionYear,
                        PaidAmount = s.PaidAmount,
                        AnnualFee = s.Specialty.AnnualFee,
                        Delta = s.PaidAmount - s.Specialty.AnnualFee
                    }).ToList()
                })
                .ToList();
        }

        public List<SpecialtyGroupViewModel> GetDebtorsGroupedBySpecialty()
        {
            return _context.Students
                .Include(s => s.Specialty)
                .Where(s => s.PaidAmount < s.Specialty.AnnualFee)
                .AsEnumerable()
                .GroupBy(s => new { s.SpecialtyCode, s.Specialty.SpecialtyName, s.Specialty.AnnualFee })
                .Select(g => new SpecialtyGroupViewModel
                {
                    SpecialtyCode = g.Key.SpecialtyCode,
                    SpecialtyName = g.Key.SpecialtyName,
                    Students = g.Select(s => new StudentPaymentViewModel
                    {
                        FullName = s.FullName,
                        AdmissionYear = s.AdmissionYear,
                        PaidAmount = s.PaidAmount,
                        AnnualFee = s.Specialty.AnnualFee,
                        Delta = s.PaidAmount - s.Specialty.AnnualFee
                    }).ToList()
                })
                .ToList();
        }

        public async Task<List<StudentViewModel>> GetAllStudentsAsync()
        {
            return await _context.Students
                .Select(s => new StudentViewModel
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    AdmissionYear = s.AdmissionYear,
                    SpecialtyCode = s.SpecialtyCode,
                    PaidAmount = s.PaidAmount
                })
                .ToListAsync();
        }

        public async Task<StudentViewModel?> GetStudentByIdAsync(int id)
        {
            return await _context.Students
                .Where(s => s.Id == id)
                .Select(s => new StudentViewModel
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    AdmissionYear = s.AdmissionYear,
                    SpecialtyCode = s.SpecialtyCode,
                    PaidAmount = s.PaidAmount
                })
                .FirstOrDefaultAsync();
        }

        public async Task<StudentViewModel> CreateStudentAsync(StudentViewModel model)
        {
            var entity = new Student
            {
                FullName = model.FullName,
                AdmissionYear = model.AdmissionYear,
                SpecialtyCode = model.SpecialtyCode,
                PaidAmount = model.PaidAmount
            };
            _context.Students.Add(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task<bool> UpdateStudentAsync(int id, StudentViewModel model)
        {
            var entity = await _context.Students.FindAsync(id);
            if (entity == null)
                return false;
            entity.FullName = model.FullName;
            entity.AdmissionYear = model.AdmissionYear;
            entity.SpecialtyCode = model.SpecialtyCode;
            entity.PaidAmount = model.PaidAmount;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var entity = await _context.Students.FindAsync(id);
            if (entity == null)
                return false;
            _context.Students.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
