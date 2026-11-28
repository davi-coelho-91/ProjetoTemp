# Relatório de validação — BookShelf Mobile

Data: **28/11/2026**, fuso America/Sao_Paulo.

## Resultados

| Verificação | Resultado comprovado |
| --- | --- |
| Ambiente inicial | Windows, .NET SDK 8.0.427, sem workloads MAUI e sem Android SDK/JDK configurados |
| Workload local | `maui-android` instalado com sucesso para SDK 8 |
| Restore do app | Aprovado localmente |
| Build do Core | Aprovado localmente, sem erros |
| Build do APK Android | Aprovado no GitHub Actions com JDK 17 e Android SDK API 34 |
| Testes Core | **23 executados, 23 aprovados**, com arquivos SQLite reais |
| Percurso nativo no Android | **13 grupos funcionais aprovados**: CRUD, reinício, pesquisa, ordenação, créditos, tema e localização |
| Script PowerShell | Sintaxe verificada com o parser do PowerShell |

Execução dos testes e build: [Actions 46164483387](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/runs/46164483387), commit `71f6dc3924359694a188cb4875d01af4fc681af5`.

Essa execução concluiu todas as verificações do APK e registrou o relatório Android. O passo foi marcado como falha pela ausência de FFmpeg na etapa final de união dos vídeos; o workflow foi corrigido para instalar a dependência. A primeira execução também concluiu o percurso nativo: [job Android aprovado](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/runs/46164295260/job/141038292534).

## O que os testes verificam

- ISBN-10 com dígito numérico ou X, ISBN-13, hífens/espaços, prefixos e dígitos incorretos.
- Campos obrigatórios e e-mails válidos/inválidos.
- Criação, consulta, alteração e exclusão no SQLite real.
- Persistência após fechar uma conexão e abrir outra para o mesmo arquivo.
- Rejeição de dados inválidos e normalização antes de gravar.
- Pesquisa por título, autor ou ISBN, acentos e ordenação.
- Dashboard calculado a partir dos registros.
- Cancelamento da confirmação mantém o livro; confirmação permite excluir.
- Formulário exibe validação, cadastra e edita registros reais.
- ViewModel de localização apresenta sucesso, precisão e mensagens coerentes para permissão, GPS, indisponibilidade, timeout e cancelamento.

Nos testes de ViewModel, apenas os diálogos, navegação e a fronteira nativa de GPS são substituídos por adaptadores de teste. O repositório é sempre SQLite real, e o app registra implementações nativas em DI.

## Limites do ambiente

- A política de Controle de Aplicativo do Windows local bloqueia o carregamento das DLLs recém-compiladas no runner de testes. O comando local não conseguiu descobrir/executar testes; esse resultado não foi contado como aprovação. Os 23 testes foram efetivamente executados em Linux no GitHub Actions.
- O Android SDK e um emulador não estavam configurados localmente. O build local do app parou com XA5300, ausência de Android SDK. O APK foi compilado no runner com as ferramentas apropriadas.
- O emulador fornece coordenadas de teste explicitamente configuradas. Uma posição obtida nesse ambiente não constitui validação de medição física de GPS. Precisão real, comportamento de fabricantes e hardware de um telefone exigem teste presencial.
- Os dados de livros inseridos na apresentação são exemplos cadastrados pela automação; endereços `example.com` não são contatos reais dos autores.
- O projeto contém somente alvo Android. iOS, macOS e Windows MAUI não foram solicitados como prioridade e não foram implementados/validados.

## Reprodução

Execute `dotnet test tests/BookShelf.Tests -c Release` para a camada Core. Para o aplicativo, instale o APK em um Android ou emulador, siga [DEMONSTRACAO.md](DEMONSTRACAO.md) e consulte a [matriz de requisitos](REQUISITOS.md). A automação nativa está em `tools/android-demo.py` e usa a interface real por ADB/UIAutomator.
