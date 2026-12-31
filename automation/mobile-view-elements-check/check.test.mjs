import assert from 'node:assert/strict';
import { test } from 'node:test';

import { findMissingNames, findPageMismatches, readBlocks, readDeclaredNames } from './check.mjs';

const sdk = {
	files: new Set(['README.md', 'catalog/base-types.json']),
	headings: new Set(['Custom UI components']),
	names: new Set(['Column', 'CrtViewElement', 'bootstrapCrtModule', 'onInit', 'shrinkWrap']),
};
const manifest = { viewElements: [{ type: 'usr.Rating', inputs: ['value'], outputs: ['valueChange'] }] };

test('reads the code blocks by name', () => {
	const blocks = readBlocks('text\n```json page\n{}\n```\n```ts src/index.ts\nconst a = 1;\n```\n');
	assert.deepEqual([...blocks], [['page', '{}\n'], ['src/index.ts', 'const a = 1;\n']]);
});

test('accepts names the SDK has', () => {
	const article = 'Read `README.md` ("Custom UI components") and `catalog/base-types.json`, use `@CrtViewElement` and `onInit`, in a `Column` set `shrinkWrap: true`.';
	assert.deepEqual(findMissingNames(article, sdk), []);
});

test('reports a file, a section and a name the SDK does not have', () => {
	const article = 'Read `GUIDE.md`, `README.md` ("Styling"), use `@CrtWidget`, `onStart`, `Row`, `shrinkAll: true`.';
	assert.deepEqual(findMissingNames(article, sdk), ['file GUIDE.md', 'name CrtWidget', 'name onStart', 'name Row', 'name shrinkAll', 'README section "Styling"']);
});

test('reports a missing name written with a member or as a call', () => {
	assert.deepEqual(findMissingNames('Use `Column.min`, `Icons.star`, `onInit()` and `setState()`.', sdk), ['name Icons', 'name setState']);
});

test('reads declared names without the words of comments', () => {
	const declarations = '/** Replaces OldName. */\nexport declare class NewName {\n\tonInit(): void; // was onStart\n}\n';
	const names = readDeclaredNames(declarations);
	assert.ok(names.includes('NewName') && names.includes('onInit'));
	assert.ok(!names.includes('OldName') && !names.includes('onStart'));
});

test('does not read names inside code blocks', () => {
	assert.deepEqual(findMissingNames('```ts src/index.ts\n`CrtUnknown`\n```\n', sdk), []);
});

test('accepts a page fragment that sets declared inputs and outputs', () => {
	assert.deepEqual(findPageMismatches({ values: { type: 'usr.Rating', value: '$A', valueChange: {} } }, manifest), []);
});

test('reports an undeclared input and an unregistered type', () => {
	assert.deepEqual(findPageMismatches({ values: { type: 'usr.Rating', max: 5 } }, manifest), ['usr.Rating has no input or output max']);
	assert.deepEqual(findPageMismatches({ values: { type: 'usr.Other' } }, manifest), ['the module does not register usr.Other']);
});
