using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace facebook.models
{
    public class Post
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "user-simulado-1"; // ID do usuário
    public string Texto { get; set; } = string.Empty;
    public DateTime DataPublicacao { get; set; } = DateTime.Now;
    // Lista de URLs públicas para as imagens salvas.
    public List<string> UrlImagens { get; set; } = new List<string>(); 
    }
}