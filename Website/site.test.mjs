import {test} from 'node:test'
import assert from 'node:assert/strict'
import {server} from './server.mjs'
test('homepage assets, support and private paths',async t=>{
 const s=server().listen(0,'127.0.0.1')
 await new Promise(r=>s.once('listening',r))
 t.after(()=>s.close())
 const get=(p,opts)=>fetch('http://127.0.0.1:'+s.address().port+p,opts)
 for(const url of ['/','/tr/','/en/']){
  const page=await (await get(url)).text()
  assert.match(page,/Monster Pop/)
  for(const [,file] of page.matchAll(/(?:href|src|data-img)="(\/[^"]+)"/g))
   assert.equal((await get(file)).status,200,file)
 }
 assert.match(await (await get('/app-ads.txt')).text(),/pub-1867674827645909/)
 assert.match(await (await get('/pop.html')).text(),/privacy-tr/)
 for(const url of ['/server.mjs','/.git/config','/../Tools/asc.mjs','/public/'])assert.equal((await get(url)).status,404)
 assert.equal((await get('/',{method:'POST'})).status,405)
})
