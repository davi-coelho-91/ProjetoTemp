<div align="center">

# bookshelf.

### Histórias que moram com você.

**Prova Final · Programação para Dispositivos Móveis · IFSP Campus Cubatão**

![.NET MAUI](https://img.shields.io/badge/.NET_MAUI-8-512BD4?logo=dotnet&logoColor=white)
![Android](https://img.shields.io/badge/Android-Nativo-3DDC84?logo=android&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-Local-003B57?logo=sqlite&logoColor=white)
![MVVM](https://img.shields.io/badge/MVVM-CommunityToolkit-18543A)
[![Validação Android](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/workflows/validate.yml/badge.svg)](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/workflows/validate.yml)

[Instalação](#instalação-e-execução) · [Requisitos da prova](docs/REQUISITOS.md) · [Vídeos](#apresentação-em-vídeo) · [Validação](#testes-e-validação)

<img src="docs/images/library-dashboard.png" width="285" alt="Dashboard do BookShelf no Android" />
<img src="docs/images/library-books.png" width="285" alt="Cards dos livros cadastrados" />
<img src="docs/images/library-dark.png" width="285" alt="Biblioteca no tema escuro" />

</div>

## Equipe da adaptação

| Integrante | Prontuário |
| --- | --- |
| **Davi Leite Coelho** | **CB303142X** |
| **Matheus Penteado de Barros** | A informar |

O projeto original BookShelf é de Matheus Correia de França e Davi Leite Coelho. As capturas deste README são da versão original.

**CBTPRDM – ADS 671 · Professor Wellington Tuler Moraes**  
Instituto Federal de Educação, Ciência e Tecnologia de São Paulo — Campus Cubatão.

Os nomes e prontuários também aparecem dentro do aplicativo, na tela **Créditos**.

## O aplicativo

BookShelf é uma biblioteca pessoal **nativa em C# e .NET MAUI com XAML**, voltada ao Android. Permite cadastrar e organizar livros sem conta e sem servidor: os registros ficam em um banco SQLite no próprio aparelho.

A [prova de uma página](docs/CBTPRDM_PROVA_2.pdf) foi lida integralmente, incluindo o exemplo visual de coordenadas. A implementação cobre os quatro campos, todas as operações CRUD, persistência, identificação da dupla, layout e o botão de localização necessário para concorrer à nota máxima. O PDF não atribui pontuações individuais aos itens.

## Funcionalidades

- Cadastro de **nome do livro, nome do autor, e-mail do autor e ISBN**.
- Criação, consulta, edição e exclusão com `sqlite-net-pcl` e persistência real.
- Dashboard com total de livros e de nomes de autores distintos.
- Lista dinâmica com cards, busca por título/autor/ISBN e ordenação A–Z/Z–A.
- Pesquisa sem distinção entre maiúsculas/minúsculas e acentos.
- Validação de campos obrigatórios, comprimentos, e-mail e dígitos verificadores de **ISBN-10 e ISBN-13**; espaços e hífens são aceitos e normalizados.
- Confirmação antes de excluir, alertas de sucesso, erros por campo e estados de carregamento/vazio.
- Botão **Minha localização** com a API nativa `Geolocation.Default.GetLocationAsync`.
- Exibição de latitude, longitude e precisão quando disponibilizada pelo aparelho.
- Tratamento de permissão negada, GPS desativado, indisponibilidade, timeout e cancelamento.
- Temas **claro, escuro ou conforme o sistema**, com preferência salva.
- Créditos com dupla, prontuários, disciplina, professor e IFSP.

## Interface

Uma identidade editorial com azul-índigo, branco e grafite azulado, tipografia serifada nos títulos e navegação inferior entre **Biblioteca**, **Novo livro**, **Localização** e **Créditos**. O layout é composto por controles MAUI nativos; não utiliza WebView ou páginas web para representar o aplicativo.

<div align="center">
<img src="docs/images/form-filled.png" width="285" alt="Formulário de cadastro" />
<img src="docs/images/delete-confirmation.png" width="285" alt="Confirmação nativa de exclusão" />
<img src="docs/images/credits.png" width="285" alt="Tela de créditos" />
</div>

### Localização e permissões

<div align="center">
<img src="docs/images/location-success.png" width="285" alt="Coordenadas consultadas pela API nativa no emulador" />
<img src="docs/images/location-denied.png" width="285" alt="Permissão de localização negada" />
<img src="docs/images/location-disabled.png" width="285" alt="GPS desativado" />
</div>

As evidências de localização são obtidas no **emulador Android**, com coordenadas de teste fornecidas explicitamente ao dispositivo virtual. A própria tela identifica esse ambiente. Isso valida a integração nativa, sem afirmar uma medição física de GPS. No celular, o mesmo código consulta o provedor real do dispositivo.

A localização é solicitada apenas ao tocar no botão, com permissão de uso em primeiro plano. As coordenadas não são gravadas no banco nem enviadas a servidores. Não são necessárias chaves de mapas ou APIs externas.

## Instalação e execução

### Ferramentas

- **.NET SDK 8.0.427**, fixado em `global.json`.
- Workload **maui-android**, compatível com o SDK 8.
- **JDK 17**.
- Android SDK com **Platform API 34**, **Build-Tools 34.0.0** e **Platform-Tools**.
- Android Studio para gerenciar SDK/emuladores, ou um Android com depuração USB autorizada.

Alvo do projeto: `net8.0-android`, Android mínimo **6.0 / API 23**. A automação utiliza Android API 30 x86_64. As bibliotecas estão fixadas no projeto: MAUI Controls 8.0.100, sqlite-net-pcl 1.9.172 e CommunityToolkit.Mvvm 8.4.0.

```powershell
git clone https://github.com/matheuscorreiafranca/CBPRDM_P2.git
cd CBPRDM_P2
dotnet --info
dotnet workload install maui-android --skip-manifest-update
```

Instale as ferramentas Android no SDK Manager do Android Studio. Configure **`ANDROID_HOME`** para o diretório do SDK e **`JAVA_HOME`** para o JDK 17. Exemplo no PowerShell, ajustando os caminhos à sua instalação:

```powershell
$env:ANDROID_HOME = "$env:LOCALAPPDATA\Android\Sdk"
$env:JAVA_HOME = 'C:\Program Files\Microsoft\jdk-17'
```

### Script simplificado no Windows

```powershell
.\Start-BookShelf.ps1
```

O script verifica os caminhos, restaura o workload/dependências e gera o APK. Para instalar e abrir em um Android conectado ou emulador já iniciado:

```powershell
.\Start-BookShelf.ps1 -Install
```

Opções: `-RunTests` executa os testes antes do build; `-DeviceSerial emulator-5554` seleciona um dispositivo quando houver mais de um conectado.

### Comandos manuais

```powershell
dotnet restore src/BookShelf.App
dotnet build src/BookShelf.App -c Debug -p:AndroidSdkDirectory="$env:ANDROID_HOME" -p:JavaSdkDirectory="$env:JAVA_HOME"
```

O APK assinado para desenvolvimento fica em `src/BookShelf.App/bin/Debug/net8.0-android/`. Com `adb` no PATH:

```powershell
adb devices
adb install -r CAMINHO_DO_APK_SIGNED.apk
adb shell monkey -p br.edu.ifsp.bookshelf -c android.intent.category.LAUNCHER 1
```

`adb install -r` atualiza a instalação preservando os livros quando os APKs utilizam a mesma chave de assinatura. Builds Debug de runners diferentes podem ter chaves diferentes; para atualizar sem reinstalar, mantenha a mesma chave local. Desinstalar o aplicativo ou limpar seus dados remove o banco local.

No Linux/macOS, use os mesmos comandos dotnet, apontando `AndroidSdkDirectory` e `JavaSdkDirectory` para seus diretórios. O projeto entregue tem alvo Android; não depende de ferramentas iOS ou macOS.

### APK da integração contínua

A execução aprovada em [Actions](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/workflows/validate.yml) disponibiliza o artefato **android-app-and-evidence**, com APK Debug assinado, capturas e relatórios. O APK da automação usa arquitetura x86_64 para o emulador. Para um celular ARM64, compile com `-p:RuntimeIdentifier=android-arm64` ou use o build padrão para os destinos Android configurados pelo SDK.

Para celulares ARM64, o workflow [**Build Android phone APK**](https://github.com/matheuscorreiafranca/CBPRDM_P2/actions/workflows/phone.yml) gera o artefato **BookShelf-Android-ARM64**. Abra uma execução aprovada, baixe o artefato, extraia o APK e instale no aparelho autorizando a instalação dessa origem. Trata-se de uma compilação de desenvolvimento; não é uma publicação na Play Store.

## Arquitetura

```mermaid
flowchart LR
    V[Views XAML nativas] --> VM[ViewModels / CommunityToolkit.Mvvm]
    VM --> R[BookRepository / sqlite-net-pcl]
    R --> DB[(SQLite no aparelho)]
    VM --> L[DeviceLocationService]
    L --> G[Geolocation / permissões nativas]
    DI[MauiProgram / DI] --> V
    DI --> VM
```

```text
src/
  BookShelf.Core/
    Models/             Book e mapeamento SQLite
    Services/           Repositório, validação e contratos
    ViewModels/         Biblioteca, formulário e localização
  BookShelf.App/
    Views/              Telas XAML e ciclo de vida
    Services/           Navegação, diálogos e geolocalização nativa
    Platforms/Android/  Activity, Application e permissões
    Resources/          Cores, estilos, ícones e splash
    MauiProgram.cs      Injeção de dependências
tests/BookShelf.Tests/   Testes de SQLite, validação e ViewModels
tools/android-demo.py    Percurso do APK real por ADB/UIAutomator
docs/                   Prova, matriz, capturas, evidências e vídeos
Start-BookShelf.ps1      Restore, build e instalação simplificados
```

O Core não depende da interface MAUI, permitindo testar regras e SQLite sem inicializar um emulador. Os serviços nativos são registrados apenas no app. A aplicação usa `SQLiteAsyncConnection` e comandos assíncronos; não há backend, autenticação, microsserviços ou sincronização externa.

## Estrutura do banco

Arquivo **`bookshelf.db3`**, criado em `FileSystem.AppDataDirectory`. Tabela **`Books`**:

| Coluna | Tipo SQLite | Regra |
| --- | --- | --- |
| Id | INTEGER | Chave primária autoincremental |
| Title | TEXT | Nome do livro, obrigatório, até 180 caracteres |
| Author | TEXT | Nome do autor, obrigatório, até 120 caracteres |
| AuthorEmail | TEXT | E-mail válido, obrigatório, até 254 caracteres |
| Isbn | TEXT | ISBN obrigatório e normalizado, 10 ou 13 caracteres |

`CreateTableAsync<Book>()` inicializa o esquema; `PRAGMA user_version = 1` identifica a primeira versão. As validações de conteúdo e comprimento são executadas no formulário e no repositório, pois o SQLite não impõe sozinho limites de tamanho de TEXT. Nenhuma coordenada é salva.

Não existe seed de livros. As evidências usam registros cadastrados pela automação na interface real; os endereços `example.com` são **dados de demonstração**, não e-mails verificados dos autores.

## Checklist da prova

- [x] Aplicação em dupla com .NET MAUI.
- [x] Nome do livro, autor, e-mail do autor e ISBN.
- [x] Criar, editar, excluir e listar registros.
- [x] Persistência real em SQLite.
- [x] Layout desenvolvido para apresentação.
- [x] Nome dos integrantes dentro do aplicativo.
- [x] Botão para exibir a localização atual em coordenadas.

A [matriz detalhada](docs/REQUISITOS.md) relaciona cada requisito do PDF e do pedido às classes e à demonstração. Ela não inventa pesos de avaliação ausentes no documento.

## Testes e validação

```powershell
dotnet test tests/BookShelf.Tests -c Release --logger 'trx;LogFileName=bookshelf.trx'
```

Os testes utilizam **arquivos SQLite reais temporários**, verificando CRUD, reabertura de conexão, normalização, validações, busca, ordenação, contadores e confirmação de exclusão. As respostas de localização são isoladas somente nos testes de ViewModel; a aplicação utiliza o serviço nativo real.

O workflow compila o APK e instala a aplicação em emulador Android. `tools/android-demo.py` usa ADB/UIAutomator para preencher as telas, confirmar operações, reiniciar o processo e verificar o arquivo SQLite do próprio app. A localização utiliza permissões e provedor Android nativos, com dados de entrada de teste do emulador.

Resultados comprovados e limites do ambiente: [docs/VALIDACAO.md](docs/VALIDACAO.md).

**Validação funcional:** 23 testes Core aprovados e 13 grupos de verificações no APK nativo, incluindo leitura do banco real após reiniciar o processo Android, permissão negada, GPS desligado e coordenadas obtidas pelo provedor do emulador.

## Apresentação em vídeo

A [apresentação da adaptação](docs/video/BookShelf-adaptacao.mp4) usa capturas de uma execução anterior. A gravação nativa abaixo documenta a versão original.

![Capa da apresentação do BookShelf Mobile](docs/images/apresentacao-capa.png)

1. [**BookShelf — apresentação dos requisitos, MP4, 1min54s**](docs/video/BookShelf-apresentacao.mp4): aplicativo, CRUD, SQLite, layout, dupla e localização, com legendas em Full HD (1920 × 1080).
2. [**BookShelf — percurso nativo no Android, MP4, 5min12s**](docs/video/BookShelf-percurso-nativo.mp4): gravação da tela do emulador enquanto a automação interage com o APK real. Os segmentos são unidos para respeitar o limite de gravação do Android.

As capturas e os vídeos representam a aplicação nativa executada. Não são protótipos em HTML nem substituem o APK. O [roteiro da demonstração](docs/DEMONSTRACAO.md) orienta a apresentação ao professor.

## Demonstração ao professor

1. Mostre a biblioteca vazia e os contadores.
2. Tente salvar o formulário vazio, depois um e-mail ou ISBN inválido.
3. Cadastre dois livros e confira título, autor, e-mail e ISBN nos cards.
4. Pesquise por título, autor e ISBN; alterne a ordenação.
5. Edite um livro. Encerre e reabra o app para mostrar a persistência.
6. Cancele uma exclusão; depois confirme e mostre a atualização dos contadores.
7. Abra Créditos e apresente os integrantes, prontuários, disciplina e IFSP.
8. Mostre os temas claro e escuro.
9. Toque em Minha localização. Demonstre permissão negada, GPS desativado e, com permissão/GPS ativos, as coordenadas. Informe quando usar um emulador.

## Referências técnicas

- [Geolocalização e permissões no .NET MAUI — Microsoft Learn](https://learn.microsoft.com/dotnet/maui/platform-integration/device/geolocation).
- [Banco local SQLite no .NET MAUI — Microsoft Learn](https://learn.microsoft.com/dotnet/maui/data-cloud/database-sqlite).
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/).

O BookShelf do TP04 e a solução da prova de Web foram preservados. Esta é uma implementação mobile independente, publicada no repositório solicitado. Licença [MIT](LICENSE).
