using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using facebook.models;
using Microsoft.AspNetCore.Mvc;

namespace facebook.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        // Simulação de "Banco de Dados" em memória
        private static List<Post> _posts = new List<Post>();

        // Injeção de IWebHostEnvironment para acessar o caminho físico (wwwroot)
        private readonly IWebHostEnvironment _env;

        public PostsController(IWebHostEnvironment env)
        {
            _env = env;
        }

        // Endpoint: POST api/posts
        // Recebe texto e arquivos via form-data
        [HttpPost]
        public async Task<IActionResult> CriarPostComImagens([FromForm] PostRequest request)
        {
            if (request.Imagens == null || !request.Imagens.Any())
            {
                return BadRequest("O post deve conter pelo menos uma imagem.");
            }

            var novoPost = new Post { Texto = request.Texto };
            var postId = novoPost.Id.ToString();
            var urlsImagensSalvas = new List<string>();

            // 1. Define a pasta de destino para as imagens do post (dentro do wwwroot)
            // Ex: wwwroot/Imagens/c9b0e12d-a4f6-4f4c-b1e9-158a176841e2
            var pastaImagens = Path.Combine(_env.WebRootPath, "Imagens", postId);
            Directory.CreateDirectory(pastaImagens); // Cria a pasta se não existir

            // 2. Processa cada imagem enviada
            foreach (var arquivo in request.Imagens)
            {
                // Gera um nome de arquivo único e seguro
                var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
                var nomeArquivoUnico = $"{Guid.NewGuid().ToString()}{extensao}";
                var caminhoFisicoCompleto = Path.Combine(pastaImagens, nomeArquivoUnico);

                // 3. Salva o arquivo no disco
                using (var stream = new FileStream(caminhoFisicoCompleto, FileMode.Create))
                {
                    await arquivo.CopyToAsync(stream);
                }

                // 4. Gera a URL pública da imagem
                // Ex: /Imagens/c9b0e12d-a4f6-4f4c-b1e9-158a176841e2/foto-unica.jpg
                var urlPublica = $"/Imagens/{postId}/{nomeArquivoUnico}";
                urlsImagensSalvas.Add(urlPublica);
            }

            // 5. Finaliza o Post e Salva
            novoPost.UrlImagens = urlsImagensSalvas;
            _posts.Add(novoPost); // Simula o salvamento no DB

            // Retorna o post criado
            return CreatedAtAction(nameof(GetPost), new { id = novoPost.Id }, novoPost);
        }

        // Endpoint: GET api/posts/{id}
        [HttpGet("{id}")]
        public IActionResult GetPost(Guid id)
        {
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }
    [HttpGet]
public IActionResult ListarPosts()
{
    // Simula a busca no banco e retorna a lista de posts
    return Ok(_posts.OrderByDescending(p => p.DataPublicacao));
}
    }
}