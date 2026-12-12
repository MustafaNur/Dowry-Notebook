// Derleme kontrolü, iki aşamada:
//   node build-check.cjs mark   → PostToolUse (Edit|Write): .cs/.xaml/.csproj/.json değiştiyse "derleme gerekli" işareti koyar (hızlı).
//   node build-check.cjs build  → Stop: işaret varsa çözümü bir kez derler. Hata varsa Claude'u durdurmaz,
//                                 hataları ona geri verir ki düzeltsin.
// Neden her düzenlemede değil de turun sonunda? Android derlemesi ~1 dk sürüyor; bir ekranda 10 düzenleme
// 10 dakika beklemek demek. Ayrıca yarım kalmış çok dosyalı değişiklikler ara adımlarda zaten derlenmez.
"use strict";
const { spawnSync } = require("child_process");
const fs = require("fs");
const os = require("os");
const path = require("path");

const mode = process.argv[2];
const input = (() => { try { return JSON.parse(fs.readFileSync(0, "utf8") || "{}"); } catch { return {}; } })();
const projectDir = process.env.CLAUDE_PROJECT_DIR || input.cwd || process.cwd();
const marker = path.join(os.tmpdir(), `ceyiz-build-needed-${input.session_id || "default"}`);

if (mode === "mark") {
  const file = (input.tool_input && (input.tool_input.file_path || input.tool_input.path)) || "";
  const norm = file.replace(/\\/g, "/");
  if (/\/CeyizTakip\//i.test(norm) && /\.(cs|xaml|csproj|props|targets|json)$/i.test(norm)) {
    fs.writeFileSync(marker, norm);
  }
  process.exit(0);
}

if (mode === "build") {
  if (!fs.existsSync(marker)) process.exit(0);

  const sln = path.join(projectDir, "CeyizTakip", "CeyizTakip.slnx");
  const r = spawnSync("dotnet", ["build", sln, "-nologo", "-v:quiet", "-clp:NoSummary;ErrorsOnly"], {
    cwd: projectDir, encoding: "utf8", maxBuffer: 64 * 1024 * 1024
  });
  const out = `${r.stdout || ""}\n${r.stderr || ""}`;

  if (r.status === 0) {
    fs.rmSync(marker, { force: true });
    process.stdout.write(JSON.stringify({ systemMessage: "Derleme kontrolü: başarılı." }));
    process.exit(0);
  }

  // Aynı hataları tekrarlamamak için ilk 30 benzersiz hata satırı
  const errors = [...new Set(out.split(/\r?\n/).filter(l => /\berror\b|\bhata\b/i.test(l)).map(l => l.trim()))].slice(0, 30);
  const summary = errors.length ? errors.join("\n") : out.trim().slice(-3000);

  if (input.stop_hook_active) {
    // Claude zaten bir kez düzeltmeyi denedi: sonsuz döngüye girmemek için durmasına izin ver, kullanıcıyı uyar.
    process.stdout.write(JSON.stringify({ systemMessage: "Derleme kontrolü: hâlâ derleme hatası var.\n" + summary }));
    process.exit(0);
  }

  process.stdout.write(JSON.stringify({
    decision: "block",
    reason: "Derleme kontrolü başarısız. Bitirmeden önce şu derleme hatalarını düzelt:\n" + summary
  }));
  process.exit(0);
}

process.exit(0);
