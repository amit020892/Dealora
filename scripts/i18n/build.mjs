import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { spawnSync } from 'node:child_process';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const customerRoot = path.join(root, 'src', 'web', 'dealora-customer');
const localeDir = path.join(customerRoot, 'src', 'assets', 'i18n');
const locales = ['en', 'hi', 'ja', 'vi', 'id'];
const sync = process.argv.includes('--sync');
const validateOnly = process.argv.includes('--validate-only');

function readLocale(locale) {
  const file = path.join(localeDir, locale + '.json');
  if (!fs.existsSync(file)) throw new Error('Missing translation file: ' + file);
  return { file, data: JSON.parse(fs.readFileSync(file, 'utf8')) };
}

const source = readLocale('en').data;
const sourceKeys = Object.keys(source).sort();
const errors = [];
for (const locale of locales.filter(x => x !== 'en')) {
  const { file, data } = readLocale(locale);
  const missing = sourceKeys.filter(key => !(key in data));
  const extra = Object.keys(data).filter(key => !(key in source));
  if (sync && missing.length) {
    for (const key of missing) data[key] = source[key];
    fs.writeFileSync(file, JSON.stringify(data, null, 2) + '\\n', 'utf8');
    console.log(locale + ': added ' + missing.length + ' untranslated key(s) using English fallback.');
  } else if (missing.length) errors.push(locale + ': missing keys: ' + missing.join(', '));
  if (extra.length) errors.push(locale + ': unknown keys: ' + extra.join(', '));
}
if (errors.length) {
  console.error('Translation validation failed:\\n' + errors.join('\\n'));
  process.exit(1);
}
console.log('Translation files validated: ' + locales.join(', '));
if (validateOnly) process.exit(0);

const command = process.platform === 'win32' ? 'npm.cmd' : 'npm';
for (const app of ['dealora-customer', 'dealora-admin', 'dealora-partner']) {
  const cwd = path.join(root, 'src', 'web', app);
  console.log('Building ' + app + ' from ' + path.relative(root, cwd));
  const result = spawnSync(command, ['run', 'build'], { cwd, stdio: 'inherit', shell: process.platform === 'win32' });
  if (result.status !== 0) process.exit(result.status ?? 1);
}
console.log('All three independent Dealora web applications built successfully.');
