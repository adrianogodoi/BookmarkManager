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
│       ├── Data/                       # DbContext, factory de design-time e repositórios
│       ├── Domain/                     # Entidades (BookmarkModel, GroupModel)
│       ├── Forms/                      # Telas (MainForm, cadastro/edição de grupo e bookmark)
│       ├── Migrations/                 # Migrations do EF Core
│       ├── Services/                   # Regras de negócio e validações
│       ├── Util/                       # Utilitários de UI (ícones, ListView)
│       └── Program.cs                  # Ponto de entrada e composição das dependências
└── tests/
    └── Bookmark.WinForms.Tests/        # Testes automatizados (xUnit)
        ├── Infrastructure/             # Banco SQLite temporário para os testes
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

O banco `bookmarks.db` é criado automaticamente na primeira execução, na pasta de saída do executável (por exemplo, `src/Bookmark.WinForms/bin/Debug/net10.0-windows/bookmarks.db`).

## Testes

```powershell
dotnet test
```

Detalhes:

- Os testes usam um **SQLite real em arquivo temporário**, criado do zero para cada teste e apagado no final. Assim os testes não dependem uns dos outros e as restrições do banco (como a chave estrangeira) também são verificadas.
- Há testes de **repositórios** (acesso a dados) e de **serviços** (regras de negócio e validações).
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

## Arquitetura

A aplicação é organizada em camadas simples:

```
Forms (UI)  ──►  Services (regras)  ──►  Repositories (dados)  ──►  AppDbContext (EF Core)  ──►  SQLite
```

- **Forms**: só cuidam da interação com o usuário. Chamam os serviços e mostram as mensagens das exceções.
- **Services** (`GroupService`, `BookmarkService`): validam os dados, normalizam (por exemplo, removem espaços), controlam datas e aplicam as regras de negócio.
- **Repositories** (`GroupRepository`, `BookmarkRepository`): fazem o CRUD com o EF Core. Recebem uma `Func<AppDbContext>` e abrem um contexto **novo e de vida curta** em cada operação, o padrão recomendado para aplicações desktop.
- **Program.cs**: monta as dependências manualmente (sem container de DI) e inicia o `MainForm`.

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
- **`AppDbContextFactory`**: usada **apenas** pelas ferramentas `dotnet ef` em tempo de design para criar o `AppDbContext`. Ela aponta para `bookmarks.db` na pasta de saída do build.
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

### Atenção: `EnsureCreated` × Migrations

Hoje o `Program.cs` cria o banco com:

```csharp
initialContext.Database.EnsureCreated();
```

O `EnsureCreated()` **não usa migrations**: ele cria o esquema direto a partir do modelo e **não grava** a tabela `__EFMigrationsHistory`. Por isso:

- Um banco criado pelo aplicativo **não recebe** migrations novas. O `dotnet ef database update` falha porque as tabelas já existem.
- Alterações futuras no modelo **não chegam** aos bancos que já existem.

**Recomendação:** trocar por `Migrate()`, que cria o banco quando ele não existe e aplica as migrations pendentes sempre que o app é iniciado:

```csharp
using Microsoft.EntityFrameworkCore;
// ...
using (var initialContext = CreateContext())
{
    initialContext.Database.Migrate();
}
```

> Bancos criados com `EnsureCreated` antes dessa troca precisam ser apagados (em ambiente de desenvolvimento) ou ter a tabela `__EFMigrationsHistory` preenchida manualmente.

## Regras de negócio

**Grupo**
- O nome é obrigatório (com no máximo 80 caracteres) e os espaços no início e no fim são removidos.
- Não é possível excluir um grupo que tenha bookmarks (`InvalidOperationException`).
- Editar ou excluir um Id que não existe gera `KeyNotFoundException`.

**Bookmark**
- O título é obrigatório (máximo de 200 caracteres) e a URL também (máximo de 1000).
- A URL precisa ser absoluta e usar `http://` ou `https://`. Esquemas como `ftp:`, `file:` e `javascript:` são recusados.
- Os espaços no início e no fim do título e da URL são removidos.
- Ao incluir, `CreatedAt` e `UpdatedAt` recebem a data/hora atual em UTC. Ao editar, só `UpdatedAt` é atualizado.
- A listagem mostra primeiro os bookmarks alterados mais recentemente (`UpdatedAt` decrescente).

## Problemas conhecidos

| Problema | Local | Situação |
|---|---|---|
| Ao editar um bookmark, só o **Título** é salvo. Alterações de Url, Descrição e Grupo são ignoradas. | `Services/BookmarkService.cs` (`SaveAsync`) | Teste `SaveAsync_Existente_AtualizaUrlDescricaoEGrupo` marcado como `Skip` até a correção |
| A mensagem de erro de atualização mostra o Id vazio (usa `existingBookmark?.Id`, que é nulo nesse ponto) | `Services/BookmarkService.cs` | Pendente |
| O banco é criado com `EnsureCreated()`, então as migrations não são aplicadas | `Program.cs` | Ver [Atenção: EnsureCreated × Migrations](#atenção-ensurecreated--migrations) |
| O nome da migration inicial (`AddNotesToBookmark`) não descreve o que ela faz (cria as tabelas Groups e Bookmarks) | `Migrations/` | Considerar renomear para `InitialCreate` antes de distribuir |
| O repositório não tem `.gitignore`, e `bin/`, `obj/` e `.vs/` estão versionados | raiz | Criar com `dotnet new gitignore` e remover do índice com `git rm -r --cached` |

## Convenções e boas práticas

- **Estrutura**: código de produção em `src/` e testes em `tests/`. Cada projeto de teste espelha o nome do projeto testado (`Bookmark.WinForms` → `Bookmark.WinForms.Tests`).
- **Nomes de testes**: `Metodo_Cenario_ResultadoEsperado` (ex.: `DeleteAsync_GrupoComBookmarks_LancaInvalidOperationExceptionENaoRemove`).
- **Regras de negócio** ficam nos **Services**, nunca nos Forms.
- **Datas** são sempre gravadas em UTC (`DateTime.UtcNow`) e convertidas para o horário local só na exibição.
- **Antes de enviar alterações**:
  ```powershell
  dotnet build
  dotnet test
  ```
