# doc-extractor

Sistema de extração automática de notas fiscais com LLM em .NET: recebe um PDF, extrai os dados estruturados, valida com regras de negócio e encaminha para revisão humana o que não tiver confiança.

> Status: em desenvolvimento

## Problema

Digitar manualmente os dados de notas fiscais é lento e sujeito a erro. Este projeto automatiza esse fluxo usando um LLM para extração e validação em código para garantir a qualidade, mantendo uma pessoa na revisão dos casos duvidosos.

## Como funciona

1. `POST /documentos` recebe o PDF e cria o registro com status `Recebido`.
2. Um job em background extrai o texto do PDF.
3. O LLM devolve um JSON com fornecedor, CNPJ, número, data, itens, total e impostos.
4. Validadores determinísticos checam CNPJ, soma dos itens, datas e campos obrigatórios.
5. O documento vira `Aprovado`, `EmRevisao` ou `Falhou`.
6. Documentos em revisão são corrigidos e aprovados pela API.
7. Ao aprovar, um webhook é disparado.

<!-- TODO: diagrama da arquitetura (Mermaid ou imagem em docs/) -->

## Stack

- .NET 10, ASP.NET Core, Entity Framework Core
- PostgreSQL
- Hangfire (processamento assíncrono com retry)
- Microsoft.Extensions.AI (`IChatClient`): provedor de LLM configurável (Gemini ou Ollama local)
- Serilog
- Docker Compose
- xUnit e GitHub Actions

## Estrutura

```
src/
  DocExtractor.Api/             endpoints, jobs, configuração
  DocExtractor.Domain/          entidades e validadores
  DocExtractor.Infrastructure/  EF Core, PDF, cliente LLM
tests/
eval/                           dataset e avaliação de acurácia
```

## Como rodar

Pré-requisitos: .NET 10 SDK e Docker.

```bash
git clone https://github.com/victorcampesi/doc-extractor.git
cd doc-extractor

docker compose up -d
cp src/DocExtractor.Api/appsettings.Development.example.json src/DocExtractor.Api/appsettings.Development.json
# preencha a chave do provedor de LLM (ou use user-secrets)

dotnet ef database update --project src/DocExtractor.Infrastructure --startup-project src/DocExtractor.Api
dotnet run --project src/DocExtractor.Api
```

## Configuração do LLM

<!-- TODO: explicar como escolher Gemini ou Ollama e quais chaves definir -->

## Avaliação

<!-- TODO: preencher depois de rodar o eval -->

| Modelo | Acurácia por campo | Documentos em revisão | Latência média | Custo total |
|--------|--------------------|-----------------------|----------------|-------------|
| TODO   | TODO               | TODO                  | TODO           | TODO        |

Dataset: TODO documentos fictícios em `eval/dataset`.

## Decisões de projeto

- **Validação em código, não no LLM:** o modelo extrai, as regras de negócio decidem.
- **Revisão humana para baixa confiança:** nenhum dado duvidoso entra direto no banco como aprovado.
- **Provedor de LLM intercambiável:** `IChatClient` permite trocar de modelo só mudando configuração.
- **Custo e latência registrados:** cada extração guarda tokens, tempo e custo estimado.

## Roadmap

- [x] Estrutura da solução
- [ ] PostgreSQL e EF Core
- [ ] Upload de documentos
- [ ] Extração com LLM
- [ ] Validadores
- [ ] Fila de revisão
- [ ] Avaliação e testes
- [ ] CI

## Licença

MIT