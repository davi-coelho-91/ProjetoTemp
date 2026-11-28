// Captioned presentation based exclusively on screenshots of the native APK and exported real SQLite schema.
const fs=require('fs'),path=require('path'),{execFileSync}=require('child_process');
const {chromium}=require('playwright'),ffmpeg=require('ffmpeg-static');
const root=path.resolve(__dirname,'../..');process.chdir(root);
const scenes=[
 ['intro',8,'Sua estante. Seu próximo capítulo.','BookShelf reúne suas histórias em uma biblioteca pessoal, nativa e disponível no próprio aparelho.'],
 ['library-dashboard',6,'Uma biblioteca que faz sentido.','Dashboard com a quantidade de livros e de nomes de autores distintos, calculados a partir do SQLite.'],
 ['library-books',6,'Cada história, em seu lugar.','Cards com nome do livro, autor, e-mail e ISBN. Consulta dinâmica com ações de edição e exclusão.'],
 ['form-filled',6,'Quatro campos. Uma nova descoberta.','Cadastro completo pelo formulário XAML. Os dados da demonstração são inseridos pela interface real do APK.'],
 ['validation-required',5,'Cuidado antes de salvar.','Campos obrigatórios, e-mail e ISBN são validados. ISBN-10 e ISBN-13 têm verificação matemática do dígito.'],
 ['form-edit',5,'Sua coleção acompanha você.','Edição de um livro existente, preservando seu identificador e atualizando o registro no banco local.'],
 ['search-author',4,'Encontre pelo autor.','A pesquisa filtra a coleção em tempo real, sem diferenciar maiúsculas, minúsculas ou acentos.'],
 ['search-isbn',4,'Encontre pelo ISBN.','Procure também pelo identificador ISBN. Hífens e espaços são normalizados pela aplicação.'],
 ['search-title',4,'Encontre pelo título.','Uma única busca para título, autor ou ISBN, sem depender de serviços externos.'],
 ['library-sorted',4,'Sua estante, na sua ordem.','Ordenação alfabética A–Z e Z–A com atualização imediata da lista.'],
 ['library-persisted',6,'Fechou. Abriu. Continuou lá.','O processo Android foi encerrado e reaberto. Os registros permanecem no arquivo SQLite do aplicativo.'],
 ['database',7,'SQLite real, no aparelho.','Esquema extraído do arquivo bookshelf.db3 do APK executado. Nenhum mock substitui a persistência.'],
 ['delete-confirmation',5,'Excluir é uma escolha consciente.','Confirmação nativa antes da exclusão. Cancelar mantém o registro; confirmar remove e atualiza os contadores.'],
 ['credits',7,'Duas pessoas. Uma boa história.','Matheus Correia de França — cb3030318. Davi Leite Coelho — cb303142x. Identificação dentro do aplicativo.'],
 ['library-dark',6,'Confortável, de dia ou à noite.','Tema claro, escuro ou conforme o sistema. A preferência é salva no dispositivo.'],
 ['location-initial',5,'Onde começa o seu próximo capítulo?','Botão Minha localização utiliza Geolocation.Default.GetLocationAsync, com permissões nativas do Android.'],
 ['location-denied',5,'Sua permissão vem primeiro.','Permissão negada gera uma orientação clara. A aplicação não inventa nem reaproveita coordenadas antigas.'],
 ['location-disabled',5,'GPS desligado? Tudo explicado.','O serviço trata a localização desativada, indisponibilidade, timeout e cancelamento da consulta.'],
 ['location-success',9,'Coordenadas, com transparência.','Latitude, longitude e precisão obtidas pelo provedor nativo. Nesta evidência, o emulador recebe coordenadas de teste; GPS físico não foi medido.'],
 ['intro',7,'Leve suas próximas histórias com você.','C# · .NET MAUI · XAML · MVVM · SQLite · Android. Prova Final de Programação para Dispositivos Móveis.']
];
const escape=s=>String(s).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;');
function image(name){const file=`docs/images/${name}.png`;if(!fs.existsSync(file))throw Error('Missing native screenshot: '+file);return 'data:image/png;base64,'+fs.readFileSync(file).toString('base64');}
(async()=>{
 fs.mkdirSync('artifacts/presentation',{recursive:true});fs.mkdirSync('docs/video',{recursive:true});
 const browser=await chromium.launch({headless:true,...(process.platform==='win32'?{channel:'msedge'}:{})});
 const page=await browser.newPage({viewport:{width:1920,height:1080}});
 const dbFile='docs/evidence/database-persisted.json';
 const db=fs.existsSync(dbFile)?JSON.parse(fs.readFileSync(dbFile,'utf8')):null;
 if(!db)throw Error('Missing real database evidence: '+dbFile);
 for(let i=0;i<scenes.length;i++){
  const [name,duration,title,description]=scenes[i],n=String(i).padStart(2,'0');
  const intro=name==='intro',database=name==='database';
  const right=intro?`<div class="cover"><div class="book">B<span>BOOKSHELF</span></div><div class="tags"><span>.NET MAUI</span><span>SQLite</span><span>Android</span></div></div>`:database?`<div class="schema"><div class="eyebrow">ESQUEMA EXTRAÍDO DO APP</div><h2>bookshelf.db3</h2><pre>${escape(db.schema)}</pre><p>${db.rows.length} registros persistidos após reabrir o processo.</p><p>Title · Author · AuthorEmail · Isbn</p></div>`:`<div class="device"><img src="${image(name)}" /></div>`;
  const html=`<!doctype html><html lang="pt-BR"><meta charset="utf-8"><style>*{box-sizing:border-box}body{margin:0;width:1920px;height:1080px;background:#f5f3eb;color:#20392c;font-family:Segoe UI,sans-serif;padding:65px 90px;overflow:hidden}.top{display:flex;justify-content:space-between;align-items:center}.logo{font:bold 43px Georgia;color:#18543a}.label{font-size:15px;letter-spacing:3px;color:#7a8b73}.content{display:grid;grid-template-columns:1.2fr 1fr;align-items:center;height:800px;gap:90px}.eyebrow{font-size:15px;letter-spacing:3px;color:#648057;font-weight:600}h1{font:normal 77px/1.1 Georgia;letter-spacing:-2px;max-width:880px;margin:25px 0 30px}p{font-size:26px;line-height:1.65;color:#75816c;max-width:850px}.authors{border-top:1px solid #d7dfca;margin-top:42px;padding-top:25px;display:flex;gap:40px;font-size:19px;line-height:1.7}.authors strong{display:block;color:#285439}.authors small{font-size:17px;color:#7b8e72}.device{justify-self:center;height:800px;max-width:460px;border:10px solid #1d2e22;border-radius:32px;overflow:hidden;box-shadow:0 24px 60px #193c2325;background:#1d2e22}.device img{height:100%;max-width:100%;object-fit:contain;display:block}.foot{border-top:1px solid #dce3d2;padding-top:24px;display:flex;justify-content:space-between;color:#87957e;font-size:15px;letter-spacing:1px}.cover{background:#173e2a;height:710px;width:620px;justify-self:center;border-radius:28px;display:flex;flex-direction:column;align-items:center;justify-content:center;box-shadow:20px 25px 0 #e0e5d2}.book{font:italic 190px Georgia;color:#d5e7b5;border:2px solid #9cbd84;border-radius:8px;padding:45px 90px;display:flex;flex-direction:column;align-items:center;box-shadow:12px 8px 0 #345b39}.book span{font:14px Segoe UI;letter-spacing:5px;margin-top:20px}.tags{display:flex;gap:12px;margin-top:55px}.tags span{border:1px solid #55784c;color:#c4dca8;padding:12px 16px;border-radius:25px;font-size:15px}.schema{padding:40px;background:#e9eddf;border-radius:22px;border:1px solid #d2dcc7}.schema h2{font:40px Georgia}.schema pre{font:22px/1.8 Consolas,monospace;white-space:pre-wrap;color:#355a38}.schema p{font-size:20px}</style><body><header class="top"><div class="logo">bookshelf.</div><div class="label">IFSP CUBATÃO · CBTPRDM · ADS 671</div></header><main class="content"><section><div class="eyebrow">${intro?'PROVA FINAL · APLICATIVO MOBILE':database?'PERSISTÊNCIA LOCAL':'APLICATIVO NATIVO EM EXECUÇÃO'}</div><h1>${escape(title)}</h1><p>${escape(description)}</p><div class="authors"><div><strong>Matheus Correia de França</strong><small>cb3030318</small></div><div><strong>Davi Leite Coelho</strong><small>cb303142x</small></div></div></section>${right}</main><footer class="foot"><span>PROFESSOR WELLINGTON TULER MORAES</span><span>${name.startsWith('location')?'EMULADOR ANDROID · COORDENADAS DE TESTE IDENTIFICADAS':'C# + XAML · SQLITE REAL · SEM SERVIDOR'}</span></footer></body></html>`;
  await page.setContent(html);await page.screenshot({path:`artifacts/presentation/slide-${n}.png`});
  if(i===0)await page.screenshot({path:'docs/images/apresentacao-capa.png'});
  execFileSync(ffmpeg,['-y','-loop','1','-i',`artifacts/presentation/slide-${n}.png`,'-t',String(duration),'-r','24','-c:v','libx264','-preset','fast','-crf','23','-pix_fmt','yuv420p',`artifacts/presentation/slide-${n}.mp4`],{stdio:['ignore','ignore','pipe']});
  console.log(`${i+1}/${scenes.length}: ${name}`);
 }
 await browser.close();
 fs.writeFileSync('artifacts/presentation/concat.txt',scenes.map((_,i)=>`file 'slide-${String(i).padStart(2,'0')}.mp4'`).join('\n'));
 execFileSync(ffmpeg,['-y','-f','concat','-safe','0','-i','artifacts/presentation/concat.txt','-c','copy','-movflags','+faststart','-metadata','title=BookShelf - Prova Final CBTPRDM','-metadata','artist=Matheus Correia de França (cb3030318); Davi Leite Coelho (cb303142x)','docs/video/BookShelf-apresentacao.mp4'],{stdio:['ignore','ignore','pipe']});
 const seconds=scenes.reduce((s,x)=>s+x[1],0);
 fs.writeFileSync('docs/video/presentation-metadata.json',JSON.stringify({seconds,resolution:'1920x1080',codec:'H.264',source:'Capturas reais do APK nativo em emulador Android e esquema real exportado do SQLite',authors:['Matheus Correia de França — cb3030318','Davi Leite Coelho — cb303142x'],physicalGpsValidated:false},null,2));
 console.log('Presentation completed: '+seconds+' seconds');
})().catch(e=>{console.error(e);process.exit(1)});
