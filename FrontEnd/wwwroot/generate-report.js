const eslintHtmlReporter = require('eslint-html-reporter'); // Import the whole object
const fs = require('fs');
const path = require('path');

// Determine the correct generate function reference
const generate = eslintHtmlReporter.generate || eslintHtmlReporter.default.generate || eslintHtmlReporter;

// Ensure eslint_output.json exists from running 'npm run lint' or 'eslint .' first
const resultsJson = fs.readFileSync(path.resolve(__dirname, 'eslint_output.json'), 'utf-8');
const results = JSON.parse(resultsJson);

const outputFile = path.resolve(__dirname, 'report_dashboard.html');

// Generate the report using the correct function
const reportHtml = generate(results, {
    // You can add options here if needed later
});

// Write the report to the output file
fs.writeFileSync(outputFile, reportHtml);

console.log(`Successfully generated HTML report at: ${outputFile}`);
