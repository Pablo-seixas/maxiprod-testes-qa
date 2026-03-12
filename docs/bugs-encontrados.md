 Bugs encontrados

 Modelo de registro

 Bug
Descreva o bug em uma frase curta.

 Regra esperada
Explique a regra de negócio que deveria ser respeitada.

 Cenário testado
1. Passo 1
2. Passo 2
3. Passo 3

 Resultado esperado
Descreva o comportamento correto.

 Resultado obtido
Descreva o comportamento observado.

 Evidência
- Teste:
- Arquivo:
- Log/print:
- Endpoint/Tela:

Impacto
Descreva o impacto no sistema.



Bug 1
Bug

Listagem de transacoes retorna erro interno.

Regra esperada

O endpoint de listagem de transacoes deve retornar a lista paginada das transacoes cadastradas no sistema.

Cenário testado

API executada em ambiente local.

Requisicao realizada para o endpoint de listagem de transacoes.

Consulta realizada via terminal utilizando curl.

Resultado esperado

Retorno HTTP 200 contendo a lista de transacoes cadastradas.

Resultado obtido

A API retorna erro HTTP 500 com a mensagem indicando erro de coluna no banco.

Mensagem observada:

SQLite Error 1: no such column: t.Data

Evidência

Teste: chamada manual via curl
Arquivo: transacoes-get-500.json
Log/print: resposta da API salva na pasta de evidencias
Endpoint/Tela: GET /api/v1/Transacoes

Impacto

Nao é possivel consultar as transacoes cadastradas utilizando o endpoint de listagem.

Bug 2
Bug

Receita para menor de idade retorna erro interno.

Regra esperada

Menores de idade nao podem registrar receitas no sistema.

Cenário testado

Utilizada pessoa menor de idade existente no seed do sistema.

Realizada tentativa de cadastro de transacao do tipo receita.

Requisicao feita via endpoint de criacao de transacoes.

Resultado esperado

A API deveria rejeitar a operacao retornando erro de validacao (HTTP 400).

Resultado obtido

A API retorna erro HTTP 500 com a mensagem da regra de negocio.

Mensagem retornada:

Menores de 18 anos nao podem registrar receitas.

Evidência

Teste: requisicao POST via curl
Arquivo: transacao-menor-receita-500.json
Log/print: resposta da API salva na pasta de evidencias
Endpoint/Tela: POST /api/v1/Transacoes

Impacto

A regra de negocio existe, mas a API trata a situacao como erro interno do servidor.

Bug 3
Bug

Categoria de receita utilizada para despesa retorna erro interno.

Regra esperada

Categorias possuem finalidade definida (receita, despesa ou ambas) e devem ser utilizadas de acordo com essa finalidade.

Cenário testado

Selecionada uma categoria configurada como receita.

Tentativa de registrar uma transacao do tipo despesa.

Requisicao realizada via endpoint de criacao de transacoes.

Resultado esperado

A API deveria rejeitar a operacao retornando erro de validacao (HTTP 400).

Resultado obtido

A API retorna erro HTTP 500 com a mensagem da regra de negocio.

Mensagem retornada:

Nao e possivel registrar despesa em categoria de receita.

Evidência

Teste: requisicao POST via curl
Arquivo: transacao-categoria-invalida-500.json
Log/print: resposta da API salva na pasta de evidencias
Endpoint/Tela: POST /api/v1/Transacoes

Impacto

A validacao de regra existe no dominio, mas a API responde como erro interno em vez de erro de validacao.

Bug 4
Bug

Criacao de transacao valida retorna erro interno.

Regra esperada

Quando os dados informados sao validos, a API deve criar a transacao e retornar status de sucesso.

Cenário testado

Criada uma nova pessoa adulta chamada Carlos Teste.

Utilizada uma categoria de receita valida.

Tentativa de criar uma transacao de receita para essa pessoa.

Resultado esperado

A API deveria criar a transacao e retornar status HTTP 201.

Resultado obtido

A API retorna erro HTTP 500 ao tentar salvar a transacao.

Mensagem retornada:

An error occurred while saving the entity changes.

Evidência

Teste: requisicao POST via curl
Arquivo: transacao-carlos-valida.json
Log/print: resposta da API salva na pasta de evidencias
Endpoint/Tela: POST /api/v1/Transacoes

Impacto

Nao foi possivel registrar novas transacoes validas no sistema durante os testes.

Bug 5
Bug

Consulta de totais por pessoa apresentou inconsistencia apos exclusao de pessoa.

Regra esperada

Ao excluir uma pessoa, ela nao deve mais aparecer nas consultas relacionadas.

Cenário testado

Criada uma nova pessoa chamada Carlos Teste.

Realizado DELETE da pessoa pelo endpoint de pessoas.

Verificada a listagem de pessoas.

Verificada a consulta de totais por pessoa.

Resultado esperado

A pessoa excluida nao deveria mais aparecer nas consultas.

Resultado obtido

Durante a investigacao foi observado que a pessoa excluida ainda aparecia temporariamente na consulta de totais por pessoa.

Posteriormente a consulta voltou a apresentar apenas os registros restantes.

Evidência

Teste: chamadas GET realizadas via curl
Arquivo: totais-final.json
Log/print: respostas salvas na pasta de evidencias
Endpoint/Tela: GET /api/v1/Totais/pessoas

Impacto

Foi observada uma possivel inconsistência temporaria entre os endpoints de pessoas e a consulta de totais.

Observacao
O projeto utiliza cache na consulta de totais (classe TotaisQuery com IMemoryCache), o que pode estar relacionado ao comportamento observado.