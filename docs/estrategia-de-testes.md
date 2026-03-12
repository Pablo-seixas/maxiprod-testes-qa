# Estratégia de testes

 Pirâmide adotada
- Testes unitários: validação de regras isoladas
- Testes de integração: validação da API, persistência e regras de negócio
- Testes E2E: validação dos fluxos críticos pela interface

 Foco principal
As regras priorizadas foram:
- menor de idade não pode ter receitas
- categoria só pode ser usada conforme sua finalidade
- exclusão em cascata de transações ao excluir pessoa
- consultas de totais por pessoa

 Critério
A prioridade foi cobrir regras críticas do negócio, sem buscar cobertura total do sistema.
