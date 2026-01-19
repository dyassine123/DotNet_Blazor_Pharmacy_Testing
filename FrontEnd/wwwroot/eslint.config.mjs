// Inside your wwwroot/eslint.config.mjs file:

import js from "@eslint/js";
import globals from "globals";
import { defineConfig } from "eslint/config";

export default defineConfig([
    {
        // Add the generate-report.js file to the ignore list
        ignores: ["lib/**", "generate-report.js"]
    },
    {
        files: ["**/*.{js,mjs,cjs}"],
        plugins: { js },
        extends: ["js/recommended"],
        languageOptions: {
            // Make sure you still have this if you didn't fix the code itself
            globals: {
                ...globals.browser,
                bootstrap: 'writable'
            }
        }
    },
    { files: ["**/*.js"], languageOptions: { sourceType: "script" } },
]);
