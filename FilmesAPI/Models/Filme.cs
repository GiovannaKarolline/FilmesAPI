using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace FilmesAPI.Models
{
    public class Filme
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "O título do filme precisa ser preenchido.")]
        [MaxLength(50, ErrorMessage = "O título pode ter até 50 caracteres.")]
        public string Titulo {  get; set; }

        [Required(ErrorMessage = "O gênero do filme precisa ser preenchido.")]
        [MaxLength(50, ErrorMessage = "O gênero precisa ter entre 1 e 50 caracteres.")]
        public string Genero { get; set; }

        [Required(ErrorMessage = "A duração do filme precisa ser preenchida.")]
        [Range(70, 600, ErrorMessage = "Filmes podem ter a duração mínima de 70 minutos ou até 600 minutos.")]
        public int Duracao { get; set; }
    }
}