     Evidências

Esta pasta concentra as evidências geradas durante a execução dos testes automatizados.

 Organização
`backend/unit`: saídas e relatórios dos testes unitários do back-end
 `backend/integration`: saídas e relatórios dos testes de integração
 `frontend/vitest`: saídas e relatórios dos testes de front-end com Vitest
 `frontend/playwright`: evidências dos testes E2E
 `logs`: logs brutos de execução
 `screenshots`: capturas de tela relevantes
 `reports`: relatórios consolidados

 Observação
Este repositório contém apenas testes, documentação e evidências. O código da aplicação não foi publicado.

Como extra, foi executado um teste de carga simples com k6 no endpoint `/api/v1/Totais/pessoas`, com evidencias registradas em `docs/k6.md` e `docs/evidencias/logs/k6-load-test.txt`.