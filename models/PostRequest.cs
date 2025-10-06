using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace facebook.models
{
    using Microsoft.AspNetCore.Http; // Importante para IFormFile
using System.Collections.Generic; // Importante para List<T>
    public class PostRequest
    {
        public string Texto { get; set; } = string.Empty;

        // IFormFile é a representação do arquivo enviado via HTTP (multipart/form-data)
        // Usamos List<IFormFile> para permitir múltiplas imagens (como no Facebook)
        public List<IFormFile> Imagens { get; set; } = new List<IFormFile>();
    }
}