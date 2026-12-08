#!/usr/bin/env node
/**
 * Builds Janus Postman collection + Bruno folder from openapi-v1.json.
 * Run: node build-collections.mjs [--fetch]
 */
import { execSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import crypto from "node:crypto";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const repoPostman = __dirname;
const brunoRoot = path.join(repoPostman, "..", "bruno", "Janus");
const openApiPath = path.join(repoPostman, "openapi-v1.json");
const postmanOut = path.join(repoPostman, "Janus.postman_collection.json");
const postmanEnvOut = path.join(repoPostman, "Janus-Local.postman_environment.json");
const rawPostman = path.join(repoPostman, ".generated-raw.postman.json");

const BASE_URL_DEFAULT = "https://localhost:7001";
const API_VERSION = "v1";
const API_KEY = "mobile-app-sample-key-1";

const PARAM_DOCS = {
  ledgerId: "Workspace ledger id (UUID). Auto-set from POST /ledgers or list response.",
  accountId: "Account id within the ledger.",
  assetId: "Asset id within the ledger.",
  obligationId: "Obligation id within the ledger.",
  transactionId: "Ledger transaction id.",
  userId: "Platform user id (UUID). Auto-set from register or GET /users/me.",
  categoryId: "Transaction category id.",
  tagId: "Transaction tag id.",
  budgetPeriodId: "Budget period id.",
  envelopeId: "Budget envelope id.",
  goalId: "Savings goal id.",
  installmentId: "Installment id within a plan.",
  importId: "Import session id.",
  version: "API version route segment (usually v1).",
};

const COLLECTION_PREREQUEST = [
  "// Janus — collection pre-request",
  "pm.request.headers.upsert({ key: 'X-API-Key', value: pm.collectionVariables.get('apiKey') });",
  "pm.request.headers.upsert({ key: 'Accept-Language', value: 'en-US' });",
  "pm.request.headers.upsert({ key: 'Idempotency-Key', value: pm.variables.replaceIn('{{$guid}}') });",
  "const uid = pm.collectionVariables.get('userId');",
  "if (uid) { pm.request.headers.upsert({ key: 'X-User-Id', value: uid }); }",
  "else { pm.request.headers.remove('X-User-Id'); }",
].join("\n");

const TEST_REGISTER = [
  "if (pm.response.code === 201) {",
  "  const body = pm.response.json();",
  "  const id = body?.data?.id;",
  "  if (id) { pm.collectionVariables.set('userId', id); pm.environment.set('userId', id); }",
  "}",
].join("\n");

const TEST_GET_ME = [
  "if (pm.response.code === 200) {",
  "  const id = pm.response.json()?.data?.id;",
  "  if (id) { pm.collectionVariables.set('userId', id); pm.environment.set('userId', id); }",
  "}",
].join("\n");

const TEST_CREATE_LEDGER = [
  "if (pm.response.code === 201) {",
  "  const id = pm.response.json()?.data?.id;",
  "  if (id) { pm.collectionVariables.set('ledgerId', id); pm.environment.set('ledgerId', id); }",
  "}",
].join("\n");

function fetchOpenApi() {
  const url = `${BASE_URL_DEFAULT}/swagger/v1/swagger.json`;
  console.log("Fetching", url);
  execSync(
    `curl -sk "${url}" -o "${openApiPath}"`,
    { stdio: "inherit", shell: true },
  );
}

function ensureRegisterPath(spec) {
  if (spec.paths["/api/v1/users/register"]) return;
  spec.paths["/api/v1/users/register"] = {
    post: {
      tags: ["Users"],
      summary: "Register platform user",
      description:
        "Creates a new user (IDN-01). No session required; use API key only. Returns profile including `id` for Development `X-User-Id`.",
      operationId: "RegisterUser",
      requestBody: {
        required: true,
        content: {
          "application/json": {
            schema: {
              type: "object",
              required: ["displayName"],
              properties: {
                displayName: {
                  type: "string",
                  description: "Name shown in the product UI.",
                },
                email: {
                  type: "string",
                  format: "email",
                  description: "Unique email (optional if phone is set).",
                },
                phone: {
                  type: "string",
                  description: "E.164 phone (optional if email is set).",
                },
                preferredLocale: {
                  type: "string",
                  description: "BCP-47 locale: fa-IR or en-US.",
                  default: "fa-IR",
                },
              },
            },
          },
        },
      },
      responses: {
        "201": { description: "User created." },
        "409": { description: "Email or phone already registered." },
      },
    },
  };
}

function runOpenApiConverter() {
  fs.writeFileSync(openApiPath, JSON.stringify(JSON.parse(fs.readFileSync(openApiPath, "utf8")), null, 0));
  const cmd = `npx --yes openapi-to-postmanv2 -s "${openApiPath}" -o "${rawPostman}" -p -O folderStrategy=Tags,includeAuthInfoInExample=false`;
  execSync(cmd, { stdio: "inherit", cwd: repoPostman, shell: true });
}

function slugify(name) {
  return name
    .replace(/[<>:"/\\|?*]/g, "")
    .replace(/\s+/g, " ")
    .trim()
    .slice(0, 120);
}

function buildRawUrl(pathSegments) {
  const parts = pathSegments.map((p) => {
    const s = typeof p !== "string" ? String(p) : p;
    if (s.startsWith(":")) return `{{${s.slice(1)}}}`;
    return s;
  });
  return `{{baseUrl}}/api/{{apiVersion}}/${parts.join("/")}`;
}

function stripApiVersionPrefix(segments) {
  if (segments[0] === "api" && (segments[1] === "v1" || segments[1] === "v1.0" || segments[1] === "1.0")) {
    return segments.slice(2);
  }
  if (segments[0] === "api") return segments.slice(1);
  return segments;
}

function enrichVariable(v) {
  if (!v.description || (typeof v.description === "object" && !v.description.content)) {
    const doc = PARAM_DOCS[v.key] ?? `Path or query parameter: ${v.key}`;
    v.description = { content: doc, type: "text/plain" };
  }
  if (v.key === "ledgerId") v.value = "{{ledgerId}}";
}

function operationForItem(openapi, item) {
  const req = item.request;
  if (!req?.url?.path) return null;
  const segs = stripApiVersionPrefix([...req.url.path]);
  const pathKey =
    "/api/v1/" +
    segs
      .map((s) => (String(s).startsWith(":") ? `{${String(s).slice(1)}}` : s))
      .join("/");
  const method = (req.method || "get").toLowerCase();
  return openapi.paths[pathKey]?.[method] ?? null;
}

function postmanDescription(text) {
  if (!text) return undefined;
  return { content: text, type: "text/markdown" };
}

function transformPostmanItem(item, openapi, parentFolder = "") {
  if (item.item) {
    const folderName = item.name || "Folder";
    item.description = postmanDescription(
      item.description?.content ||
        `**${folderName}** — Janus API endpoints grouped by OpenAPI tag.`,
    );
    for (const child of item.item) transformPostmanItem(child, openapi, folderName);
    return;
  }

  const req = item.request;
  if (!req) return;

  delete item.response;

  const op = operationForItem(openapi, item);
  const summary = op?.summary || item.name;
  const desc = [
    op?.description || "",
    "",
    `**Folder:** ${parentFolder}`,
    `**Method:** ${req.method}`,
    op?.operationId ? `**Operation:** \`${op.operationId}\`` : "",
  ]
    .filter(Boolean)
    .join("\n");
  item.description = postmanDescription(desc || summary);
  if (req.description && typeof req.description === "object") {
    req.description = postmanDescription(desc || summary);
  }

  let pathSegs = req.url.path ? [...req.url.path] : [];
  pathSegs = stripApiVersionPrefix(pathSegs);
  pathSegs = pathSegs.map((p) => {
    const s = String(p);
    return s.startsWith(":") ? `{{${s.slice(1)}}}` : s;
  });

  req.url = {
    raw: buildRawUrl(pathSegs),
    host: ["{{baseUrl}}"],
    path: ["api", "{{apiVersion}}", ...pathSegs],
  };

  if (req.url.variable) {
    for (const v of req.url.variable) enrichVariable(v);
  }

  if (op?.parameters?.length) {
    const table = op.parameters
      .map(
        (p) =>
          `| \`${p.name}\` | ${p.in} | ${p.required ? "yes" : "no"} | ${(p.description || PARAM_DOCS[p.name] || `${p.in} parameter.`).replace(/\|/g, "/")} |`,
      )
      .join("\n");
    const full = `${desc}\n\n### Parameters\n| Name | In | Required | Description |\n|------|-----|----------|-------------|\n${table}`;
    item.description = postmanDescription(full);
    if (req.description) req.description = postmanDescription(full);

    for (const p of op.parameters) {
      if (p.in === "query" && req.url.query) {
        const q = req.url.query.find((x) => x.key === p.name);
        if (q) {
          q.description = postmanDescription(
            p.description || PARAM_DOCS[p.name] || `Query parameter ${p.name}.`,
          );
        }
      }
      if (p.in === "path" && req.url.variable) {
        const v = req.url.variable.find((x) => x.key === p.name);
        if (v) {
          v.value = `{{${p.name}}}`;
          v.description = postmanDescription(
            p.description || PARAM_DOCS[p.name] || `Path parameter ${p.name}.`,
          );
        }
      }
    }
  }

  const rawPath = "/" + pathSegs.join("/");
  if (rawPath.endsWith("/users/register") && req.method === "POST") {
    item.event = item.event || [];
    item.event.push({
      listen: "test",
      script: { type: "text/javascript", exec: TEST_REGISTER.split("\n") },
    });
  }
  if (rawPath === "/users/me" && req.method === "GET") {
    item.event = item.event || [];
    item.event.push({
      listen: "test",
      script: { type: "text/javascript", exec: TEST_GET_ME.split("\n") },
    });
  }
  if (rawPath === "/ledgers" && req.method === "POST") {
    item.event = item.event || [];
    item.event.push({
      listen: "test",
      script: { type: "text/javascript", exec: TEST_CREATE_LEDGER.split("\n") },
    });
  }
}

function buildPostman(openapi) {
  const collection = JSON.parse(fs.readFileSync(rawPostman, "utf8"));

  collection.info.name = "Janus API";
  collection.info.description = postmanDescription(`# Janus API

Local/development collection generated from OpenAPI.

## Variables
| Variable | Description |
|----------|-------------|
| \`baseUrl\` | API origin (default ${BASE_URL_DEFAULT}) |
| \`apiVersion\` | URL segment (\`${API_VERSION}\`) |
| \`apiKey\` | \`X-API-Key\` header |
| \`userId\` | Auto-set after **Register** or **GET /users/me** |
| \`ledgerId\` | Auto-set after **POST /ledgers** |

## Headers (collection pre-request)
- \`X-API-Key\`, \`Accept-Language: en-US\`, fresh \`Idempotency-Key\` each request
- \`X-User-Id\` when \`userId\` is set

Regenerate: \`node solutionItem/postman/build-collections.mjs\``);

  collection.variable = [
    {
      key: "baseUrl",
      value: BASE_URL_DEFAULT,
      description: "Scheme + host + port of Janus API.",
    },
    {
      key: "apiVersion",
      value: API_VERSION,
      description: "API version route segment (v1).",
    },
    {
      key: "apiKey",
      value: API_KEY,
      description: "Client API key sent as X-API-Key.",
    },
    {
      key: "userId",
      value: "",
      description: "Platform user GUID; auto-set from register / users/me.",
    },
    {
      key: "ledgerId",
      value: "",
      description: "Active ledger GUID; auto-set from POST /ledgers.",
    },
  ];

  collection.auth = {
    type: "apikey",
    apikey: [
      { key: "key", value: "X-User-Id", type: "string" },
      { key: "value", value: "{{userId}}", type: "string" },
      { key: "in", value: "header", type: "string" },
    ],
  };

  collection.event = [
    {
      listen: "prerequest",
      script: { type: "text/javascript", exec: COLLECTION_PREREQUEST.split("\n") },
    },
  ];

  for (const root of collection.item) transformPostmanItem(root, openapi);

  fs.writeFileSync(postmanOut, JSON.stringify(collection, null, 2), "utf8");

  const env = {
    id: "janus-local-env",
    name: "Janus - Local",
    values: [
      { key: "baseUrl", value: BASE_URL_DEFAULT, type: "default", enabled: true },
      { key: "apiVersion", value: API_VERSION, type: "default", enabled: true },
      { key: "apiKey", value: API_KEY, type: "default", enabled: true },
      { key: "userId", value: "", type: "default", enabled: true },
      { key: "ledgerId", value: "", type: "default", enabled: true },
    ],
    _postman_variable_scope: "environment",
    _postman_exported_at: new Date().toISOString(),
    _postman_exported_using: "build-collections.mjs",
  };
  fs.writeFileSync(postmanEnvOut, JSON.stringify(env, null, 2), "utf8");
  console.log("Wrote", postmanOut);
}

function bruEscapeDoc(text) {
  return (text || "").replace(/`/g, "'");
}

function writeBrunoFile(filePath, content) {
  fs.mkdirSync(path.dirname(filePath), { recursive: true });
  fs.writeFileSync(filePath, content, "utf8");
}

function buildBruno(openapi) {
  if (fs.existsSync(brunoRoot)) {
    fs.rmSync(brunoRoot, { recursive: true, force: true });
  }
  fs.mkdirSync(brunoRoot, { recursive: true });

  writeBrunoFile(
    path.join(brunoRoot, "collection.bru"),
    `meta {
  name: Janus API
  type: collection
}

headers {
  X-API-Key: {{apiKey}}
  Accept-Language: en-US
}

script:pre-request {
  const id = require('crypto').randomUUID();
  req.setHeader('Idempotency-Key', id);
  const uid = bru.getVar('userId');
  if (uid) {
    req.setHeader('X-User-Id', uid);
  }
}

docs {
  Janus API (Bruno). Variables: baseUrl, apiVersion, apiKey, userId, ledgerId.
  userId auto-set on Register / GET users/me; ledgerId on POST ledgers.
}
`,
  );

  writeBrunoFile(
    path.join(brunoRoot, "environments", "Local.bru"),
    `vars {
  baseUrl: ${BASE_URL_DEFAULT}
  apiVersion: ${API_VERSION}
  apiKey: ${API_KEY}
  userId: 
  ledgerId: 
}
`,
  );

  const tagDirs = new Map();
  let seq = 1;

  for (const [pathKey, pathItem] of Object.entries(openapi.paths)) {
    const segs = pathKey.replace(/^\/api\/v1\/?/, "").split("/").filter(Boolean);
    for (const [method, op] of Object.entries(pathItem)) {
      if (!["get", "post", "put", "patch", "delete"].includes(method)) continue;
      const tag = op.tags?.[0] || "Other";
      if (!tagDirs.has(tag)) tagDirs.set(tag, []);
      tagDirs.get(tag).push({ pathKey, method, op, segs });
    }
  }

  // Register if only in injected spec
  for (const [tag, ops] of tagDirs) {
    const folder = path.join(brunoRoot, slugify(tag));
    fs.mkdirSync(folder, { recursive: true });
    for (const { pathKey, method, op, segs } of ops) {
      const name = slugify(
        op.summary ||
          op.operationId?.replace(/([a-z])([A-Z])/g, "$1 $2") ||
          `${method.toUpperCase()} ${pathKey.split("/").slice(-2).join("/")}`,
      );
      const urlPath = segs
        .map((s) => (s.startsWith("{") ? `{{${s.slice(1, -1)}}}` : s))
        .join("/");
      const url = `{{baseUrl}}/api/{{apiVersion}}/${urlPath}`;

      let bodySection = "body: none\n  auth: inherit\n";
      const rb = op.requestBody?.content?.["application/json"];
      if (rb?.schema?.properties && ["post", "put", "patch"].includes(method)) {
        const props = Object.entries(rb.schema.properties).map(([k, sch]) => {
          const sample =
            sch.type === "string"
              ? sch.format === "uuid"
                ? "{{$guid}}"
                : sch.enum?.[0] ?? "string"
              : sch.type === "integer"
                ? "0"
                : sch.type === "boolean"
                  ? "false"
                  : "null";
          const val =
            typeof sample === "string" && !sample.startsWith("{{")
              ? `"${sample}"`
              : sample;
          return `  "${k}": ${val}`;
        });
        const bodyDocs = Object.entries(rb.schema.properties)
          .map(([k, sch]) => `- **${k}**: ${sch.description || "Request field."}`)
          .join("\n");
        bodySection = `body: json
{
${props.join(",\n")}
}
auth: inherit
`;
        op._bodyFieldDocs = bodyDocs;
      }

      let postScript = "";
      if (pathKey.endsWith("/users/register") && method === "post") {
        postScript = `
script:post-response {
  if (res.status === 201) {
    const id = res.body?.data?.id;
    if (id) { bru.setVar('userId', id); }
  }
}
`;
      } else if (pathKey.endsWith("/users/me") && method === "get") {
        postScript = `
script:post-response {
  if (res.status === 200) {
    const id = res.body?.data?.id;
    if (id) { bru.setVar('userId', id); }
  }
}
`;
      } else if (pathKey === "/api/v1/ledgers" && method === "post") {
        postScript = `
script:post-response {
  if (res.status === 201) {
    const id = res.body?.data?.id;
    if (id) { bru.setVar('ledgerId', id); }
  }
}
`;
      }

      const paramsDoc = (op.parameters || [])
        .map((p) => `- **${p.name}** (${p.in}): ${p.description || PARAM_DOCS[p.name] || ""}`)
        .join("\n");

      const content = `meta {
  name: ${name}
  type: http
  seq: ${seq++}
}

${method} {
  url: ${url}
  ${bodySection}}

docs {
${bruEscapeDoc(op.description || op.summary || name)}
${paramsDoc ? `\n\nParameters:\n${paramsDoc}` : ""}
${op._bodyFieldDocs ? `\n\nBody:\n${op._bodyFieldDocs}` : ""}
}
${postScript}`;
      writeBrunoFile(path.join(folder, `${name}.bru`), content);
    }
  }

  writeBrunoFile(
    path.join(brunoRoot, "bruno.json"),
    JSON.stringify(
      {
        version: "1",
        name: "Janus API",
        type: "collection",
        ignore: ["node_modules", ".git"],
      },
      null,
      2,
    ),
  );

  console.log("Wrote Bruno collection at", brunoRoot);
}

function main() {
  const fetch = process.argv.includes("--fetch");
  if (fetch) {
    try {
      fetchOpenApi();
    } catch (e) {
      console.warn("Fetch failed, using existing openapi-v1.json");
    }
  }
  if (!fs.existsSync(openApiPath)) {
    console.error("Missing openapi-v1.json. Run with --fetch or copy from Swagger.");
    process.exit(1);
  }

  const openapi = JSON.parse(fs.readFileSync(openApiPath, "utf8"));
  ensureRegisterPath(openapi);
  fs.writeFileSync(openApiPath, JSON.stringify(openapi));

  runOpenApiConverter();
  buildPostman(openapi);
  buildBruno(openapi);

  if (fs.existsSync(rawPostman)) fs.unlinkSync(rawPostman);
}

main();