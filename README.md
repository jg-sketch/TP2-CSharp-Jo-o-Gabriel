# Trabalho Prático - Desenvolvimento Web com ASP.NET Core Razor Pages

Este repositório contém a implementação de um projeto prático focado no desenvolvimento de aplicações web utilizando a arquitetura ASP.NET Core Razor Pages. O sistema é composto por múltiplos módulos que abordam conceitos essenciais do framework, como Model Binding, Data Annotations, Validações Customizadas no backend, Roteamento e Manipulação do Sistema de Arquivos.

## 🚀 Módulos e Funcionalidades

O projeto está dividido logicamente em três áreas principais de gerenciamento:

### 1. Gerenciador de Cidades (CityManager)
* **Cadastro com Validações (Client-Side e Server-Side):** Formulários utilizando `[BindProperty]` associado a Data Annotations (`[Required]`, `[MinLength]`).
* **Roteamento Dinâmico:** Passagem e interceptação de parâmetros de rota customizados via URL (`@page "{cityName}"`).
* **Tag Helpers de Navegação:** Geração dinâmica de URLs seguras e tipadas utilizando `asp-page` e `asp-route-*`.

### 2. Gerenciador de Países (CountryManager)
* **Validações Estritas de Formato:** Implementação de restrições de código ISO utilizando `[StringLength]`.
* **Cadastro em Lote (Bulk Create):** Submissão de múltiplos registros simultaneamente utilizando listas indexadas (`List<InputModel>`) iteradas dinamicamente na View.
* **Validação Lógica de Negócio:** Aplicação de regras manuais no servidor através do `ModelState.AddModelError`, garantindo restrições específicas (como correspondência entre iniciais de palavras).

### 3. Gerenciador de Notas (NoteManager)
* **Escrita de Arquivos:** Captura de texto multilinhas e salvamento físico em disco no servidor com geração de nomes únicos (uso de *timestamps* para evitar colisões).
* **Leitura de Diretórios:** Varredura dinâmica de diretórios públicos utilizando a interface `IWebHostEnvironment` para localizar arquivos com extensão `.txt`.
* **Visualização e Download:** Renderização do conteúdo extraído dos arquivos na interface web de forma formatada e disponibilização de links para download direto.

## 🛠️ Tecnologias Utilizadas

* **Linguagem:** C#
* **Framework:** .NET (ASP.NET Core Razor Pages)
* **Frontend:** HTML5, CSS3, Tag Helpers do Razor
* **Estilização:** Bootstrap
* **Controle de Versão:** Git / GitHub

## ⚙️ Estrutura de Diretórios

```text
📁 Raiz_do_Projeto/
├── 📁 Models/             # Objetos de domínio e classes auxiliares
├── 📁 Pages/              # Arquivos .cshtml (Views) e .cs (Code-Behind/PageModels)
│   ├── 📁 CityManager/    # Funcionalidades relacionadas a cidades
│   ├── 📁 CountryManager/ # Funcionalidades relacionadas a países
│   └── 📁 NoteManager/    # Funcionalidades de leitura/escrita de arquivos
└── 📁 wwwroot/            # Arquivos estáticos (CSS, JS)
    ├── 📁 files/          # Repositório de arquivos gerados (Exercícios 10/11)
    └── 📁 notes/          # Repositório de notas textuais


## 💻 Como Executar Localmente

1. Realize o clone deste repositório:
   ```bash
   git clone <URL_DO_REPOSITORIO>
   ```
2. Abra o arquivo de projeto (`.csproj` ou `.sln`) utilizando o **Visual Studio**.
3. Aguarde a restauração dos pacotes NuGet.
4. Execute o projeto pressionando **F5** ou utilizando o botão "Iniciar" no menu superior.
5. A aplicação será aberta no navegador padrão. Utilize as rotas correspondentes a cada página (ex: `/CityManager`, `/CountryManager/BulkCreate`) para testar os módulos.
