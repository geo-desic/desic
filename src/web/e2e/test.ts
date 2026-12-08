import { AxeBuilder } from '@axe-core/playwright'
import { test as base, expect, type Page } from '@playwright/test'

export { expect }

// every test also fails if the frontend has an unhandled error, or needs something that the Content-Security-Policy blocks
export const test = base.extend<{ noErrors: void }>({
  noErrors: [
    async ({ page }, runTest) => {
      const errors: string[] = []
      page.on('pageerror', (error) => errors.push(error.message))
      page.on('console', (message) => {
        if (message.text().includes('Content Security Policy')) errors.push(message.text())
      })
      await runTest()
      expect(errors).toEqual([])
    },
    { auto: true },
  ],
})

export async function expectAccessible(page: Page) {
  for (const colorScheme of ['light', 'dark'] as const) {
    await page.emulateMedia({ colorScheme })
    const { violations } = await new AxeBuilder({ page }).analyze()
    expect(violations, colorScheme).toEqual([])
  }
}
