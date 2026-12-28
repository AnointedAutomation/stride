// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

// Scan every Stride test project and emit the Phase 1 audit project-by-project table (Markdown).
//
// Test project: a .csproj named *.Tests, .Tests.*, *.Regression or *.TestRunner.
// The script scans each test project and prints the live totals at the end of the run.
//
// Test method: an active (non-commented-out) [Fact] / [Theory] / [Test] / [TestMethod] /
// [DataTestMethod] attribute, with the method body found by brace matching over a source copy where
// comments and string literals (incl. C# raw strings) are masked.
//
// "Public type never named in a test": a public class/struct/interface/enum declared in the
// library the test project references (matched through the ProjectReference graph) whose simple
// name does not appear as a word in any test file other than its own declaration file. The test
// project's own fixture and test classes are not counted.
//
// Usage:
//   node scripts/audit_tests.js
//
// Prints a Markdown table to stdout. Paste the rows into docs/TEST_AUDIT.md section 4.

'use strict';

const fs = require('fs');
const path = require('path');
const { execSync } = require('child_process');

const root = process.cwd();

function isTestProject(csproj) {
  const base = path.basename(csproj, '.csproj');
  return /\.Tests($|\.)/.test(base) || /\.Regression$/.test(base) || /\.TestRunner$/.test(base);
}

const csprojs = execSync('git ls-files -- \'*.csproj\'', { cwd: root, encoding: 'utf8' })
  .split(/\r?\n/).filter(Boolean).map(p => path.join(root, p))
  .filter(isTestProject).sort();

// ---------- C# source masking ----------

function maskSource(text) {
  const out = [];
  const inComment = new Uint8Array(text.length);
  let i = 0, n = text.length;
  while (i < n) {
    const c = text[i], n2 = text[i + 1], n3 = text[i + 2];
    if (c === '/' && n2 === '*') {
      let j = text.indexOf('*/', i + 2);
      if (j === -1) j = n; else j += 2;
      for (let k = i; k < j; k++) { out.push(' '); inComment[k] = 1; }
      i = j; continue;
    }
    if (c === '/' && n2 === '/') {
      let j = text.indexOf('\n', i);
      if (j === -1) j = n;
      for (let k = i; k < j; k++) { out.push(' '); inComment[k] = 1; }
      i = j; continue;
    }
    // $@"..." / @"..." verbatim
    if ((c === '@' && n2 === '"') || (c === '$' && n2 === '@' && n3 === '"')) {
      const start = i; i += (c === '$' ? 3 : 2);
      while (i < n) {
        if (text[i] === '"' && text[i + 1] === '"') { i += 2; continue; }
        if (text[i] === '"') { i++; break; }
        i++;
      }
      for (let k = start; k < i; k++) out.push(' ');
      continue;
    }
    // raw string $"""...""" / $$"""...""" / """..."""
    const isRaw = (c === '"' && n2 === '"' && n3 === '"') ||
      (c === '$' && n2 === '$' && n3 === '"' && text[i + 3] === '"') ||
      (c === '$' && n2 === '"' && n3 === '"' && text[i + 3] === '"');
    if (isRaw) {
      let run = 3, j = i + (c === '$' && n2 === '$' ? 4 : 3);
      if (c === '$' && n2 === '$' && n3 === '"' && text[i + 3] === '"') j = i + 4;
      while (j < n && text[j] === '"') { j++; run++; }
      let end = n, k = j;
      while (k < n) {
        if (text[k] === '"') {
          let m = k;
          while (m < n && text[m] === '"') m++;
          if (m - k >= run) { end = m; break; }
          k = m;
        } else k++;
      }
      for (let x = i; x < end; x++) out.push(' ');
      i = end; continue;
    }
    // regular string "..." / char '...'
    if (c === '"' || c === '\'') {
      const endCh = c; let j = i + 1;
      while (j < n) {
        if (text[j] === '\\') { j += 2; continue; }
        if (text[j] === endCh) { j++; break; }
        j++;
      }
      for (let x = i; x < j; x++) out.push(' ');
      i = j; continue;
    }
    out.push(c); i++;
  }
  return { masked: out.join(''), inComment };
}

function listCs(dir) {
  const out = [];
  function walk(d) {
    let entries;
    try { entries = fs.readdirSync(d, { withFileTypes: true }); } catch (e) { console.error("warning: cannot read directory " + d + ": " + e.message); return; }
    for (const e of entries) {
      if (e.name === 'obj' || e.name === 'bin' || e.name === '.git') continue;
      const full = path.join(d, e.name);
      if (e.isDirectory()) walk(full);
      else if (e.name.endsWith('.cs')) out.push(full);
    }
  }
  walk(dir);
  return out;
}

const ATTRIBUTE_LIST = 'Fact|Theory|Test|TestMethod|DataTestMethod';
const ATTR_RE = new RegExp(`\\[(${ATTRIBUTE_LIST})\\b`, 'g');
const SKIP_RE = /\(\s*Skip\s*=/;
const ASSERT_RE = /\bAssert\b|\bAssertions\b|\.Should\(|Verify\(/;

function countBraces(start, masked) {
  let depth = 0, i = start;
  while (i < masked.length) {
    const ch = masked[i];
    if (ch === '{') depth++;
    else if (ch === '}') { depth--; if (depth === 0) return i + 1; }
    i++;
  }
  return -1;
}

function analyzeFile(text) {
  const { masked, inComment } = maskSource(text);
  const commentedOut = [];
  for (const line of text.split(/\r?\n/)) {
    if (/^\s*\/\//.test(line) && new RegExp(`\\[(?:${ATTRIBUTE_LIST})\\b`).test(line)) commentedOut.push(line);
  }
  const methods = [];
  ATTR_RE.lastIndex = 0;
  let m;
  while ((m = ATTR_RE.exec(masked)) !== null) {
    const start = m.index;
    if (inComment[start]) continue;
    const skipped = SKIP_RE.test(masked.slice(start, start + 60));
    let i = ATTR_RE.lastIndex, depth = 0, brace = -1;
    while (i < masked.length) {
      const ch = masked[i];
      if (ch === '(') { depth++; i++; continue; }
      if (ch === ')') { if (depth > 0) depth--; i++; continue; }
      if (depth === 0 && ch === '{') { brace = i; break; }
      i++;
    }
    let body = '';
    if (brace !== -1) {
      const end = countBraces(brace, masked);
      if (end !== -1) body = masked.slice(brace + 1, end - 1);
    }
    methods.push({ skipped, body });
  }
  return { commentedOut, methods };
}

// Minimal XML reader for .csproj files. The project reference graph decides which library a
// test project tests, so the XML is parsed instead of being guessed from project names.
function parseXml(text) {
  let i = 0;
  const n = text.length;
  function whitespace() { while (i < n && /\s/.test(text[i])) i++; }
  function element() {
    i++; // <
    let name = '';
    while (i < n && /[^\s/>]/.test(text[i])) { name += text[i]; i++; }
    const attrs = {};
    let selfClosing = false;
    while (i < n) {
      whitespace();
      if (text[i] === '>') { i++; break; }
      if (text[i] === '/' && text[i + 1] === '>') { i += 2; selfClosing = true; break; }
      let attrName = '';
      while (i < n && /[^\s=\/>]/.test(text[i])) { attrName += text[i]; i++; }
      whitespace();
      if (text[i] !== '=') throw new Error(`expected = in <${name}>`);
      i++;
      whitespace();
      const quote = text[i++];
      let value = '';
      while (i < n && text[i] !== quote) { value += text[i]; i++; }
      i++; // closing quote
      attrs[attrName] = value.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&apos;/g, "'").replace(/&amp;/g, '&');
    }
    const children = [];
    if (!selfClosing) {
      while (i < n) {
        if (text.startsWith('</', i)) {
          i += 2;
          let endName = '';
          while (i < n && text[i] !== '>') { endName += text[i]; i++; }
          i++; // >
          if (endName !== name) throw new Error(`mismatched </${endName}> in <${name}>`);
          break;
        }
        if (text.startsWith('<!--', i)) { const end = text.indexOf('-->', i + 4); i = end + 3; continue; }
        if (text.startsWith('<![CDATA[', i)) { const end = text.indexOf(']]>', i + 9); i = end + 3; continue; }
        if (text[i] === '<') { children.push(element()); continue; }
        const end = text.indexOf('<', i);
        i = end === -1 ? n : end;
      }
    }
    return { name, attrs, children };
  }
  function skipDeclaration() {
    if (text.startsWith('<!--', i)) { const end = text.indexOf('-->', i + 4); i = end + 3; return true; }
    if (text.startsWith('<?', i)) { const end = text.indexOf('?>', i + 2); i = end + 2; return true; }
    if (text.startsWith('<!', i)) { const end = text.indexOf('>', i + 2); i = end + 1; return true; }
    return false;
  }
  whitespace();
  while (skipDeclaration()) whitespace();
  return element();
}

function projectReferences(csprojPath) {
  const xml = parseXml(fs.readFileSync(csprojPath, 'utf8'));
  const includes = [];
  (function walk(el) {
    if (el.name === 'ProjectReference' && el.attrs.Include) includes.push(el.attrs.Include);
    for (const child of el.children) walk(child);
  })(xml);
  return includes
    .map((include) => path.resolve(path.dirname(csprojPath), include.replace(/\\/g, '/')))
    .filter((reference) => fs.existsSync(reference));
}

function isLibraryProject(csproj) {
  return !isTestProject(csproj) && path.basename(csproj) !== 'Stride.XunitRunner.csproj';
}

// The library under test: the referenced project named like the test project without ".Tests",
// resolved through the ProjectReference graph (transitively). An integration test over several
// libraries, or with no single library, reports none and zero unnamed types.
function testedLibrary(testCsproj) {
  const base = path.basename(testCsproj, '.csproj').replace(/\.Tests(\..*)?$/, '');
  const seen = new Set();
  const queue = [testCsproj];
  while (queue.length > 0) {
    const current = queue.pop();
    if (seen.has(current)) continue;
    seen.add(current);
    for (const reference of projectReferences(current)) queue.push(reference);
  }
  const libraries = [...seen].filter(isLibraryProject).sort();
  const exact = libraries.find((p) => path.basename(p, '.csproj') === base);
  if (exact) return exact;
  const related = libraries
    .map((p) => ({ p, name: path.basename(p, '.csproj') }))
    .filter(({ name }) => name.startsWith(base) || base.startsWith(name))
    .sort((a, b) => b.name.length - a.name.length || a.p.localeCompare(b.p));
  if (related.length > 0) return related[0].p;
  return libraries.length === 1 ? libraries[0] : null;
}

function publicTypes(projectDir) {
  // {name, file} for public class/struct/interface/enum declared in this project
  const types = [];
  const re = /\bpublic\s+(?:static\s+)?(?:partial\s+)?(?:class|struct|interface|enum)\s+([A-Za-z_][A-Za-z0-9_]*)|\b(?:static\s+)?(?:partial\s+)?public\s+(?:class|struct|interface|enum)\s+([A-Za-z_][A-Za-z0-9_]*)|\b(?:partial\s+)?(?:static\s+)?public\s+(?:class|struct|interface|enum)\s+([A-Za-z_][A-Za-z0-9_]*)/g;
  for (const f of listCs(projectDir)) {
    const { masked } = maskSource(fs.readFileSync(f, 'utf8'));
    re.lastIndex = 0;
    let t;
    while ((t = re.exec(masked)) !== null) {
      const name = t[1] || t[2] || t[3];
      types.push({ name, file: f });
    }
  }
  return types;
}

const projectFiles = new Map();
const allTestEntries = []; // {text, file} for cross-project name check
for (const csproj of csprojs) {
  const projectDir = path.dirname(csproj);
  const files = listCs(projectDir);
  projectFiles.set(projectDir, files);
  for (const f of files) allTestEntries.push({ text: fs.readFileSync(f, 'utf8'), file: f });
}

function nameAppearsInAnyTestExcept(name, exceptFile) {
  const re = new RegExp('\\b' + name.replace(/[.*+?^${}()|[\]\\]/g, '\\$&') + '\\b');
  for (const e of allTestEntries) {
    if (e.file === exceptFile) continue;
    if (re.test(e.text)) return true;
  }
  return false;
}

const rows = [];
for (const csproj of csprojs) {
  const projectDir = path.dirname(csproj);
  if (!projectFiles.has(projectDir)) throw new Error("missing project files entry for " + projectDir);
  const files = projectFiles.get(projectDir);
  const library = testedLibrary(csproj);
  let testMethods = 0, noAssert = 0, empty = 0, neverNamed = 0, skipped = 0, sleep = 0, commented = 0;
  for (const f of files) {
    const text = fs.readFileSync(f, 'utf8');
    const { commentedOut, methods } = analyzeFile(text);
    commented += commentedOut.length;
    for (const md of methods) {
      testMethods++;
      if (md.skipped) skipped++;
      const trimmed = md.body.replace(/\s/g, '');
      if (trimmed === '') { empty++; continue; }
      if (/Thread\.Sleep|Task\.Delay/.test(md.body)) sleep++;
      if (!ASSERT_RE.test(md.body)) noAssert++;
    }
  }
  // Public types of the library under test that no test names; the test project's own fixture
  // and test classes are not part of this count.
  const libraryDir = library ? path.dirname(library) : null;
  for (const pt of libraryDir ? publicTypes(libraryDir) : []) {
    if (!nameAppearsInAnyTestExcept(pt.name, pt.file)) neverNamed++;
  }
  rows.push({ project: path.basename(projectDir), library: library ? path.basename(library, '.csproj') : 'none',
    testMethods, noAssert, empty, neverNamed, skipped, sleep, commented });
}

const withTests = rows.filter(r => r.testMethods > 0);
const totals = withTests.reduce((a, b) => ({ testMethods: a.testMethods + b.testMethods,
  noAssert: a.noAssert + b.noAssert, empty: a.empty + b.empty, neverNamed: a.neverNamed + b.neverNamed,
  skipped: a.skipped + b.skipped, sleep: a.sleep + b.sleep, commented: a.commented + b.commented }),
  { testMethods: 0, noAssert: 0, empty: 0, neverNamed: 0, skipped: 0, sleep: 0, commented: 0 });

function pad(s, len) { s = String(s); return s + ' '.repeat(Math.max(0, len - s.length)); }

console.log('| Project | Library under test | Test methods | No direct assertion | Empty body | Public type never named | Skipped | Sleep-based | Commented-out |');
console.log('|---|---|---|---|---|---|---|---|---|');
for (const r of withTests) {
  console.log(`| ${pad(r.project, 28)} | ${pad(r.library, 28)} | ${pad(r.testMethods, 13)} | ${pad(r.noAssert, 20)} | ${pad(r.empty, 11)} | ${pad(r.neverNamed, 23)} | ${pad(r.skipped, 8)} | ${pad(r.sleep, 12)} | ${pad(r.commented, 14)} |`);
}
console.log(`| ${pad('TOTAL', 28)} | ${pad('', 28)} | ${pad(totals.testMethods, 13)} | ${pad(totals.noAssert, 20)} | ${pad(totals.empty, 11)} | ${pad(totals.neverNamed, 23)} | ${pad(totals.skipped, 8)} | ${pad(totals.sleep, 12)} | ${pad(totals.commented, 14)} |`);

console.log(`\nScan command: node scripts/audit_tests.js`);
console.log(`Test projects scanned: ${rows.length} (${withTests.length} with at least one test method)`);
