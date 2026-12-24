import { writeFileSync } from 'node:fs';
const apiUrl = (process.env.DEALORA_API_URL ?? '').trim().replace(/\/$/, '');
writeFileSync('src/assets/config.js', 'globalThis.DEALORA_API_URL = ' + JSON.stringify(apiUrl) + ';\n', 'utf8');
console.log(apiUrl ? 'Configured Dealora API URL.' : 'Configured static/demo mode (no API URL).');
