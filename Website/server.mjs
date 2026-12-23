import {createServer} from 'node:http'
import {readFileSync,readdirSync} from 'node:fs'
import {extname} from 'node:path'
import {fileURLToPath} from 'node:url'
import {page} from './page.mjs'
const dir=new URL('./public/',import.meta.url)
const types={'.png':'image/png','.webp':'image/webp','.txt':'text/plain; charset=utf-8','.ttf':'font/ttf','.css':'text/css','.js':'text/javascript'}
const files=new Map(readdirSync(dir).filter(f=>types[extname(f)]).map(f=>['/'+f,readFileSync(new URL(f,dir))]))
const support=readFileSync(new URL('./pop.html',import.meta.url),'utf8')
export function server(){
 return createServer((req,res)=>{
  const path=req.url.split('?')[0]
  const send=(s,body,type='text/html; charset=utf-8')=>{
   res.writeHead(s,{'Content-Type':type,'Cache-Control':files.has(path)?'public,max-age=1800':'no-cache','X-Content-Type-Options':'nosniff','Referrer-Policy':'no-referrer','Content-Security-Policy':"default-src 'self'; style-src 'self' 'unsafe-inline'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'"})
   res.end(body)
  }
  if(!['GET','HEAD'].includes(req.method))return send(405,'Method not allowed')
  if(files.has(path))return send(200,files.get(path),types[extname(path)])
  if(path==='/health')return send(200,'Monster Pop','text/plain')
  if(path==='/'||/^\/(tr|en)\/?$/.test(path))return send(200,page(path.startsWith('/en')?'en':'tr'))
  if(path==='/pop.html'||/^\/(?:(tr|en)\/)?(support|privacy|delete)\/?$/.test(path))return send(200,support)
  send(404,'Monster Pop · 404')
 })
}
if([process.argv[1],process.env.pm_exec_path].includes(fileURLToPath(import.meta.url))){
 const app=server()
 app.listen(Number(process.env.PORT||3094),process.env.HOST||'127.0.0.1',()=>console.log('Monster Pop',app.address().port))
 for(const signal of ['SIGINT','SIGTERM'])process.once(signal,()=>app.close())
}
