'use strict';
const fs=require('fs'),path=require('path'),crypto=require('crypto');
const {Store}=require('./store');
function verifyAssets(store,ids){const missing=[],corrupt=[];for(const id of ids){const a=store.db.prepare('SELECT * FROM assets WHERE card_id=?').get(id);if(!a){missing.push(id);continue;}const file=path.join(store.root,'images',a.file);try{const bytes=fs.readFileSync(file);if(bytes.length!==a.bytes||crypto.createHash('sha256').update(bytes).digest('hex')!==a.hash)corrupt.push(id);}catch{missing.push(id);}}return {missing,corrupt,ready:!missing.length&&!corrupt.length};}
module.exports={verifyAssets};
if(require.main===module){const s=new Store(path.join(__dirname,'../studio-data'));const ids=s.db.prepare('SELECT card_id FROM assets').all().map(x=>x.card_id);const result=verifyAssets(s,ids);fs.writeFileSync(path.join(__dirname,'../../evidencias/integridad-imagenes.json'),JSON.stringify({checked:ids.length,...result},null,2));console.log('Imágenes verificadas:',ids.length,'faltantes:',result.missing.length,'corruptas:',result.corrupt.length);s.close();}
