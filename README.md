# Clínica Veterinária — Sistema de Gestão (C# / Windows Forms / SQL Server)

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat&logo=dotnet&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET_10-512BD4?style=flat&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D4?style=flat&logo=windows&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white)

Aplicação de secretária para a gestão de uma clínica veterinária: registo de **donos**, **animais** (com fotografia), **consultas**, **observações clínicas** e **estatísticas** de atividade. Implementada em C# sobre .NET 10 com Windows Forms, persistência em SQL Server e uma **arquitetura de 3 camadas** com separação estrita de responsabilidades.

Projeto académico de grupo do CTeSP em Desenvolvimento de Software — ISTEC Porto (2026).

## Índice

- [Funcionalidades](#funcionalidades)
- [Capturas de ecrã](#capturas-de-ecrã)
- [Arquitetura](#arquitetura)
- [Modelo de dados](#modelo-de-dados)
- [Requisitos](#requisitos)
- [Instalação e execução](#instalação-e-execução)
- [Configuração da ligação](#configuração-da-ligação)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Decisões técnicas](#decisões-técnicas)
- [Equipa](#equipa)

## Funcionalidades

| Módulo | Operações |
| --- | --- |
| Donos | Criar, consultar, editar e remover; validação de NIF e contacto (9 dígitos) |
| Animais | CRUD completo com espécie, raça, peso, dono associado e fotografia guardada na base de dados |
| Consultas | Registo por animal com data, motivo e valor; histórico de consultas |
| Observações clínicas | Notas associadas a cada consulta, com data de registo automática |
| Estatísticas | Total faturado, animal com mais consultas e espécie mais frequente |

## Capturas de ecrã

| Menu principal | Gestão de donos |
| --- | --- |
| ![Menu principal](docs/screenshots/menu.png) | ![Gestão de donos](docs/screenshots/donos.png) |
| **Gestão de animais (com fotografia)** | **Consultas** |
| ![Gestão de animais](docs/screenshots/animais.png) | ![Consultas](docs/screenshots/consultas.png) |
| **Observações clínicas** | **Estatísticas** |
| ![Observações clínicas](docs/screenshots/observacoes.png) | ![Estatísticas](docs/screenshots/estatisticas.png) |

## Arquitetura

A solução (`ClinicaVeterinaria.sln`) está dividida em três projetos, e cada camada depende apenas da camada imediatamente abaixo:

```
┌──────────────────────────────────────────────────────────────┐
│ InterfaceLayer  (WinExe, net10.0-windows)                    │
│   Formulários Windows Forms: MenuPrincipal, GestaoDonos,     │
│   GestaoAnimais, GestaoConsultas, Observacoes, Estatisticas  │
└───────────────────────────┬──────────────────────────────────┘
                            │ usa
┌───────────────────────────▼──────────────────────────────────┐
│ BusinessLayer  (net10.0)                                     │
│   Entidades e regras de negócio: Dono, Animal, Consulta,     │
│   Observacao, Estatisticas (cálculos feitos em C#)           │
└───────────────────────────┬──────────────────────────────────┘
                            │ usa
┌───────────────────────────▼──────────────────────────────────┐
│ DataLayer  (net10.0, Microsoft.Data.SqlClient)               │
│   Acesso a dados por entidade, queries parametrizadas,       │
│   ligação centralizada em Ligacao.cs                         │
└───────────────────────────┬──────────────────────────────────┘
                            │ ADO.NET
                    ┌───────▼────────┐
                    │   SQL Server   │
                    └────────────────┘
```

- **InterfaceLayer** trata apenas da apresentação e da interação com o utilizador; não contém SQL nem regras de negócio.
- **BusinessLayer** expõe as entidades e os cálculos (por exemplo, as estatísticas são calculadas em memória a partir das listas devolvidas pelas entidades).
- **DataLayer** é a única camada que comunica com a base de dados.

## Modelo de dados

```
Donos (NIF PK)
  └─< Animais (AnimalID PK, DonoNIF FK)
        └─< Consultas (ConsultaID PK, AnimalID FK)
              └─< ObservacoesClincias (ObservacaoID PK, ConsultaID FK)
```

| Tabela | Campos principais | Regras |
| --- | --- | --- |
| `Donos` | `NIF CHAR(9)`, `Nome`, `Contacto CHAR(9)` | `CHECK` de 9 dígitos no NIF e no contacto |
| `Animais` | `AnimalID IDENTITY`, `Nome`, `Especie`, `Raca`, `Peso DECIMAL(7,2)`, `DonoNIF`, `Foto VARBINARY(MAX)` | `Peso > 0`; `ON DELETE NO ACTION` (não se apaga um dono com animais) |
| `Consultas` | `ConsultaID IDENTITY`, `AnimalID`, `Data DATE`, `Motivo`, `Valor DECIMAL(8,2)` | `Valor >= 0`; `ON DELETE CASCADE` a partir do animal |
| `ObservacoesClincias` | `ObservacaoID IDENTITY`, `ConsultaID`, `Descricao`, `DataRegisto DATETIME2` | `DEFAULT SYSDATETIME()`; `ON DELETE CASCADE` a partir da consulta |

Todas as chaves estrangeiras usam `ON UPDATE CASCADE`. O script inclui dados de exemplo para demonstração.

## Requisitos

- Windows 10 ou 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (ou Visual Studio 2022/2026 com a carga de trabalho *Desenvolvimento para ambiente de trabalho .NET*)
- SQL Server 2019 ou superior (Developer, Express ou em contentor Docker)
- SQL Server Management Studio (SSMS) ou Azure Data Studio para correr os scripts

## Instalação e execução

**1. Clonar o repositório**

```bash
git clone https://github.com/DanianeSouza/clinica-veterinaria-csharp.git
cd clinica-veterinaria-csharp
```

**2. Preparar o SQL Server** (se ainda não tiver um, a forma mais rápida é com Docker)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<uma_password_forte>" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

**3. Criar a base de dados** — no SSMS, executar por esta ordem:

| Script | O que faz |
| --- | --- |
| `BaseDados/ClinicaVeterinaria.sql` | Cria a base `ClinicaVeterinaria`, as tabelas, as restrições e os dados de exemplo |
| `BaseDados/CarregarFotos.sql` | Carrega as fotografias dos animais de exemplo (JPEG reduzido, guardado em `VARBINARY`) |
| `BaseDados/AdicionarColunaFoto.sql` | Só para bases criadas com uma versão antiga do script, que ainda não tinham a coluna `Foto` |

**4. Configurar a ligação** (ver secção seguinte).

**5. Compilar e executar**

Pelo Visual Studio: abrir `ClinicaVeterinaria.sln`, definir **InterfaceLayer** como projeto de arranque e carregar em **F5**.

Pela linha de comandos:

```bash
dotnet build ClinicaVeterinaria.sln
dotnet run --project InterfaceLayer
```

## Configuração da ligação

A connection string **não está escrita no código**. A classe `DataLayer/Ligacao.cs` resolve-a por esta ordem:

1. Variável de ambiente **`CLINICA_DB`**
2. Ficheiro opcional `DataLayer/Ligacao.Local.cs` (excluído pelo `.gitignore`, só para a máquina local)
3. Valor por omissão: `localhost,1433` com **autenticação integrada do Windows**

Exemplo com autenticação SQL (PowerShell; reiniciar o Visual Studio depois):

```powershell
setx CLINICA_DB "Data Source=localhost,1433;Initial Catalog=ClinicaVeterinaria;User ID=<utilizador>;Password=<password>;Encrypt=True;TrustServerCertificate=True;"
```

## Estrutura do projeto

```
ClinicaVeterinaria.sln
├── InterfaceLayer/      formulários Windows Forms (+ Designer.cs e .resx) e Program.cs
├── BusinessLayer/       Animal.cs, Consulta.cs, Dono.cs, Observacao.cs, Estatisticas.cs
├── DataLayer/           Animal.cs, Consulta.cs, Dono.cs, Observacao.cs, Ligacao.cs
├── BaseDados/           scripts T-SQL (estrutura, dados de exemplo e fotografias)
└── Imagens/             fotografias originais dos animais de exemplo
```

## Decisões técnicas

- **Queries parametrizadas** (`cmd.Parameters.AddWithValue`) em todos os acessos, para evitar SQL injection.
- **`using`** em todas as ligações e comandos, garantindo que os recursos são libertados.
- **Integridade na base de dados:** chaves primárias e estrangeiras, `CHECK` e regras de cascata definidas no SQL Server, e não apenas na interface.
- **Imagens dentro da base de dados** (`VARBINARY(MAX)`), reduzidas a um máximo de 600 px para manter a base leve.
- **Segredos fora do repositório:** a ligação vem do ambiente e não do código-fonte.
- **Documentação XML** (`/// <summary>`) nas classes e métodos públicos.

## Equipa

Daniane Souza, Daniel, Diogo e Guilherme — ISTEC Porto, 2026.
