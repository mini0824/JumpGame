// 確認ページ（docs/design）をブラウザで見るための小さなサーバー。画像や音を読み込むために使う。
// 使い方: node Art/Tools/serve_review.mjs <フォルダ> <ポート>
import http from "node:http"; import fs from "node:fs"; import path from "node:path";
const root = process.argv[2]; const port = Number(process.argv[3] || 8765);
const types = { ".html": "text/html; charset=utf-8", ".png": "image/png", ".wav": "audio/wav", ".json": "application/json", ".jpg": "image/jpeg" };
http.createServer((req, res) => {
  let p = decodeURIComponent(req.url.split("?")[0]); if (p.endsWith("/")) p += "index.html";
  const f = path.join(root, p); if (!f.startsWith(root)) { res.writeHead(403).end(); return; }
  fs.readFile(f, (e, d) => { if (e) { res.writeHead(404).end("not found"); return; }
    res.writeHead(200, { "Content-Type": types[path.extname(f)] || "application/octet-stream" }); res.end(d); });
}).listen(port, "127.0.0.1", () => console.log("serving on " + port));
