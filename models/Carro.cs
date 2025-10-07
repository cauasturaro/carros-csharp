using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarrosCSharp.Models
{
    [Table("Carros")]
    public class Carros
    {
        [key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLenght(15)]
        public string Marca { get; set; }

        [Required]
        [MaxLenght(20)]
        public string Modelo { get; set; }

        [Required]
        [Range(1886, 2026)]
        public int Ano { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Preco
        {
            get => preco;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Preco", "Preço não pode ser negativo.");
                preco = value;
            }
        }

        public Carros(string marca, string modelo, int ano, decimal preco)
        {
            Marca = marca;
            Modelo = modelo;
            Ano = ano;
            Preco = preco;
        }

        public Carros() { }

    }
}

