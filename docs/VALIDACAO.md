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
| APK ARM64 para celulares | Build aprovado; artefato `BookShelf-Android-ARM64` disponível na execução específica |
| Testes Core | **23 executados, 23 aprovados**, com arquivos SQLite reais |
| Percurso nativo no Android | **13 grupos funcionais aprovados**: CRUD, reinício, pesquisa, ordenação, créditos, tema e localização |
| Script PowerShell | Sintaxe verificada com o parser do PowerShell |
| Apresentação MP4 | 114 segundos, H.264, 1920 × 1080; decodificada integralmente sem erros |
| Percurso nativo MP4 | 312 segundos, H.264; gravação real do APK, decodificada integralmente sem erros |

**Execução integrada aprovada:** [Actions 46165339022](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/runs/46165339022), commit `d899fc6042147b30fb58b531d4321160fb2e9503`. Inclui os 23 testes Core, build do APK, instalação e os 13 grupos funcionais no Android, captura das telas e união da gravação nativa em MP4.

**Build ARM64 aprovado:** [Actions 46166119744](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/runs/46166119744). A compilação para celular foi verificada; instalação e execução em hardware físico não foram realizadas.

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
- Timeout, cancelamento e recurso indisponível foram verificados nos ViewModels com adaptador de teste; a ocorrência dessas condições no serviço nativo não foi exercitada. A alternância de temas foi validada mudando o tema do Android; o seletor manual e a persistência dessa preferência não tiveram um percurso automatizado completo.
- Os dados de livros inseridos na apresentação são exemplos cadastrados pela automação; endereços `example.com` não são contatos reais dos autores.
- O projeto contém somente alvo Android. iOS, macOS e Windows MAUI não foram solicitados como prioridade e não foram implementados/validados.

## Reprodução

Execute `dotnet test tests/BookShelf.Tests -c Release` para a camada Core. Para o aplicativo, instale o APK em um Android ou emulador, siga [DEMONSTRACAO.md](DEMONSTRACAO.md) e consulte a [matriz de requisitos](REQUISITOS.md). A automação nativa está em `tools/android-demo.py` e usa a interface real por ADB/UIAutomator.
