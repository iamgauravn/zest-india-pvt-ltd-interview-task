using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagement.Core.DTOs;

namespace StudentManagement.Core.Interfaces;

public interface IStudentService
{
    Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
    Task<StudentDto> GetStudentByIdAsync(Guid id);
    Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto);
    Task<StudentDto> UpdateStudentAsync(Guid id, UpdateStudentDto updateStudentDto);
    Task DeleteStudentAsync(Guid id);
}
