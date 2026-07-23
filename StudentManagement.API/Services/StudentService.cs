using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Entities;
using StudentManagement.Core.Exceptions;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.API.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
    {
        var studentRepository = _unitOfWork.Repository<Student>();
        var students = await studentRepository.GetAllAsync();

        return students.Select(s => new StudentDto(
            s.Id,
            s.Name,
            s.Email,
            s.Age,
            s.Course,
            s.CreatedDate
        ));
    }

    public async Task<StudentDto> GetStudentByIdAsync(Guid id)
    {
        var studentRepository = _unitOfWork.Repository<Student>();
        var student = await studentRepository.GetByIdAsync(id);

        if (student == null)
        {
            throw new NotFoundException($"Student with ID {id} was not found");
        }

        return new StudentDto(
            student.Id,
            student.Name,
            student.Email,
            student.Age,
            student.Course,
            student.CreatedDate
        );
    }

    public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
    {
        var studentRepository = _unitOfWork.Repository<Student>();

        // Check if student email is already in use
        var existingStudent = await studentRepository.FindAsync(s => s.Email == createStudentDto.Email);
        if (existingStudent != null)
        {
            throw new BadRequestException($"Student with email {createStudentDto.Email} already exists");
        }

        var student = new Student
        {
            Name = createStudentDto.Name,
            Email = createStudentDto.Email,
            Age = createStudentDto.Age,
            Course = createStudentDto.Course
        };

        await studentRepository.AddAsync(student);
        await _unitOfWork.CompleteAsync();

        return new StudentDto(
            student.Id,
            student.Name,
            student.Email,
            student.Age,
            student.Course,
            student.CreatedDate
        );
    }

    public async Task<StudentDto> UpdateStudentAsync(Guid id, UpdateStudentDto updateStudentDto)
    {
        var studentRepository = _unitOfWork.Repository<Student>();
        var student = await studentRepository.GetByIdAsync(id);

        if (student == null)
        {
            throw new NotFoundException($"Student with ID {id} was not found");
        }

        // Check if email belongs to another student
        var existingStudentByEmail = await studentRepository.FindAsync(s => s.Email == updateStudentDto.Email && s.Id != id);
        if (existingStudentByEmail != null)
        {
            throw new BadRequestException($"Student with email {updateStudentDto.Email} already exists");
        }

        student.Name = updateStudentDto.Name;
        student.Email = updateStudentDto.Email;
        student.Age = updateStudentDto.Age;
        student.Course = updateStudentDto.Course;

        studentRepository.Update(student);
        await _unitOfWork.CompleteAsync();

        return new StudentDto(
            student.Id,
            student.Name,
            student.Email,
            student.Age,
            student.Course,
            student.CreatedDate
        );
    }

    public async Task DeleteStudentAsync(Guid id)
    {
        var studentRepository = _unitOfWork.Repository<Student>();
        var student = await studentRepository.GetByIdAsync(id);

        if (student == null)
        {
            throw new NotFoundException($"Student with ID {id} was not found");
        }

        studentRepository.Delete(student);
        await _unitOfWork.CompleteAsync();
    }
}
