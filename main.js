async function fazerUpload() {
    const textoInput = document.getElementById('Texto');
    const imagensInput = document.getElementById('Imagens');
    
    // 1. Cria um objeto FormData vazio
    const formData = new FormData();

    // 2. Adiciona o campo de texto (simples string)
    // O primeiro argumento ("Texto") corresponde à propriedade no modelo C#
    formData.append("Texto", textoInput.value); 

    // 3. Adiciona os arquivos
    // O método append é chamado para CADA arquivo.
    // O primeiro argumento ("Imagens") corresponde à List<IFormFile> no modelo C#
    for (const file of imagensInput.files) {
        formData.append("Imagens", file); 
    }

    try {
        const response = await fetch("https://sua-api.com/api/posts", {
            method: 'POST',
            // CRUCIAL: Ao usar FormData, o browser GERALMENTE define o Content-Type 
            // como multipart/form-data automaticamente. Não o defina manualmente aqui!
            body: formData 
        });

        if (response.ok) {
            alert("Post criado com sucesso!");
        } else {
            const error = await response.json();
            alert(`Erro: ${error.Erro}`);
        }
    } catch (error) {
        console.error('Erro de rede:', error);
    }
}