'use strict';
const test=require('node:test'),assert=require('node:assert/strict');const {englishCandidates}=require('../resources');
const card={id:'test-009',set:{id:'test'},localId:'009'};
async function mocked(value,fn){const saved=global.fetch;global.fetch=async()=>({ok:true,json:async()=>value});try{await fn();}finally{global.fetch=saved;}}
test('Inglés requiere identidad exacta y conserva idioma y fuente',()=>mocked({...card,image:'https://assets.tcgdex.net/en/sv/sve/009'},async()=>{assert.deepEqual(await englishCandidates(card),[{url:'https://assets.tcgdex.net/en/sv/sve/009/high.webp',source:'TCGdex EN',language:'en'}]);}));
test('No sustituye por otra expansión o número ni acepta dominios ajenos',async()=>{for(const wrong of [{id:'other'},{set:{id:'other'}},{localId:'001'},{image:'https://example.com/en/card'},{image:'https://assets.tcgdex.net/es/sv/sve/009'}])await mocked({...card,image:'https://assets.tcgdex.net/en/sv/sve/009',...wrong},async()=>assert.rejects(englishCandidates(card)));});
test('Una carta inglesa sin imagen permanece pendiente',()=>mocked(card,async()=>assert.deepEqual(await englishCandidates(card),[])));
