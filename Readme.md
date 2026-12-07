# Bookmark Manager

Aplicação desktop para Windows, feita em **.NET 10 / Windows Forms**, para organizar links favoritos (bookmarks) em grupos. Os dados ficam em um banco **SQLite** local, acessado com **Entity Framework Core**.

---

## Sumário

- [Funcionalidades](#funcionalidades)
- [Tecnologias](#tecnologias)
- [Requisitos](#requisitos)
- [Estrutura do repositório](#estrutura-do-repositório)
- [Como executar](#como-executar)
- [Testes](#testes)
- [CI/CD (GitHub Actions)](#cicd-github-actions)
- [Arquitetura](#arquitetura)
- [Modelo de dados](#modelo-de-dados)
- [Banco de dados e Migrations (EF Core)](#banco-de-dados-e-migrations-ef-core)
- [Regras de negócio](#regras-de-negócio)
- [Problemas conhecidos](#problemas-conhecidos)
- [Convenções e boas práticas](#convenções-e-boas-práticas)

---

## Funcionalidades

- **Grupos**: incluir, editar, excluir e listar. Cada grupo tem nome e sequência.
- **Bookmarks**: incluir, editar, excluir e listar, com filtro pelo grupo selecionado.
- Validação de URL (apenas `http://` e `https://`).
- Um grupo que ainda tem bookmarks não pode ser excluído.
- **Importar** favoritos do **Opera GX** e de **atalhos de páginas web** (`.url` e `.lnk`) de uma pasta e das subpastas dela.
- **Exportar** para o **Opera GX** (pasta *Bookmark Manager* na Barra de favoritos, com backup automático do arquivo original) e para **atalhos `.url`** na Área de Trabalho, com uma pasta por grupo.
- Clique duplo em um bookmark abre a edição.
- Interface que segue o tema claro/escuro do Windows (`SystemColorMode.System`).

## Tecnologias

| Item                  | Versão / Detalhe                            |
|-----------------------|---------------------------------------------|
| .NET                  | 10 (`net10.0-windows`)                      |
| UI                    | Windows Forms                               |
| ORM                   | Entity Framework Core 10.0.x                |
| Banco de dados        | SQLite (`Microsoft.EntityFrameworkCore.Sqlite`) |
| Testes                | xUnit 2.9                                   |
| Ferramenta de migrations | `dotnet-ef` (ferramenta global)          |

## Requisitos

- **Windows 10/11** (Windows Forms só roda no Windows).
- **.NET SDK 10** ou superior: <https://dotnet.microsoft.com/download>
  ```powershell
  dotnet --version
  ```
- **dotnet-ef** (apenas para trabalhar com migrations):
  ```powershell
  dotnet tool install --global dotnet-ef
  # ou, se já estiver instalada:
  dotnet tool update --global dotnet-ef
  ```
- **IDE** (opcional): Visual Studio 2026 com a carga de trabalho *Desenvolvimento para desktop com .NET*, ou JetBrains Rider. O designer de Forms precisa do Visual Studio.

Não é preciso instalar o SQLite: o provedor do EF Core já inclui o mecanismo.

## Estrutura do repositório

```
BookmarkManager/
├── BookmarkManager.slnx                # Solution (formato .slnx)
├── Readme.md
├── src/
│   └── Bookmark.WinForms/              # Aplicação
│       ├── Data/                       # DbContext, inicialização do banco, factory de design-time e repositórios
│       ├── Domain/                     # Entidades (BookmarkModel, GroupModel)
│       ├── Forms/                      # Telas (MainForm, cadastro/edição, importação e exportação)
│       ├── Migrations/                 # Migrations do EF Core
│       ├── Services/                   # Regras de negócio e validações
│       │   └── Import/                 # Leitura/gravação de favoritos do Opera GX e de atalhos .url/.lnk
│       ├── Util/                       # Utilitários de UI (ícones, ListView)
│       └── Program.cs                  # Ponto de entrada e composição das dependências
└── tests/
    └── Bookmark.WinForms.Tests/        # Testes automatizados (xUnit)
        ├── Data/                       # Inicialização do banco (migrations, banco legado)
        ├── Import/                     # Importação e exportação (Opera GX e atalhos)
        ├── Infrastructure/             # Banco SQLite e pastas temporárias, arquivo de exemplo do Opera GX
        ├── Repositories/               # Testes dos repositórios
        └── Services/                   # Testes das regras de negócio
```

## Como executar

Na raiz do repositório:

```powershell
dotnet restore
dotnet build
dotnet run --project src/Bookmark.WinForms
```

No Visual Studio, abra o `BookmarkManager.slnx`, defina **Bookmark.WinForms** como projeto de inicialização e pressione **F5**.

O banco `bookmarks.db` é criado automaticamente na primeira execução em:

```
%LocalAppData%\BookmarkManager\bookmarks.db
```

Essa pasta pode ser gravada mesmo quando o aplicativo está instalado em *Arquivos de Programas*. Se ainda não existir banco nela e houver um `bookmarks.db` ao lado do executável (onde as versões antigas gravavam), ele é **copiado** para o novo local na primeira execução. O arquivo antigo não é apagado.

## Testes

```powershell
dotnet test
```

Detalhes:

- Os testes usam um **SQLite real em arquivo temporário**, criado do zero para cada teste e apagado no final. Assim os testes não dependem uns dos outros e as restrições do banco (como a chave estrangeira) também são verificadas.
- Importação e exportação são testadas com **pastas temporárias** e um arquivo `Bookmarks` de exemplo do Opera GX (`Infrastructure/OperaGxSample.cs`). Nenhum teste lê ou altera os favoritos reais do navegador nem a Área de Trabalho.
- A verificação "Opera GX está aberto?" é substituída nos testes por um `Func<bool>` (sobrecarga `internal` do `OperaGxBookmarkWriter.Export`, visível ao projeto de testes por `InternalsVisibleTo`).
- O que é coberto:

  | Área | Classe de teste |
  |---|---|
  | Repositórios (CRUD, filtro, ordenação, chave estrangeira) | `BookmarkRepositoryTests`, `GroupRepositoryTests` |
  | Regras de negócio | `BookmarkServiceTests`, `GroupServiceTests` |
  | Importação (grupos, duplicados, limites de tamanho, descrição) | `BookmarkImportServiceTests` |
  | Leitura/gravação do arquivo do Opera GX | `OperaGxBookmarkReaderTests`, `OperaGxBookmarkWriterTests` |
  | Leitura/gravação de atalhos `.url` | `WebShortcutReaderTests`, `WebShortcutWriterTests` |
  | Criação do banco, migrations e banco legado | `DatabaseInitializerTests` |

  A leitura de atalhos `.lnk` usa COM (`WScript.Shell`) e não tem teste automatizado.
- Filtros úteis:
  ```powershell
  dotnet test --filter "FullyQualifiedName~GroupService"
  dotnet test --logger "console;verbosity=detailed"
  ```
- Cobertura de código (usa o `coverlet.collector`, já incluído no projeto de testes):
  ```powershell
  dotnet test --collect:"XPlat Code Coverage"
  ```
  O relatório é gerado em `tests/Bookmark.WinForms.Tests/TestResults/<guid>/coverage.cobertura.xml`.

## CI/CD (GitHub Actions)

| Workflow | Quando roda | O que faz |
|---|---|---|
| `.github/workflows/ci.yml` | Push na `main`, pull requests ou manualmente (aba *Actions*) | Compila em Release e roda todos os testes no Windows. Os resultados (`.trx`) ficam disponíveis como artefato da execução. |
| `.github/workflows/release.yml` | Push de uma tag `vX.Y.Z` | Roda os testes, publica o app *self-contained* para `win-x64` (não precisa instalar o .NET), gera `BookmarkManager-vX.Y.Z-win-x64.zip` e cria a release com o `.zip` anexado e notas geradas a partir dos commits. |

### Como gerar uma versão

```powershell
git switch main
git pull
git tag v1.0.0
git push origin v1.0.0
```

Acompanhe na aba **Actions** do repositório; ao terminar, a versão aparece em **Releases**. O número da tag vira a versão do executável (`Propriedades > Detalhes` no Windows).

- Se os testes falharem, a release **não** é criada. Corrija, apague a tag (`git tag -d v1.0.0` e `git push origin :refs/tags/v1.0.0`) e crie de novo.
- O executável não tem assinatura digital: na primeira execução o Windows SmartScreen mostra um aviso (*Mais informações > Executar assim mesmo*).

## Arquitetura

A aplicação é organizada em camadas simples:

```
Forms (UI)  ──►  Services (regras)  ──►  Repositories (dados)  ──►  AppDbContext (EF Core)  ──►  SQLite
```

- **Forms**: só cuidam da interação com o usuário. Chamam os serviços e mostram as mensagens das exceções.
- **Services** (`GroupService`, `BookmarkService`): validam os dados, normalizam (por exemplo, removem espaços), controlam datas e aplicam as regras de negócio.
- **Services/Import**: `BookmarkImportService` e `BookmarkExportService` coordenam a importação e a exportação usando os serviços acima; os *readers*/*writers* (`OperaGxBookmarkReader/Writer`, `WebShortcutReader/Writer`) só cuidam do formato dos arquivos.
- **DatabaseInitializer**: define onde fica o banco, copia o banco de versões antigas e aplica as migrations ao iniciar.
- **Repositories** (`GroupRepository`, `BookmarkRepository`): fazem o CRUD com o EF Core. Recebem uma `Func<AppDbContext>` e abrem um contexto **novo e de vida curta** em cada operação, o padrão recomendado para aplicações desktop.
- **Program.cs**: inicializa o banco, monta as dependências manualmente (sem container de DI) e inicia o `MainForm`. Se o banco não puder ser aberto, mostra o erro e encerra.

## Modelo de dados

```
Groups                          Bookmarks
──────────────────────          ─────────────────────────────
Id        INTEGER  PK  ◄──┐     Id           INTEGER  PK
Name      TEXT(80)  *     └──── GroupId      INTEGER  FK *
Sequence  INTEGER   *           Title        TEXT(200)  *
                                Url          TEXT(1000) *
                                Description  TEXT(1000)
                                CreatedAt    TEXT (DateTime UTC) *
                                UpdatedAt    TEXT (DateTime UTC) *

* = obrigatório
```

- Relação **1 Grupo : N Bookmarks**.
- A chave estrangeira usa `OnDelete(Restrict)`: o banco **não deixa** excluir um grupo que tenha bookmarks.
- As datas são gravadas em **UTC**.

## Banco de dados e Migrations (EF Core)

### Conceitos

- **Migration**: arquivo C# gerado pelo EF Core com as alterações de esquema (criar tabela, adicionar coluna etc.) feitas desde a migration anterior.
- **ModelSnapshot** (`Migrations/AppDbContextModelSnapshot.cs`): retrato atual do modelo. O EF Core compara o modelo com esse arquivo para gerar a próxima migration. **Nunca edite à mão.**
- **`AppDbContextFactory`**: usada **apenas** pelas ferramentas `dotnet ef` em tempo de design para criar o `AppDbContext`. Ela aponta para o **mesmo banco do aplicativo** (`%LocalAppData%\BookmarkManager\bookmarks.db`), então `dotnet ef database update` altera o banco que você usa ao rodar o app.
- **`__EFMigrationsHistory`**: tabela no banco onde o EF registra quais migrations já foram aplicadas.

### Onde executar os comandos

Os comandos podem ser executados de qualquer lugar, desde que os parâmetros `--project` e `--startup-project` apontem para o projeto. A partir da **raiz do repositório**:

```powershell
# variável de conveniência (PowerShell)
$proj = "src/Bookmark.WinForms/Bookmark.WinForms.csproj"
```

Se preferir entrar na pasta do projeto (`cd src/Bookmark.WinForms`), use `--project Bookmark.WinForms.csproj --startup-project Bookmark.WinForms.csproj`.

### Fluxo para alterar o banco

1. **Altere o modelo**: edite a entidade em `Domain/` e, se precisar, o mapeamento em `Data/AppDbContext.cs` (`OnModelCreating`).

2. **Crie a migration** com um nome que descreva a mudança, no formato `PascalCase`:
   ```powershell
   dotnet ef migrations add AddNotesToBookmark --project $proj --startup-project $proj
   ```
   Isso cria os arquivos `Migrations/<timestamp>_AddNotesToBookmark.cs` e `.Designer.cs` e atualiza o snapshot.

3. **Revise o código gerado** antes de aplicar. Atenção especial a `DropColumn`/`DropTable` e renomeações, que o EF pode interpretar como "apagar e criar de novo" e assim **perder dados**.

4. **Aplique no banco**:
   ```powershell
   dotnet ef database update --project $proj --startup-project $proj
   ```

5. **Faça o commit** da migration, do `.Designer.cs` e do `AppDbContextModelSnapshot.cs` **junto** com a alteração do modelo.

### Comandos úteis

| Objetivo | Comando |
|---|---|
| Listar migrations e ver quais foram aplicadas | `dotnet ef migrations list --project $proj --startup-project $proj` |
| Remover a **última** migration (ainda não aplicada) | `dotnet ef migrations remove --project $proj --startup-project $proj` |
| Voltar o banco para uma migration específica | `dotnet ef database update NomeDaMigration --project $proj --startup-project $proj` |
| Desfazer **todas** as migrations | `dotnet ef database update 0 --project $proj --startup-project $proj` |
| Gerar script SQL (idempotente) | `dotnet ef migrations script --idempotent -o migrations.sql --project $proj --startup-project $proj` |
| Apagar o banco de desenvolvimento | `dotnet ef database drop --project $proj --startup-project $proj` |
| Ver informações do DbContext | `dotnet ef dbcontext info --project $proj --startup-project $proj` |

### Boas práticas com migrations

- **Uma migration por mudança lógica**, com nome descritivo (`AddNotesToBookmark`, `CreateTagsTable`, `RenameGroupSequence`).
- **Não altere migrations que já foram aplicadas** em bancos de outras pessoas ou em produção. Crie uma nova.
- Para desfazer uma migration **já aplicada**, primeiro volte o banco (`database update <Anterior>`) e só depois rode `migrations remove`.
- Mantenha a versão da ferramenta `dotnet-ef` compatível com a versão do EF Core usada no projeto (10.0.x).
- Se aparecer o erro *"Unable to create a 'DbContext'"*, confira se o projeto compila (`dotnet build`) e se a `AppDbContextFactory` existe.

### Como o app cria e atualiza o banco

Ao iniciar, o `Program.cs` chama `DatabaseInitializer.Initialize`, que usa `Database.Migrate()`:

- Se o banco não existe, ele é criado aplicando todas as migrations (a primeira é `InitialCreate`, que cria as tabelas `Groups` e `Bookmarks`).
- Se o banco existe, só as migrations **pendentes** são aplicadas. Basta criar a migration e rodar o app; não é preciso rodar `dotnet ef database update` em cada máquina.

**Bancos de versões antigas.** As versões anteriores criavam o banco com `EnsureCreated()`, que não grava a tabela `__EFMigrationsHistory`. Sem esse registro, o `Migrate()` tentaria criar as tabelas de novo e falharia. Por isso o `DatabaseInitializer` verifica: se a tabela `Groups` já existe e a `__EFMigrationsHistory` não, ele cria a tabela de histórico e marca `InitialCreate` como aplicada. Os dados são mantidos.

> Não use `EnsureCreated()` no aplicativo: ele ignora as migrations. Os testes de repositório e serviço usam `EnsureCreated()` só para montar um banco temporário rapidamente; os testes de `DatabaseInitializerTests` cobrem o caminho com migrations.

## Regras de negócio

**Grupo**
- O nome é obrigatório (com no máximo 80 caracteres) e os espaços no início e no fim são removidos.
- Não é possível excluir um grupo que tenha bookmarks (`InvalidOperationException`).
- Editar ou excluir um Id que não existe gera `KeyNotFoundException`.

**Bookmark**
- O título é obrigatório (máximo de 200 caracteres) e a URL também (máximo de 1000).
- A URL precisa ser absoluta e usar `http://` ou `https://`. Esquemas como `ftp:`, `file:` e `javascript:` são recusados.
- Os espaços no início e no fim do título, da URL e da descrição são removidos. Descrição em branco é gravada como vazia (`null`).
- Ao incluir, `CreatedAt` e `UpdatedAt` recebem a data/hora atual em UTC. Ao editar, título, URL, descrição e grupo são atualizados e `UpdatedAt` recebe a data/hora atual; `CreatedAt` não muda.
- A listagem mostra primeiro os bookmarks alterados mais recentemente (`UpdatedAt` decrescente); em caso de empate, ordena pelo título.

**Importação** (Opera GX e atalhos)
- Só URLs `http://`/`https://` com até 1000 caracteres são importadas.
- URLs que já estão cadastradas (sem diferenciar maiúsculas) ou que se repetem no próprio arquivo são ignoradas e contadas como "Ignorados".
- Cada pasta de origem vira um grupo. Subpastas viram `Pasta / Subpasta`. Itens soltos ficam no grupo com o nome da seção do Opera (por exemplo, "Barra de favoritos") ou da pasta escolhida (atalhos).
- Um grupo existente com o mesmo nome (sem diferenciar maiúsculas) é reaproveitado. Grupos novos vão para o fim da ordem (`Sequence`).
- Títulos acima de 200 caracteres e nomes de grupo acima de 80 são cortados. Item sem título usa a própria URL como título.
- A descrição recebe "Importado do Opera GX" ou "Importado de atalho".
- Do Opera GX são lidas a Barra de favoritos, Outros favoritos, Sincronizados, Speed Dial, Não classificados e Meus favoritos. A Lixeira e o Pinboard ficam de fora.

**Exportação**
- **Opera GX**: o navegador precisa estar **fechado** (senão ele sobrescreve o arquivo). Antes de gravar, é criado um backup `Bookmarks.bookmarkmanager-<data>.bak` ao lado do arquivo original. Os grupos vão para a pasta *Bookmark Manager* da Barra de favoritos; grupos com o nome de uma seção do Opera (por exemplo, "Speed Dial") voltam para essa seção. URLs que já existem na pasta de destino não são duplicadas.
- **Atalhos**: um arquivo `.url` por bookmark em `Área de Trabalho\Bookmarks\<Grupo>`. Caracteres inválidos no nome do arquivo viram `_` e nomes reservados do Windows (`CON`, `NUL`...) ganham `_` na frente. Se já existe um atalho com o mesmo nome e a mesma URL, ele é mantido; com URL diferente, o novo recebe um número: `Nome (2).url`.

## Problemas conhecidos

Nenhum problema conhecido em aberto. Ao encontrar um, registre aqui com o local no código e, se possível, um teste que o reproduza.

## Convenções e boas práticas

- **Estrutura**: código de produção em `src/` e testes em `tests/`. Cada projeto de teste espelha o nome do projeto testado (`Bookmark.WinForms` → `Bookmark.WinForms.Tests`).
- **Nomes de testes**: `Metodo_Cenario_ResultadoEsperado` (ex.: `DeleteAsync_GrupoComBookmarks_LancaInvalidOperationExceptionENaoRemove`).
- **Regras de negócio** ficam nos **Services**, nunca nos Forms.
- **Datas** são sempre gravadas em UTC (`DateTime.UtcNow`) e convertidas para o horário local só na exibição.
- **Arquivos gerados** (`bin/`, `obj/`, `.vs/`, `*.user`, bancos `.db`) estão no `.gitignore` e não devem ser versionados.
- **Antes de enviar alterações**:
  ```powershell
  dotnet build
  dotnet test
  ```
