 Teste Técnico — Desenvolvedor de Testes (QA)

Este repositório contém a implementação da estratégia de testes automatizados aplicada ao sistema de **controle de gastos residenciais** fornecido como parte do desafio técnico.

O objetivo deste trabalho foi avaliar a **qualidade, confiabilidade e comportamento do sistema** através de múltiplas camadas de testes automatizados, cobrindo desde validações unitárias de regras de negócio até testes end-to-end simulando o comportamento real do usuário.

Conforme solicitado nas instruções do desafio, **o código da aplicação original não foi incluído neste repositório**. Apenas os testes automatizados e a documentação relacionada foram disponibilizados.


 Visão geral da estratégia de testes

A estratégia adotada foi baseada no conceito da **Pirâmide de Testes**, priorizando testes rápidos e confiáveis nas camadas mais próximas da lógica de negócio e reduzindo dependências externas sempre que possível.

A abordagem utilizada foi **orientada a risco**, considerando os pontos do sistema que potencialmente causariam maior impacto para o usuário final ou para a integridade dos dados.

Os principais riscos identificados foram:

* inconsistência no cálculo de totais de despesas
* falhas de validação de dados de entrada
* comportamento incorreto ou inconsistente da API
* divergência entre comportamento da API e da interface
* falhas no fluxo completo de cadastro e consulta de despesas
* possíveis vulnerabilidades no código da API
* degradação de performance em endpoints críticos

Para mitigar esses riscos, foram implementadas diferentes camadas de testes automatizados.



 Arquitetura da estratégia de testes

A estratégia foi estruturada nas seguintes camadas:

1. **Testes Unitários (Backend)**
   Validação isolada das regras de negócio.

2. **Testes de Integração (API)**
   Validação de endpoints e comportamento da aplicação quando acessada via HTTP.

3. **Testes Unitários (Frontend)**
   Validação do comportamento de componentes da interface.

4. **Testes End-to-End (E2E)**
   Simulação do fluxo real do usuário utilizando automação de navegador.

5. **Teste de Carga**
   Avaliação da estabilidade de endpoints sob múltiplas requisições simultâneas.

6. **Análise Estática de Segurança**
   Identificação automatizada de possíveis vulnerabilidades no código.

Essa distribuição busca equilibrar **velocidade de execução, confiabilidade e cobertura funcional**.



 Camadas de testes implementadas

 Testes unitários do backend

Tecnologia utilizada:

* C#
* .NET
* xUnit

Esses testes validam regras de negócio isoladamente, garantindo que cálculos e validações de domínio funcionem corretamente independentemente de integrações externas.

Exemplos de validações cobertas:

* cálculo de totais de despesas
* validação de valores inválidos
* regras de consistência de dados

Esse nível da pirâmide permite **detecção rápida de regressões na lógica do sistema**.



 Testes de integração da API

Os testes de integração validam o comportamento da aplicação através de seus **endpoints HTTP**, verificando:

* status codes retornados
* consistência das respostas
* funcionamento correto das rotas
* aplicação correta das regras de negócio

Esse tipo de teste garante que a API se comporte corretamente quando utilizada por clientes externos, como o frontend da aplicação.



 Testes unitários do frontend

Tecnologias utilizadas:

* React
* TypeScript
* Vitest

Os testes unitários do frontend verificam o comportamento isolado de componentes da interface.

Foram validados aspectos como:

* renderização correta de componentes
* comportamento de interações básicas
* consistência do estado da interface

Esse nível de testes ajuda a evitar regressões na camada de apresentação.



 Testes End-to-End (E2E)

Tecnologia utilizada:

 Playwright

Os testes E2E simulam a interação real de um usuário com a aplicação, validando o sistema como um todo.

Fluxos automatizados incluem:

* interação com a interface
* comunicação entre frontend e backend
* comportamento esperado do sistema durante o uso real

Esse tipo de teste garante que os principais fluxos da aplicação funcionem corretamente quando todas as camadas estão integradas.



## Teste de carga

Ferramenta utilizada:

 k6

Foi executado um teste de carga simples sobre o endpoint:


/totais


Esse endpoint foi escolhido por ser responsável por **operações agregadas de cálculo**, que podem se tornar um ponto crítico de performance em cenários de uso intensivo.

O objetivo do teste foi avaliar:

* estabilidade do endpoint
* tempo de resposta sob múltiplas requisições
* ocorrência de erros durante execução sob carga

Os resultados da execução podem ser encontrados em:


docs/k6.md


---

 Análise estática de segurança

Ferramenta utilizada:

 Semgrep

Foi realizada uma análise estática automatizada do código da API para identificar possíveis problemas de segurança.

A análise buscou identificar padrões como:

* uso inseguro de dados de entrada
* possíveis falhas de validação
* práticas inseguras de manipulação de dados

Esse tipo de verificação ajuda a detectar vulnerabilidades **antes mesmo da execução do sistema**.



 Resultados dos testes

Durante a execução dos testes foram identificados problemas no comportamento da aplicação.

Os defeitos encontrados foram documentados no repositório com detalhes sobre:

* descrição do problema
* passos para reprodução
* comportamento esperado
* comportamento observado

A documentação pode ser encontrada em:


docs/bugs-encontrados.md




 Evidências de execução

Os logs de execução dos testes automatizados estão disponíveis no repositório.

Eles incluem evidências de:

* execução dos testes unitários do backend
* execução dos testes de integração
* execução dos testes unitários do frontend
* execução dos testes end-to-end
* execução da análise estática com Semgrep
* execução do teste de carga com k6

Os arquivos podem ser encontrados em:


docs/evidencias/logs




Estrutura do repositório


backend-tests/
    testes unitários e de integração da API

frontend-tests/
    testes unitários do frontend e testes end-to-end

performance/
    scripts de teste de carga utilizando k6

docs/
    documentação da estratégia de testes
    bugs encontrados
    evidências de execução


 Possíveis evoluções da estratégia de testes

Caso o sistema evoluísse para um ambiente de produção real, algumas melhorias poderiam ser implementadas na estratégia de testes:

* integração dos testes automatizados em pipeline CI/CD
* testes de contrato entre serviços
* testes de concorrência e consistência de dados
* ampliação da cobertura de cenários E2E
* monitoramento contínuo de performance
* testes de segurança mais aprofundados (SAST + DAST)

Essas evoluções ajudariam a aumentar ainda mais a confiabilidade e observabilidade da aplicação.



 Considerações finais

A abordagem adotada neste teste técnico buscou demonstrar a aplicação de **boas práticas de engenharia de testes**, utilizando diferentes camadas de validação para garantir qualidade do sistema de forma escalável e sustentável.

A estratégia priorizou:

* validação de regras críticas de negócio
* cobertura de múltiplas camadas do sistema
* automação de cenários relevantes
* documentação dos resultados obtidos

O objetivo foi demonstrar uma abordagem estruturada para **garantia de qualidade de software em aplicações modernas**.
