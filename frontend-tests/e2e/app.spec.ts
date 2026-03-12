import { test, expect } from "@playwright/test";

test("deve abrir a aplicacao e exibir navegacao principal", async ({ page }) => {
  await page.goto("/");

  await expect(
    page.getByRole("link", { name: "Categorias" }).first()
  ).toBeVisible();

  await expect(
    page.getByRole("link", { name: "Pessoas" }).first()
  ).toBeVisible();
});
