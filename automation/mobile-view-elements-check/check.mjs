// Checks guidance/mcp/guides/platform/mobile/view-elements.md against the @creatio/mobile-common version it names:
// the example builds, the page fragment fits the built manifest, and every file, README section and API it names exists.
// Usage: node automation/mobile-view-elements-check/check.mjs [path to a .tgz of @creatio/mobile-common]
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ARTICLE = 'guidance/mcp/guides/platform/mobile/view-elements.md';
const PACKAGE = '@creatio/mobile-common';
const PAGE_BLOCK = 'page';

const repositoryRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');

export function readBlocks(article) {
	return new Map([...article.matchAll(/^```\w+ (\S+)\n([\s\S]*?)^```$/gm)].map(([, name, code]) => [name, code]));
}

export function findMissingNames(article, { files, headings, names }) {
	const prose = article.replace(/^```[\s\S]*?^```$/gm, '');
	const quoted = [...prose.matchAll(/`([^`\n]+)`/g)].map(([, text]) => text);
	const missing = [];
	for (const text of new Set(quoted)) {
		const file = text.replace(`node_modules/${PACKAGE}/`, '');
		if (/^(catalog\/[\w-]+\.json|[A-Z_]+\.md|index\.d\.ts)$/.test(file) && !files.has(file)) {
			missing.push(`file ${file}`);
		}
		const quotedName = text.replace(/^@|: \S+$|\(\)$/g, '');
		for (const name of /^[A-Z]\w*\.\w+$/.test(quotedName) ? quotedName.split('.') : [quotedName]) {
			if (/^([A-Z]\w*[a-z]\w*|[a-z]+[A-Z]\w*)$/.test(name) && !NOT_SDK_NAMES.has(name) && !names.has(name)) {
				missing.push(`name ${name}`);
			}
		}
	}
	for (const [, heading] of prose.matchAll(/`README\.md`[^.\n]*?\("([^"]+)"\)/g)) {
		if (!headings.has(heading)) {
			missing.push(`README section "${heading}"`);
		}
	}
	return missing;
}

// Names in the article that belong to Creatio, clio or the example, not to the SDK.
const NOT_SDK_NAMES = new Set(['EnableMobileSDK', 'customComponents', 'valueChange', 'viewConfigDiff']);

export function findPageMismatches(page, manifest) {
	const { type, ...values } = page.values;
	const element = manifest.viewElements.find((item) => item.type === type);
	if (element === undefined) {
		return [`the module does not register ${type}`];
	}
	const declared = new Set([...element.inputs, ...element.outputs]);
	return Object.keys(values).filter((key) => !declared.has(key)).map((key) => `${type} has no input or output ${key}`);
}

export function readDeclaredNames(declarations) {
	return declarations.replace(/\/\*[\s\S]*?\*\/|\/\/.*$/gm, '').match(/\b\w+\b/g) ?? [];
}

function describePackage(directory) {
	const read = (file) => readFileSync(path.join(directory, file), 'utf8');
	const catalogFiles = readdirSync(path.join(directory, 'catalog')).map((file) => `catalog/${file}`);
	const catalogs = catalogFiles.map((file) => JSON.parse(read(file)));
	return {
		files: new Set([...readdirSync(directory), ...catalogFiles]),
		headings: new Set([...read('README.md').matchAll(/^#+ (.+)$/gm)].map(([, text]) => text.trim())),
		names: new Set([
			...readDeclaredNames(read('index.d.ts')),
			...catalogs.flatMap(({ primitives = {}, classes = {}, enums = {} }) => [primitives, classes, enums].flatMap(Object.keys)),
			...catalogs.flatMap(({ primitives = {} }) => Object.values(primitives).flatMap(({ props = {} }) => Object.keys(props))),
		]),
	};
}

function run(command, args, cwd) {
	execFileSync(command, args, { cwd, stdio: 'inherit', shell: process.platform === 'win32' });
}

function main(localPackage) {
	const article = readFileSync(path.join(repositoryRoot, ARTICLE), 'utf8').replaceAll('\r\n', '\n');
	const blocks = readBlocks(article);
	const absent = ['package.json', PAGE_BLOCK].filter((name) => !blocks.has(name));
	if (absent.length > 0) {
		throw new Error(`the article has no code block named: ${absent.join(', ')}`);
	}
	const project = mkdtempSync(path.join(tmpdir(), 'mobile-view-elements-'));
	try {
		for (const [name, code] of blocks) {
			if (name === PAGE_BLOCK) {
				continue;
			}
			mkdirSync(path.dirname(path.join(project, name)), { recursive: true });
			writeFileSync(path.join(project, name), code);
		}
		if (localPackage !== undefined) {
			const file = path.join(project, 'package.json');
			const json = JSON.parse(readFileSync(file, 'utf8'));
			json.dependencies[PACKAGE] = `file:${path.resolve(localPackage).replaceAll('\\', '/')}`;
			writeFileSync(file, JSON.stringify(json));
		}
		run('npm', ['install', '--ignore-scripts', '--no-audit', '--no-fund'], project);
		run('npm', ['run', 'build'], project);

		const output = path.join(project, 'out/mobile');
		const manifests = readdirSync(output).map((name) => path.join(output, name, 'module-manifest.json')).filter(existsSync);
		if (manifests.length !== 1) {
			throw new Error(`the build wrote ${manifests.length} manifests, expected 1`);
		}
		const problems = [
			...findPageMismatches(JSON.parse(blocks.get(PAGE_BLOCK)), JSON.parse(readFileSync(manifests[0], 'utf8'))),
			...findMissingNames(article, describePackage(path.join(project, 'node_modules', PACKAGE)))
				.map((name) => `${PACKAGE} has no ${name}`),
		];
		if (problems.length > 0) {
			throw new Error(problems.join('\n'));
		}
		console.log(`${ARTICLE}: the example builds and every name exists.`);
	} finally {
		rmSync(project, { recursive: true, force: true });
	}
}

if (process.argv[1] !== undefined && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
	try {
		main(process.argv[2]);
	} catch (error) {
		console.error(`::error file=${ARTICLE}::${error.message.replaceAll('\n', '%0A')}`);
		process.exitCode = 1;
	}
}
