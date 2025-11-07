using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveyApp.Data;
using SurveyApp.Models;
using SurveyApp.DTOs; // <-- WAŻNE: Dodaj using DTOs
using System.Collections.Generic; // Dla List<>
using System.Linq; // Dla LINQ (Select, Where, etc.)
using System.Threading.Tasks; // Dla async/await

namespace SurveyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SurveyController : ControllerBase
    {
        private readonly SurveyDbContext _context;

        public SurveyController(SurveyDbContext context)
        {
            _context = context;
        }

        // GET: api/survey
        // Zwraca lekką listę ankiet (SurveyListDto)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SurveyListDto>>> GetSurveys()
        {
            return await _context.Surveys
                .AsNoTracking() // Dobre dla wydajności przy odczycie
                .Select(s => new SurveyListDto
{
                    Id = s.Id,
                    Title = s.Title,
                    // Mapujemy zagnieżdżone Pages na PageDto
                    Pages = s.Pages.Select(p => new PageDto
                    {
                        Id = p.Id,
                        Title = p.Title,
                        // PageDto również zawiera pytania, więc mapujemy i je
                        Questions = p.Questions.Select(q => new QuestionDto
                        {
                            Id = q.Id,
                            Text = q.Text,
                            Type = q.Type
                        }).ToList()
                    }).ToList() // .ToList() jest ważne dla EF Core
                })
                .ToListAsync();
        }

        // GET: api/survey/{id}
        // Zwraca pełne DTO, a nie Encję (SurveyDetailDto)
        [HttpGet("{id}")]
        public async Task<ActionResult<SurveyDetailDto>> GetSurvey(int id)
        {
            var surveyDto = await _context.Surveys
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new SurveyDetailDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Pages = s.Pages.Select(p => new PageDto
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Questions = p.Questions.Select(q => new QuestionDto
                        {
                            Id = q.Id,
                            Text = q.Text,
                            Type = q.Type
                        }).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (surveyDto == null)
                return NotFound();

            return surveyDto;
        }

        // POST: api/survey
        // Przyjmuje DTO do tworzenia (CreateSurveyDto)
        [HttpPost]
        public async Task<ActionResult<SurveyDetailDto>> CreateSurvey(CreateSurveyDto surveyDto)
        {
            // Mapowanie z DTO na Encje
            var survey = new Survey
            {
                Title = surveyDto.Title,
                Pages = surveyDto.Pages.Select(pDto => new Page
                {
                    Title = pDto.Title,
                    Questions = pDto.Questions.Select(qDto => new Question
                    {
                        Text = qDto.Text,
                        Type = qDto.Type
                    }).ToList()
                }).ToList()
            };

            _context.Surveys.Add(survey);
            await _context.SaveChangesAsync();

            // Zmapuj nowo utworzoną ankietę (z ID) z powrotem na DTO, aby ją zwrócić
            var resultDto = new SurveyDetailDto
            {
                Id = survey.Id,
                Title = survey.Title,
                Pages = survey.Pages.Select(p => new PageDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Questions = p.Questions.Select(q => new QuestionDto
                    {
                        Id = q.Id,
                        Text = q.Text,
                        Type = q.Type
                    }).ToList()
                }).ToList()
            };
            
            return CreatedAtAction(nameof(GetSurvey), new { id = survey.Id }, resultDto);
        }

        // POST: api/survey/{id}/answers
        // Przyjmuje listę DTOs odpowiedzi (SubmitAnswerDto)
        [HttpPost("{id}/answers")]
        public async Task<IActionResult> SubmitAnswers(int id, List<SubmitAnswerDto> answersDto)
        {
            var surveyExists = await _context.Surveys.AnyAsync(s => s.Id == id);
            if (!surveyExists)
            {
                return NotFound("Ankieta nie istnieje.");
            }
            
            var answers = answersDto.Select(dto => new Answer
            {
                QuestionId = dto.QuestionId,
                Value = dto.Value
            }).ToList();

            _context.Answers.AddRange(answers);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // GET: api/survey/{id}/results
        // Zwraca DTO wyników (ResultDto)
        [HttpGet("{id}/results")]
        public async Task<ActionResult<IEnumerable<ResultDto>>> GetResults(int id)
        {
            var answers = await _context.Answers 
                .AsNoTracking()
                .Include(a => a.Question)
                    .ThenInclude(q => q.Page) 
                .Where(a => a.Question.Page.SurveyId == id)
                .Select(a => new ResultDto
                {
                    AnswerId = a.Id,
                    Value = a.Value,
                    QuestionId = a.QuestionId,
                    QuestionText = a.Question.Text,
                    QuestionType = a.Question.Type,
                    PageId = a.Question.PageId,
                    PageTitle = a.Question.Page.Title
                })
                .ToListAsync();

            return answers;
        }
    }
}