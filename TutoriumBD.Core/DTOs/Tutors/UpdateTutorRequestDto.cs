using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.DTOs.Tutors
{
    public class UpdateTutorRequestDto : CreateTutorRequestDto
    {
        public int Id { get; set; }
    }
}
