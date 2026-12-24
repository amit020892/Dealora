import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { spawnSync } from 'node:child_process';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const webRoot = path.join(root, 'src', 'web', 'dealora-customer');
const localeDir = path.join(webRoot, 'src', 'assets', 'i18n');
const locales = ['en', 'hi', 'ja', 'vi', 'id'];
const sync = process.argv.includes('--sync');

function readLocale(locale) {
  const file = path.join(localeDir, locale + '.json');
  if (!fs.existsSync(file)) throw new Error('Missing translation file: ' + file);
  return { file, data: JSON.parse(fs.readFileSync(file, 'utf8')) };
}

const source = readLocale('en').data;
const sourceKeys = Object.keys(source).sort();
let errors = [];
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
if (process.argv.includes('--validate-only')) process.exit(0);
console.log('Building all Dealora Angular portals...');
const command = process.platform === 'win32' ? 'npm.cmd' : 'npm';
const result = spawnSync(command, ['run', 'build:all'], { cwd: webRoot, stdio: 'inherit', shell: process.platform === 'win32' });
process.exit(result.status ?? 1);
