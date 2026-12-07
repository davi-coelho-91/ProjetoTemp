# Roteiro — BookShelf Mobile

Equipe da adaptação: **Davi Leite Coelho — CB303142X** e **Matheus Penteado de Barros**.

Projeto original: Matheus Correia de França e Davi Leite Coelho.
CBTPRDM – ADS 671 · IFSP Campus Cubatão · Professor Wellington Tuler Moraes

## Apresentação

| Etapa | Explicação e ação |
| --- | --- |
| Introdução | Apresentar BookShelf, a dupla e o objetivo de organizar livros no aparelho |
| Arquitetura | Views XAML, ViewModels, serviços por DI, sqlite-net-pcl; não há servidor |
| Cadastro | Exibir os quatro campos exigidos; validar obrigatórios, e-mail e ISBN |
| Biblioteca | Listar os registros, mostrar cards e dashboard com livros/autores |
| Pesquisa | Pesquisar por título, autor e ISBN; alternar A–Z/Z–A |
| Edição | Alterar o título e conferir o resultado na lista |
| Persistência | Fechar e reabrir o app; registros continuam no banco real |
| Exclusão | Cancelar uma confirmação e depois confirmar a remoção |
| Layout | Alternar tema claro/escuro e mostrar a navegação inferior |
| Créditos | Mostrar nomes, prontuários, disciplina, professor e IFSP dentro do app |
| Localização | Tocar em Minha localização; explicar permissão, GPS, coordenadas e precisão |
| Encerramento | Mostrar testes e a matriz de atendimento ao PDF |

## Observações para a demonstração

- Inicie o emulador ou conecte um celular antes de executar `Start-BookShelf.ps1 -Install`.
- O app não possui livros pré-carregados. Cadastre exemplos pelo formulário.
- No emulador, forneça uma coordenada em Extended Controls → Location, ou `adb emu geo fix LONGITUDE LATITUDE`. Informe expressamente que é uma entrada de teste do dispositivo virtual.
- Em celular real, ative a localização, autorize o uso em primeiro plano e, se necessário, vá para uma área aberta. A aquisição tem timeout e pode ser cancelada.
- As coordenadas nunca são fixas no código da aplicação. As únicas coordenadas de teste estão no script de automação.
- O PDF não exige mapa; as coordenadas atendem ao exemplo apresentado.
