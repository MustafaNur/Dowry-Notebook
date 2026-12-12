// PreToolUse (Bash): Claude bir "git commit" çalıştırmadan önce gizli bilgi kontrolü.
// Engeller:
//   1) appsettings.json / appsettings.*.json (appsettings.example.json hariç), .env / .env.* (.env.example hariç)
//   2) İçinde Supabase gizli anahtarı olan her dosya:
//      - "sb_secret_" ile başlayan yeni tip gizli anahtar
//      - payload'ında role = "service_role" olan JWT (eski tip service_role anahtarı)
// Yalnızca "service_role" KELİMESİ engellenmez: CLAUDE.md, SQL ve C# dosyalarında meşru olarak geçiyor.
"use strict";
const { execFileSync } = require("child_process");
const fs = require("fs");
const path = require("path");

function readStdin() {
  try { return fs.readFileSync(0, "utf8"); } catch { return ""; }
}

function git(args, cwd) {
  try {
    return execFileSync("git", args, { cwd, encoding: "utf8", maxBuffer: 64 * 1024 * 1024, stdio: ["ignore", "pipe", "ignore"] });
  } catch { return ""; }
}

function lines(s) { return s.split(/\r?\n/).map(x => x.trim()).filter(Boolean); }

function isSecretFileName(p) {
  const name = path.basename(p).toLowerCase();
  if (name === "appsettings.example.json" || name === ".env.example") return false;
  return /^appsettings(\..+)?\.json$/.test(name) || name === ".env" || name.startsWith(".env.");
}

function hasServiceRoleJwt(text) {
  const re = /eyJ[A-Za-z0-9_-]{5,}\.(eyJ[A-Za-z0-9_-]{5,})\.[A-Za-z0-9_-]{5,}/g;
  let m;
  while ((m = re.exec(text)) !== null) {
    try {
      const payload = Buffer.from(m[1].replace(/-/g, "+").replace(/_/g, "/"), "base64").toString("utf8");
      if (/"role"\s*:\s*"service_role"/.test(payload)) return true;
    } catch { /* geçersiz parça: yoksay */ }
  }
  return false;
}

function findSecret(text) {
  if (/\bsb_secret_[A-Za-z0-9_-]{10,}/.test(text)) return "Supabase gizli anahtarı (sb_secret_...)";
  if (hasServiceRoleJwt(text)) return "service_role JWT anahtarı";
  return null;
}

function deny(reason) {
  process.stdout.write(JSON.stringify({
    hookSpecificOutput: {
      hookEventName: "PreToolUse",
      permissionDecision: "deny",
      permissionDecisionReason: reason
    }
  }));
  process.exit(0);
}

const input = (() => { try { return JSON.parse(readStdin() || "{}"); } catch { return {}; } })();
const command = (input.tool_input && input.tool_input.command) || "";

// Yalnızca git commit içeren komutlarla ilgilen ("git -C x commit", "git add . && git commit" dahil).
if (!/\bgit\b(?:\s+-[cC]\s+\S+|\s+--?[\w-]+(?:=\S+)?)*\s+commit\b/.test(command)) process.exit(0);

const root = lines(git(["rev-parse", "--show-toplevel"], input.cwd || process.cwd()))[0];
if (!root) process.exit(0);

// Commit'e girecek dosyalar: zaten staged olanlar. Aynı komutta "git add" veya "commit -a/--all"
// varsa henüz staged olmayan değişiklikler de girebilir; onları da kontrol et.
const staged = lines(git(["diff", "--cached", "--name-only", "--diff-filter=ACMR"], root));
const addsMore = /\bgit\b[^;&|]*\badd\b/.test(command) || /\bcommit\b[^;&|]*\s(-[a-zA-Z]*a[a-zA-Z]*|--all)\b/.test(command);
const extra = addsMore
  ? [
      ...lines(git(["diff", "--name-only", "--diff-filter=ACMR"], root)),
      ...lines(git(["ls-files", "--others", "--exclude-standard"], root))
    ]
  : [];

const candidates = [...new Set([...staged, ...extra])];
const problems = [];

for (const rel of candidates) {
  if (isSecretFileName(rel)) {
    problems.push(`${rel}: gizli ayar dosyası (yalnızca *.example şablonu depoya girer)`);
    continue;
  }
  let content = staged.includes(rel) ? git(["show", `:${rel}`], root) : "";
  if (!content) {
    try { content = fs.readFileSync(path.join(root, rel), "utf8"); } catch { content = ""; }
  }
  if (content.length > 5 * 1024 * 1024) continue; // büyük ikili dosyalar
  const found = findSecret(content);
  if (found) problems.push(`${rel}: ${found}`);
}

if (problems.length > 0) {
  deny(
    "Commit engellendi: gizli bilgi içeren dosya var.\n- " + problems.join("\n- ") +
    "\nDosyayı commit'ten çıkar (git restore --staged <dosya>) ve anahtarı koddan kaldır. " +
    "Anahtar zaten bir commit'e girdiyse Supabase panelinden yenilenmesi gerekir."
  );
}
process.exit(0);
