using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.DTOs.Tutors;
using TutoriumBD.Core.Entities;
using TutoriumBD.Core.Interfaces;
using TutoriumBD.Services.Interfaces;

namespace TutoriumBD.Services.Implementations
{
    public class TutorService : ITutorService
    {
        private readonly ITutorRepository _tutorRepository;
        private readonly IMapper _mapper;
        private readonly string _uploadPath = "wwwroot/uploads/tutors/";

        public TutorService(ITutorRepository tutorRepository, IMapper mapper)
        {
            _tutorRepository = tutorRepository;
            _mapper = mapper;
        }

        public async Task<TutorDto> CreateTutorAsync(CreateTutorRequestDto request)
        {
            try
            {
                var tutor = _mapper.Map<TutorProfile>(request);

                if (request.ProfilePicture != null)
                    tutor.ProfilePicturePath = await SaveFileAsync(request.ProfilePicture);

                if (request.NIDPicture != null)
                    tutor.NIDPicturePath = await SaveFileAsync(request.NIDPicture);
                if (request.UniversityIdCard != null)
                    tutor.UniversityIdCardPath = await SaveFileAsync(request.UniversityIdCard);

                await _tutorRepository.AddAsync(tutor);

                return _mapper.Map<TutorDto>(tutor);
            }
            catch (Exception e)
            {

                throw e;
            }

        }

        public async Task DeleteTutorAsync(int id)
        {
            var tutor = await _tutorRepository.GetByIdAsync(id);
            if (tutor == null) return;
            await _tutorRepository.DeleteAsync(tutor);
        }

        public async Task<IEnumerable<TutorDto>> GetAllTutorsAsync()
        {
            var tutors = await _tutorRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TutorDto>>(tutors);
        }

        public async Task<TutorDto?> GetTutorByIdAsync(int id)
        {
            var tutor = await _tutorRepository.GetByIdAsync(id);
            return tutor == null ? null : _mapper.Map<TutorDto>(tutor);
        }

        public async Task<IEnumerable<TutorDto>> SearchTutorsAsync(string? subject, string? location, string? university)
        {
            var tutors = await _tutorRepository.SearchAsync(subject, location, university);
            return _mapper.Map<IEnumerable<TutorDto>>(tutors);
        }

        public async Task<TutorDto> UpdateTutorAsync(UpdateTutorRequestDto request)
        {
            var tutor = await _tutorRepository.GetByIdAsync(request.Id);
            if (tutor == null) throw new KeyNotFoundException("Tutor not found.");

            _mapper.Map(request, tutor);

            if (request.ProfilePicture != null)
                tutor.ProfilePicturePath = await SaveFileAsync(request.ProfilePicture);

            if (request.NIDPicture != null)
                tutor.NIDPicturePath = await SaveFileAsync(request.NIDPicture);

            await _tutorRepository.UpdateAsync(tutor);

            return _mapper.Map<TutorDto>(tutor);
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(_uploadPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/tutors/{fileName}";
        }
    }
}
