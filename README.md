# WeatherDashboard (Almeida Krüger - Teste)

Sistema web em .NET (C#) com dashboard climatológico:

- Seleção de capitais brasileiras  
- Coleta de clima via OpenWeatherMap  
- Persistência (EF Core InMemory)  
- Atualização automática a cada 15 minutos (HostedService)  
- Filtros por período (data inicial e final)  
- Dashboard com gráficos (Chart.js) e estatísticas do dia  
- Testes unitários (xUnit + FluentAssertions)  
- Execução via Visual Studio, CLI ou Docker  

---

## Stack e decisões
- **Backend:** ASP.NET Core MVC (.NET 10)  
- **Frontend:** Razor Views + HTML5/CSS/JS (sem templates prontos)  
- **Gráficos:** Chart.js  
- **Persistência:** EF Core InMemory (adequado para teste)  
- **Agendamento:** BackgroundService (coleta automática a cada 15 minutos)  

### Por que MVC + Razor Views?
Para este teste, MVC com Razor é uma escolha simples e robusta: essa arquitetura mantém backend e frontend no mesmo projeto, facilita a revisão e evita dependências extras. Também é fácil de evoluir para API + SPA futuramente, se necessário.

---

## Requisitos
### Para rodar localmente

- Visual Studio 2026  
- .NET SDK 10  
- Chave da OpenWeatherMap (plano gratuito atende)

### Para rodar com Docker
- Docker Desktop (Windows/Mac) ou Docker Engine (Linux)  
- Docker Compose  

---

## Configuração
A chave da OpenWeatherMap deve ser configurada em:

`WeatherDashboard/appsettings.json`

```json
"OpenWeatherMap": {
  "ApiKey": "SUA_CHAVE_AQUI",
  "Units": "metric",
  "Language": "pt_br"
}
```

> ⚠️ Para este teste a chave pode permanecer no appsettings.  
> Em produção, recomenda-se utilizar Secret Manager ou variáveis de ambiente.

Configuração do intervalo de coleta automática:

```json
"AutomaticCollection": {
  "IntervalInMinutes": 15
}
```

---

# Como rodar o projeto
## ✔️ Opção 1 — Visual Studio 2026 (recomendado)
1. Abra a solution:

```
WeatherDashboard.slnx
```

2. Defina o projeto **WeatherDashboard** como Startup Project.  
3. Verifique se a chave da OpenWeatherMap está configurada.  
4. Pressione **F5** para executar.  
5. O navegador abrirá automaticamente na Home.

---

## ✔️ Opção 2 — Linha de comando (.NET CLI)
Na raiz do repositório:

```bash
dotnet restore
dotnet test
dotnet run --project WeatherDashboard/WeatherDashboard.csproj
```

A aplicação ficará disponível em:

```
http://localhost:xxxx
```

---

## ✔️ Opção 3 — Docker (docker compose)
Na raiz do repositório:

```bash
docker compose up --build
```

A aplicação ficará disponível em:

```
http://localhost:8080
```

---

# Como utilizar o sistema
Ao abrir a Home, o usuário verá o **Painel Meteorológico**.

## Passo a passo básico

### 1️ - Selecionar a capital
- Escolha uma capital brasileira no campo **Capital**  
- Clique em **Aplicar**

**O que acontece:**

- define a capital ativa  
- carrega a última leitura  
- atualiza estatísticas  
- atualiza gráficos  
- atualiza tabela do período atual  

---

### 2️ - Filtrar por período
No card **Filtrar**:

- selecione **Data Inicial**  
- selecione **Data Final**  
- clique em **Atualizar Período**

**O que acontece:**

- consulta o banco InMemory  
- filtra registros da capital no intervalo  
- atualiza gráficos  
- atualiza tabela  
- recalcula dados do período  

---

### ⚠️ Importante sobre novos registros
O sistema coleta dados automaticamente a cada **15 minutos**.

Quando um novo registro é salvo:

- ele **já está no banco**
- mas o dashboard **não faz auto-refresh**

👉 Para visualizar novos dados, clique em:

**Atualizar Período**

Isso foi uma decisão intencional para manter previsibilidade ao usuário.

---

# Explicação detalhada do Dashboard
Esta seção descreve o funcionamento dos principais componentes da tela inicial.

---

## Filtros do Dashboard
O painel possui dois níveis de filtragem.

---

### 1) Filtro de Capital
Localizado no card **Capital**.

**Funcionamento:**

- O usuário seleciona uma capital brasileira no combo.  
- Ao clicar em **Aplicar**, o sistema:
  - define a capital ativa da sessão  
  - busca a última leitura  
  - recarrega dados do período  
  - atualiza gráficos e estatísticas  

**Objetivo:**  
Permitir análise climatológica por capital.

---

### 2) Filtro de Período
Localizado no card **Filtrar**.

Campos:

- Data Inicial  
- Data Final  
- Botão **Atualizar Período**

**Funcionamento:**

- O usuário define um intervalo  
- Ao clicar em **Atualizar Período**, o sistema:
  - consulta o banco  
  - filtra registros da capital  
  - atualiza gráficos  
  - atualiza tabela  
  - recalcula estatísticas  

---

# Gráficos do Dashboard
O sistema apresenta dois gráficos utilizando **Chart.js**.

---

## Temperatura ao longo do tempo
**Fonte:** registros persistidos no banco.

**Eixo X:** data/hora da leitura  
**Eixo Y:** temperatura (°C)

**Objetivo:** visualizar a variação térmica no período.

**Atualiza quando:**

- clicar em **Aplicar**  
- clicar em **Atualizar Período**

---

## Umidade ao longo do tempo
**Fonte:** mesmos registros do gráfico de temperatura.

**Eixo X:** data/hora  
**Eixo Y:** umidade (%)

**Objetivo:** análise da variação da umidade.

---

# Indicadores do Dashboard

---

## Última Leitura
Mostra o registro mais recente da capital.

Campos:

- Data/Hora  
- Descrição do clima  
- Temperatura atual  
- Umidade  
- Vento  

**Objetivo:** visão rápida do clima atual.

---

## Estatísticas de Hoje
Calculadas com base nos registros do dia atual.

Campos:

- Temperatura mínima  
- Temperatura máxima  
- Temperatura média  
- Umidade média  
- Vento médio  
- Quantidade de registros  

**Objetivo:** resumo estatístico diário.

---

## Registros no Período
Tabela detalhada do histórico filtrado.

Colunas:

- Data/Hora  
- Temperatura  
- Mínima  
- Máxima  
- Umidade  
- Vento  
- Pressão  

**Objetivo:** auditoria e análise histórica.

---

# Atualização Automática
O sistema possui um **BackgroundService** que:

- consulta a OpenWeatherMap a cada **15 minutos**  
- salva cada consulta no banco InMemory  

**Fluxo:**

1. Serviço grava novos registros automaticamente  
2. Dashboard não faz auto-refresh  
3. Usuário clica em **Atualizar Período** para visualizar novos dados  

---

# Responsividade
O layout foi construído com HTML5 e CSS customizado (sem templates prontos) e se adapta para:

- desktops  
- tablets  
- smartphones  

---

# Testes automatizados
Para executar:

```bash
dotnet test
```

---

# Arquitetura
O diagrama Mermaid está em:

```
WeatherDashboard/Docs/Architecture.svg
```

Para gerar a imagem:

```bash
npm i -D @mermaid-js/mermaid-cli
npx mmdc -i WeatherDashboard/Docs/Architecture.mmd -o WeatherDashboard/Docs/Architecture.svg
```

---

# Observações finais
- O banco InMemory foi escolhido para simplificar execução do teste,
sempre que atualizar a página do dashboard, os dados serão perdidos
- Em produção, mover a API key para Secrets  
- `.vs`, `bin` e `obj` estão ignorados via `.gitignore`  