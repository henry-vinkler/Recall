// @ts-check
import withNuxt from './.nuxt/eslint.config.mjs'

export default withNuxt({
  rules: {
    'vue/no-multiple-template-root': 'off',
    'vue/max-attributes-per-line': ['error', { singleline: 3 }],
    'vue/singleline-html-element-content-newline': 'off',
    '@stylistic/arrow-parens': ['warn', 'as-needed'],
    '@stylistic/operator-linebreak': ['error', 'before', { overrides: { '=': 'after' } }],
    '@stylistic/operator-linebreak': [
      'error',
      'before',
      { overrides: { '=': 'after', '&&': 'after', '||': 'after' } }
    ],
    '@typescript-eslint/no-unused-vars': ['warn', { varsIgnorePattern: 'props' }]
  }
})
