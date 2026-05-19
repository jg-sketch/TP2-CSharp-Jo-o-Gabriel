# 📑 Razor Pages Core Laboratory: Do Bind à Manipulação de Arquivos

Este repositório contém uma sequência progressiva de **12 exercícios práticos** projetados para dominar o ecossistema do **ASP.NET Core Razor Pages**. O objetivo deste laboratório foi explorar desde os fundamentos de *Model Binding* e validações até cenários avançados de roteamento dinâmico, manipulação de coleções complexas, persistência em arquivos e regras de negócio customizadas via `ModelState`.

---

## 🛠️ Tecnologias Utilizadas

* **.NET Core 8.0 / 9.0**
* **ASP.NET Core Razor Pages**
* **C#**
* **Bootstrap 5** (para estilização básica das validações e formulários)

---

## 📂 Estrutura do Projeto

A organização das páginas dentro da pasta `Pages/` reflete a separação dos módulos propostos nos exercícios:

```text
📂 Pages/
├── 📂 CityManager/
│   ├── CreateCity.cshtml (.cs)       # Exercícios 1 a 4: BindProperty, Parâmetros e Validações
│   ├── CityDetails.cshtml (.cs)      # Exercício 8: Roteamento avançado via URL
│   └── Index.cshtml (.cs)            # Exercício 9: Geração de links dinâmicos com Tag Helpers
│
├── 📂 CountryManager/
│   ├── CreateCountry.cshtml (.cs)    # Exercícios 5, 6 e 12: Objetos complexos e validação customizada
│   └── BulkCreate.cshtml (.cs)       # Exercício 7: Vinculação de listas (Múltiplos registros)
│
└── 📂 NoteManager/
    ├── SaveNote.cshtml (.cs)         # Exercício 10: Escrita de arquivos no wwwroot
    └── ReadNotes.cshtml (.cs)        # Exercício 11: Listagem e leitura de arquivos .txt
