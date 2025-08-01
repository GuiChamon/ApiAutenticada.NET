using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DotNetApiSwaggerAuth.Models
{
    public class Usuario
    {
        [Key]
        [JsonIgnore]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}