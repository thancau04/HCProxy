module.exports = {
  root: true,
  env: {
    node: true,
    browser: true, // Hỗ trợ API trình duyệt như navigator
    'vue/setup-compiler-macros': true, // Hỗ trợ defineProps, defineEmits
  },
  extends: [
    'eslint:recommended',
    'plugin:vue/vue3-recommended', // Hỗ trợ Vue 3
  ],
  parserOptions: {
    parser: '@babel/eslint-parser',
    sourceType: 'module', // Hỗ trợ ES Modules
    requireConfigFile: false, // Không yêu cầu babel.config.js
  },
  plugins: ['vue'], // Thêm plugin vue
  rules: {
    'vue/valid-v-slot': 'off', // Tắt rule valid-v-slot
    'vue/multi-word-component-names': [
      'error',
      {
        ignores: ['App'], // Cho phép component App
      },
    ],
    'no-unused-vars': 'off', // Tắt rule mặc định
    'vue/no-unused-vars': 'error', // Bật rule Vue để kiểm tra props trong template
    'no-undef': 'error', // Bật lại no-undef
  },
};