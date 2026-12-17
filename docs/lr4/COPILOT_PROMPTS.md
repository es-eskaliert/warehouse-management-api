# Запити до GitHub Copilot Agent (VS Code → Copilot Chat → режим Agent)

Замініть FIR-XX на ключ вашої Story в Jira.

## 1. Прочитати вимоги з Jira (Atlassian MCP)
Використай Atlassian MCP: знайди в Jira задачу FIR-XX, покажи її опис і критерії приймання.
Переведи задачу в статус In Progress.

## 2. Аналіз і план
Проаналізуй критерії приймання FIR-XX і наявний код (контролери, InventoryService,
IInventoryRepository та обидві його реалізації, тести). Склади покроковий план реалізації
за TDD згідно з .github/copilot-instructions.md. Поки нічого не змінюй.

## 3. Реалізація за TDD
Виконай план: створи гілку feature/FIR-XX-product-search від main;
спочатку додай тести xUnit (окремий коміт test(FIR-XX): ...), запусти dotnet test і покажи, що нові тести падають;
потім реалізуй функціональність (коміт feat(FIR-XX): ...), запусти dotnet test — усі тести мають пройти;
за потреби зроби рефакторинг (коміт refactor(FIR-XX): ...).

## 4. Pull Request (GitHub MCP)
Запуш гілку і через GitHub MCP відкрий Pull Request у main з назвою
"FIR-XX: Пошук товарів за артикулом або назвою". Заповни опис за шаблоном
.github/pull_request_template.md і додай посилання на задачу в Jira.

## 5. Оновити Jira
Через Atlassian MCP додай у FIR-XX коментар з посиланням на Pull Request і коротким описом змін.

## 6. Виправлення зауважень AI Code Review
Прочитай коментарі Copilot code review у Pull Request #N, внеси виправлення,
запусти тести, зроби коміт fix(FIR-XX): ... і запуш у ту саму гілку.
(Альтернатива на github.com: кнопка "Fix with Copilot" під коментарем рев'ю.)
