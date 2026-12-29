const http = require('http');
const fs = require('fs');
const path = require('path');

const root = __dirname;
const port = process.env.PORT || 8080;

const mimeTypes = {
  '.html': 'text/html',
  '.js': 'application/javascript',
  '.css': 'text/css',
  '.json': 'application/json',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.ico': 'image/x-icon',
  '.svg': 'image/svg+xml',
  '.woff2': 'font/woff2'
};

http.createServer((req, res) => {
  const pathname = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
  let file = path.resolve(root, `.${pathname}`);

  if (file !== root && !file.startsWith(root + path.sep)) {
    res.writeHead(403);
    return res.end('Forbidden');
  }

  const sendFile = (filePath) => {
    fs.readFile(filePath, (err, data) => {
      if (err) {
        res.writeHead(404);
        return res.end('Not found');
      }

      res.writeHead(200, {
        'Content-Type': mimeTypes[path.extname(filePath)] || 'application/octet-stream'
      });
      res.end(data);
    });
  };

  fs.stat(file, (err, stats) => {
    if (!err && stats.isFile()) return sendFile(file);
    if (!err && stats.isDirectory()) file = path.join(file, 'index.html');

    fs.access(file, fs.constants.R_OK, accessErr => {
      if (!accessErr) return sendFile(file);

      if (!path.extname(pathname)) {
        return sendFile(path.join(root, 'index.html'));
      }

      res.writeHead(404);
      res.end('Not found');
    });
  });
}).listen(port, '0.0.0.0');