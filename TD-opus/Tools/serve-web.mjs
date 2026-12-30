// Serves the browser build with the same headers as the hosting. Run from TD-opus: node Tools/serve-web.mjs [port] [folder]
import { createReadStream, existsSync, statSync } from "node:fs";
import { createServer } from "node:http";
import { extname, join, normalize, resolve, sep } from "node:path";

const port = Number(process.argv[2] ?? 8123);
const root = resolve(process.argv[3] ?? "Builds/WebGL/Deadstock");
const types = {
  ".html": "text/html; charset=utf-8", ".js": "application/javascript", ".wasm": "application/wasm",
  ".css": "text/css", ".png": "image/png", ".ico": "image/x-icon", ".json": "application/json",
};

createServer((req, res) => {
  const path = decodeURIComponent(new URL(req.url, "http://localhost").pathname);
  const file = normalize(join(root, path.endsWith("/") ? path + "index.html" : path));
  if (!file.startsWith(root + sep) || !existsSync(file) || !statSync(file).isFile()) {
    res.writeHead(404).end();
    return;
  }
  const packed = file.endsWith(".br");
  const headers = {
    "Content-Type": types[extname(packed ? file.slice(0, -3) : file)] ?? "application/octet-stream",
    "Content-Length": statSync(file).size,
    "Cache-Control": path.startsWith("/Build/") ? "public, max-age=31536000, immutable" : "no-cache",
  };
  if (packed) headers["Content-Encoding"] = "br";
  res.writeHead(200, headers);
  createReadStream(file).pipe(res);
}).listen(port, "127.0.0.1", () => console.log(`http://localhost:${port} -> ${root}`));
