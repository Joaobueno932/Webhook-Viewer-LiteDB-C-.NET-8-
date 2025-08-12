# Webhook Viewer – LiteDB (C# .NET 8)

## Visão Geral
Recebe webhooks e lista os últimos no painel simples, usando banco embarcado LiteDB.

## Funcionalidades
- Endpoint POST /hooks
- Persistência em arquivo LiteDB
- Página simples com os últimos 20 eventos

## Tecnologias Utilizadas
- LiteDB
- Minimal API

## Pré-requisitos
- .NET SDK 8.0+

## Como Executar
Clone o repositório:
```bash
git clone https://github.com/seu-usuario/webhook-viewer-litedb.git
cd webhook-viewer-litedb
```

Restaurar e executar:
```bash
dotnet restore
dotnet run
```

Acessar:
```text
POST http://localhost:5217/hooks | GET http://localhost:5217/
```

## Estrutura do Projeto
```
Program.cs
hooks.db (gerado)
*.csproj
```

## Habilidades Demonstradas
Persistência embarcada, debug de integrações, render HTML simples.
