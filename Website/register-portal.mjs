// Run on the Monster Drop host with an explicit path to the active portal database.
// Insert once, preserving subsequent edits made by the administrator.
import {DatabaseSync} from 'node:sqlite'
import {createHash} from 'node:crypto'
import {readFileSync,realpathSync} from 'node:fs'
const db=new DatabaseSync(realpathSync(process.argv[2]))
const png=readFileSync(new URL('./public/icon.png',import.meta.url))
if(png.readUInt32BE(16)!==192||png.readUInt32BE(20)!==192)throw Error('Wrong icon')
const id=createHash('sha256').update(png).digest('hex')
const pkg='com.kirbay.monsterpop'
try{
 db.exec('PRAGMA busy_timeout=3000; BEGIN IMMEDIATE')
 const find=db.prepare('SELECT game,name,apple,play,visible,position,icon FROM games WHERE game=?')
 if(!find.get('com.kirbay.monstersurfers'))throw Error('Unexpected database')
 if(!find.get(pkg)){
  db.prepare('INSERT OR IGNORE INTO icons(id,png) VALUES(?,?)').run(id,png)
  const pos=db.prepare('SELECT max(position)+1 AS n FROM games').get().n
  db.prepare('INSERT INTO games(game,name,icon,ios,android,apple,play,visible,position) VALUES(?,?,?,?,?,0,0,0,?)')
    .run(pkg,'Monster Pop','/api/v1/icons/'+id+'.png','https://apps.apple.com/app/id6851231538','https://play.google.com/store/apps/details?id='+pkg,pos)
 }
 db.exec('COMMIT')
 console.log(find.get(pkg))
}finally{db.close()}
