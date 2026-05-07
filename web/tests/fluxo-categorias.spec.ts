import { test, expect } from '@playwright/test';

test.describe('Fluxo de Finanças - Categorias e Validações', () => {
  // Aumenta o tempo de espera global para lidar com o Docker
  test.slow();

  test('Deve validar erro de regra de negócio: Receita para Menor de Idade', async ({
    page,
  }) => {
    // 1. Vai para a Home (evita erro de carregar rota direto)
    await page.goto('http://localhost:5173/');

    // 2. Clica no link/menu de Transações (ajuste o texto se for diferente no seu menu)
    await page.getByRole('link', { name: /Transações/i }).click();

    // 3. Inicia o cadastro
    await page.getByRole('button', { name: /Nova Transação/i }).click();

    // 4. Preenche os campos com esperas explícitas
    const inputPessoa = page.getByPlaceholder(/Selecione uma pessoa/i);
    await inputPessoa.waitFor({ state: 'visible' });
    await inputPessoa.fill('Joãozinho');

    // Aguarda a opção aparecer e clica
    await page.getByRole('option').first().click();

    await page.getByPlaceholder(/valor/i).fill('100.00');

    // Seleciona o Tipo
    await page.locator('select').selectOption({ label: 'Receita' });

    // 5. Salva e valida
    await page.getByRole('button', { name: /Salvar/i }).click();

    // Validação flexível: procura por qualquer texto que contenha "menor" ou "18"
    await expect(page.locator('body')).toContainText(/menor/i, {
      timeout: 10000,
    });
  });
});
