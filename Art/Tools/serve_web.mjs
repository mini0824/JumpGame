// Web版（Builds/Web）をブラウザで確かめるための小さなサーバー。
// unityroom と同じく、.gz のファイルに Content-Encoding: gzip を付けて返す（Decompression Fallback オフの設定に合わせる）。
// 使い方: node Art/Tools/serve_web.mjs <フォルダ> <ポート>
import http from "node:http"; import fs from "node:fs"; import path from "node:path";
const root = path.resolve(process.argv[2] || "Builds/Web"); const port = Number(process.argv[3] || 8767);
const types = { ".html": "text/html; charset=utf-8", ".js": "application/javascript", ".wasm": "application/wasm",
  ".data": "application/octet-stream", ".css": "text/css", ".png": "image/png", ".ico": "image/x-icon" };
http.createServer((req, res) => {
  let p = decodeURIComponent(req.url.split("?")[0]); if (p.endsWith("/")) p += "index.html";
  const f = path.join(root, p); if (!f.startsWith(root)) { res.writeHead(403).end(); return; }
  fs.readFile(f, (e, d) => {
    if (e) { res.writeHead(404).end("not found"); return; }
    const headers = {};
    let ext = path.extname(f);
    if (ext === ".gz") { headers["Content-Encoding"] = "gzip"; ext = path.extname(f.slice(0, -3)); }
    headers["Content-Type"] = types[ext] || "application/octet-stream";
    res.writeHead(200, headers); res.end(d);
  });
}).listen(port, "127.0.0.1", () => console.log("serving on " + port));
