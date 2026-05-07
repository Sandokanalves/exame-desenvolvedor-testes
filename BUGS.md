🐞 Relatório de Bugs e Melhorias - MinhasFinanças
Este documento detalha as inconsistências técnicas e vulnerabilidades de regra de negócio identificadas durante o desenvolvimento da suíte de testes.

1. Falhas de Regra de Negócio (Severity: High)
   🔴 Inconsistência entre Tipo de Transação e Categoria: O sistema permite que uma transação do tipo Receita seja vinculada a uma categoria cuja finalidade é Despesa.

Impacto: Relatórios financeiros e cálculos de saldo podem ser corrompidos.

🔴 Falta de Validação de Idade na Persistência: Embora a regra dite que menores de idade não podem ter receitas, o sistema aceita a criação do objeto se as propriedades forem setadas individualmente via Reflection ou manipulação de estado interna, sem um método de validação que bloqueie a persistência no domínio.

2. Falhas de Infraestrutura e Persistência (Severity: Medium)
   🟡 Ausência de Configuração de Cascade Delete Explícita: No MinhasFinancasDbContext, não há configuração via Fluent API para o relacionamento entre Pessoa e Transações.

Risco: Erros de chave estrangeira (FK Constraint) ao excluir pessoas com histórico.

🟡 Exposição de IDs Sequenciais: O uso de int autoincremento permite a dedução do volume de dados por agentes externos. Recomendação: Migrar para Guid.

3. Observações de Código (Code Smell)
   ⚪ Cache no TotaisQuery: O tempo fixo de 1 minuto sem invalidação manual pode exibir dados obsoletos após uma exclusão, gerando desconfiança na precisão do sistema.

⚪ Encapsulamento Frágil: O uso de internal set em propriedades críticas de domínio exigiu o uso de Reflection na suíte de testes para garantir a cobertura sem alterar o código original.

4.  Infraestrutura de Testes (Resolvido)

- **Bug de Permissão EPERM (OneDrive):** O Playwright apresentava erro de permissão ao tentar manipular a pasta `test-results` dentro de diretórios sincronizados pelo OneDrive.
- **Solução:** Configurado `outputDir` no `playwright.config.ts` para um diretório temporário local (`C:/temp/playwright-results`), garantindo a execução estável da suíte de testes.
- **Timeouts em Ambiente Docker:** Identificada latência no carregamento do front-end rodando via container. Foi aplicado o uso de `test.slow()` e esperas de estado (`waitFor`) para aumentar a resiliência dos testes E2E.
