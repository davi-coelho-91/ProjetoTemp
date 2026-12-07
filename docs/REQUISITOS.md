# Matriz de rastreabilidade — Prova Final CBTPRDM

Fonte: [CBTPRDM_PROVA_2.pdf](CBTPRDM_PROVA_2.pdf), página única, lida integralmente, inclusive o exemplo visual de coordenadas. O documento não define pesos numéricos por item. Ele estabelece que a nota máxima depende de um botão que exiba a localização atual do aparelho. A atribuição da nota cabe ao professor.

| Requisito do PDF | Implementação | Demonstração |
| --- | --- | --- |
| Aplicação .NET MAUI | `src/BookShelf.App`, XAML e C#, alvo Android | APK instalado e telas nativas, sem WebView |
| Nome do livro | `Book.Title`; formulário `BookTitle` | Cadastrar e editar no app |
| Nome do autor | `Book.Author`; formulário `BookAuthor` | Mostrar no card e no formulário |
| E-mail do autor | `Book.AuthorEmail`; formulário `BookEmail` | Cadastro e rejeição de e-mail inválido |
| ISBN | `Book.Isbn`; formulário `BookIsbn` | ISBN-10/13 com verificação matemática |
| Criar cadastros | `BookFormViewModel.SaveCommand` → `BookRepository.SaveAsync` | Salvar e conferir na biblioteca |
| Editar cadastros | Rota `edit-book`, consulta por Id e atualização SQLite | Alterar título mantendo o Id |
| Excluir cadastros | `LibraryViewModel.DeleteCommand` → DELETE SQLite | Cancelar e confirmar exclusão |
| Listar todos os cadastros | CollectionView ligada a ObservableCollection | Biblioteca recarrega ao aparecer e ao atualizar |
| Salvar em SQLite | `sqlite-net-pcl`, arquivo `bookshelf.db3`, tabela `Books` | Encerrar/reabrir o processo; ler cópia do banco real |
| Layout considerado na avaliação | Identidade editorial, verde/creme/grafite, cards e dashboard | Capturas nos temas claro e escuro |
| Identificar dupla dentro do aplicativo | `CreditsPage.xaml` | Davi Leite Coelho — CB303142X; Matheus Penteado de Barros — prontuário a informar |
| Botão para localização atual, condição de nota máxima | Botão `Minha localização`, `DeviceLocationService`, `Geolocation.Default.GetLocationAsync` | Latitude, longitude, precisão quando disponível; permissão nativa Android |

## Requisitos adicionais do pedido

| Requisito | Implementação |
| --- | --- |
| MVVM | `CommunityToolkit.Mvvm`, propriedades observáveis e comandos gerados |
| DI | Serviços, páginas e ViewModels registrados em `MauiProgram.cs` |
| Assíncrono | `SQLiteAsyncConnection`, comandos Task, solicitação de localização cancelável |
| Pesquisa | Título, autor ou ISBN; ignora diferenças de caixa/acentos; ISBN aceita espaços/hífens |
| Ordenação | Alfabética A–Z e Z–A usando a cultura corrente |
| Campos obrigatórios | Validação no formulário e novamente no repositório |
| Validação ISBN | Dígitos verificadores de ISBN-10, incluindo X, e ISBN-13 com prefixos 978/979 |
| Exclusão com confirmação | Alerta nativo com Excluir e Cancelar; padrão de não exclusão sem confirmação |
| Feedback | Erros por campo, indicadores de atividade, mensagens e alertas de sucesso |
| Dashboard | Total de livros e de nomes de autores distintos calculados a partir do SQLite |
| Estados vazios | Mensagem para biblioteca vazia e pesquisas sem resultado |
| Tema claro/escuro | AppThemeBinding; opção Seguir sistema/Claro/Escuro nos créditos, salva nas preferências |
| Permissões | Manifest com coarse/fine location, checagem e solicitação WhenInUse |
| GPS/exceções | Permissão negada, GPS desativado, recurso indisponível, timeout e cancelamento |
| Privacidade | Sem autenticação, servidores ou APIs externas; coordenadas não persistidas/enviadas |
| Documentação e demonstração | README, roteiro, imagens, relatório e dois MP4 |

## Escopo e decisões

- O app inicia sem livros. A automação cadastra exemplos pelo formulário real para demonstrar o CRUD; não existe seed de livros.
- E-mails `example.com` usados nas evidências são dados de teste declarados, não contatos verificados dos autores.
- O modelo permite exemplares com o mesmo ISBN e autores com nomes iguais. O dashboard conta nomes de autores distintos, sem criar uma entidade adicional não solicitada.
- SQLite é local ao aplicativo. Desinstalar/limpar os dados do app remove a biblioteca; reiniciar o processo e atualizar o APK com `adb install -r` preservam os dados.
- O exemplo visual do PDF usa coordenadas; por isso o aplicativo exibe coordenadas e precisão, sem depender de mapas ou chaves externas.
- A localização capturada no emulador usa coordenadas de teste explicitamente informadas ao Android virtual. A aplicação consulta o serviço nativo, e a própria tela identifica o ambiente emulado. Medição física de GPS deve ser validada em um aparelho real.
