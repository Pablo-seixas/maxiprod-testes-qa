Teste tecnico - Desenvolvedor de Testes

Este repositorio contem apenas os testes automatizados desenvolvidos para validar o sistema de controle de gastos residenciais fornecido no teste tecnico.

O codigo da aplicacao original nao foi incluido no repositorio, conforme solicitado nas instrucoes do desafio.

Estrategia de testes

Foi implementada uma piramide de testes composta por diferentes niveis de validacao do sistema.

O objetivo foi validar:

regras de negocio

comportamento da API

comportamento do frontend

fluxo completo da aplicacao

estabilidade de endpoints

possiveis problemas de seguranca no codigo

Tipos de testes implementados

Testes unitarios backend
C# / .NET utilizando xUnit
Validacao isolada de regras de negocio.

Testes de integracao backend
Validacao de endpoints da API e comportamento das regras de negocio.

Testes unitarios frontend
React + TypeScript utilizando Vitest
Validacao de comportamento de componentes.

Testes end to end
Automacao da interface utilizando Playwright para simular interacoes reais do usuario.

Teste de carga
Teste simples de estabilidade do endpoint /totais utilizando k6.

Analise estatica de seguranca
Analise automatizada do codigo da API utilizando Semgrep para identificacao de possiveis vulnerabilidades.

Documentacao

Documentacao detalhada da estrategia e dos resultados pode ser encontrada em:

docs/estrategia-de-testes.md
docs/bugs-encontrados.md
docs/k6.md

Evidencias

Logs de execucao dos testes podem ser encontrados em:

docs/evidencias/logs

Esses logs incluem:

execucao dos testes unitarios backend

execucao dos testes de integracao

execucao dos testes unitarios frontend

execucao dos testes end to end

analise estatica com Semgrep

teste de carga com k6

Estrutura do repositorio

backend-tests
Contem os testes unitarios e de integracao da API.

frontend-tests
Contem os testes unitarios do frontend e os testes end to end.

performance
Contem os scripts de teste de carga.

docs
Contem a documentacao e as evidencias da execucao dos testes.
