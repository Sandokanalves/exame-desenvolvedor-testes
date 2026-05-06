import { test, expect } from '@playwright/test';

test.describe('Fluxo de Finanças - Categorias e Validações', () => {
  test('Deve cadastrar uma nova categoria de despesa com sucesso', async ({
    page,
  }) => {
    await page.goto('http://localhost:5173/categorias');

    await page.getByRole('button', { name: /Nova Categoria/i }).click();

    await page.getByPlaceholder('Digite a descrição').fill('Aluguel');

    await page.getByLabel(/Finalidade/i).selectOption({ label: 'Despesa' });

    await page.getByRole('button', { name: 'Salvar' }).click();

    await expect(page.getByText('Categoria salva com sucesso!')).toBeVisible();
  });

  test('Deve validar erro de regra de negócio: Receita para Menor de Idade', async ({
    page,
  }) => {
    await page.goto('http://localhost:5173/transacoes');

    await page.getByRole('button', { name: /Nova Transação/i }).click();

    const inputPessoa = page.getByPlaceholder('Selecione uma pessoa');
    await inputPessoa.fill('Joãozinho');
    await page.getByRole('option', { name: 'Joãozinho' }).click();

    await page.getByPlaceholder('Digite o valor').fill('100.00');
    await page.getByLabel(/Tipo/i).selectOption('Receita');

    await page.getByRole('button', { name: 'Salvar' }).click();

    await expect(
      page.getByText(/Menores de 18 anos não podem possuir receitas/i),
    ).toBeVisible();
  });
});
