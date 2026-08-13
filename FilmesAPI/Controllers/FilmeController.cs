using AutoMapper;
using FilmesAPI.Data;
using FilmesAPI.Data.DTOs;
using FilmesAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FilmesAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilmeController : ControllerBase
    {
        private FilmeContext _context;
        private FilmeContext _mapper;

        public FilmeController(FilmeContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IEnumerable<Filme> GetFilmes([FromQuery] int skip = 0, [FromQuery] int take = 50)
        {
            return _context.Filme.Skip(skip).Take(take);
        }

        [HttpGet("{id}")]
        public IActionResult GetFilmeById(int id)
        {
            var filme = _context.Filme.FirstOrDefault(item => item.Id == id);

            if (filme is not null)
            {
                return Ok(filme);
            }

            return NotFound();
        }

        [HttpPost]
        public IActionResult PostFilme([FromBody] CreateFilmeDTO filmeDTO)
        {
            Filme filme = _mapper.Map<Filme>(filmeDTO);
            _context.Filme.Add(filme);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetFilmeById), new { id = filme.Id }, filme);
        }

        [HttpPut("{id}")]
        public IActionResult PutFilme(int id, [FromBody] UpdateFilmeDTO filmeDTO)
        {
            var filme = _context.Filme.FirstOrDefault(filme => filme.Id == id);
            if(filme == null)
            {
                return NotFound();
            }
            _mapper.Map(filmeDTO, filme);
            _context.SaveChanges();
            return NoContent();
        }

    }
}
