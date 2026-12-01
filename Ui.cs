namespace LiveWall;

static class Ui
{
    public const string Html = """
<!doctype html><html><head><meta charset="utf-8"><title>LiveWall</title><style>
:root{--bg:#16181d;--rail:#1b1e25;--raise:#242832;--line:#2d323d;--tx:#eceef3;--mut:#98a0ae;--ac:#59a8ff;--ok:#4cd6a0;--warn:#f0b35a}
*{box-sizing:border-box}
html,body{margin:0;height:100%;background:var(--bg);color:var(--tx);font:13px/1.45 'Segoe UI Variable Text','Segoe UI',system-ui,sans-serif;overflow:hidden;-webkit-font-smoothing:antialiased}
svg{width:18px;height:18px;fill:none;stroke:currentColor;stroke-width:1.8;stroke-linecap:round;stroke-linejoin:round;flex:none}
button{font:inherit;color:inherit;cursor:pointer}:focus-visible{outline:2px solid var(--ac);outline-offset:2px}
#app{display:flex;height:100%}
aside{width:218px;background:var(--rail);border-right:1px solid var(--line);padding:20px 12px 14px;display:flex;flex-direction:column}
.brand{display:flex;align-items:center;gap:10px;padding:0 10px 22px;font-size:16px;font-weight:600;letter-spacing:.2px}
.mark{width:26px;height:26px;border-radius:8px;background:conic-gradient(from 210deg,#59a8ff,#7b6cff,#4cd6a0,#59a8ff);display:grid;place-items:center}
.mark:after{content:'';width:10px;height:10px;border-radius:50%;background:var(--rail)}
nav{display:flex;flex-direction:column;gap:2px}
nav button{all:unset;box-sizing:border-box;cursor:pointer;display:flex;align-items:center;gap:12px;padding:9px 12px;border-radius:8px;color:var(--mut);position:relative}
nav button:hover{background:#22262f;color:var(--tx)}
nav button.on{background:#262b37;color:var(--tx)}
nav button.on:before{content:'';position:absolute;left:-12px;top:9px;bottom:9px;width:3px;border-radius:3px;background:var(--ac)}
.sp{flex:1}
.stat{border-top:1px solid var(--line);padding:14px 10px 0}
.stat .l{display:flex;align-items:center;gap:8px;font-weight:600}
#dot{width:8px;height:8px;border-radius:50%;background:var(--ok);flex:none}#dot.p{background:var(--warn)}
.stat small{display:block;color:var(--mut);margin:3px 0 10px 16px}
main{flex:1;overflow:auto;padding:28px 36px 36px;min-width:0}
main::-webkit-scrollbar{width:10px}main::-webkit-scrollbar-thumb{background:#303644;border-radius:6px;border:2px solid var(--bg)}
h1{font-size:24px;font-weight:600;margin:0 0 4px;letter-spacing:-.2px}h2{font-size:15px;font-weight:600;margin:28px 0 10px}
.sub{color:var(--mut);margin:0 0 22px}
.btn{display:inline-flex;align-items:center;gap:8px;border:1px solid var(--line);background:var(--raise);padding:8px 14px;border-radius:6px}
.btn:hover{background:#2c313d}.btn.pri{background:var(--ac);border-color:var(--ac);color:#06223f;font-weight:600}.btn.pri:hover{filter:brightness(1.08)}
.hero{display:grid;grid-template-columns:minmax(220px,340px) 1fr;gap:26px;align-items:center;padding-bottom:26px;border-bottom:1px solid var(--line)}
.hero h1{font-size:26px}.hero .meta{color:var(--mut);margin:2px 0 18px}.hero .acts{display:flex;gap:10px;flex-wrap:wrap}
.pv{position:relative;aspect-ratio:16/9;border-radius:10px;overflow:hidden;background:#20242d;display:grid;place-items:center;color:#fff9}
.pv video,.pv img{position:absolute;inset:0;width:100%;height:100%;object-fit:cover}
.pv svg{width:30px;height:30px}
.g-rain{background:linear-gradient(180deg,#02150d,#0a8f58)}.g-stars{background:radial-gradient(circle at 50% 50%,#2c3270,#05060f 72%)}
.g-aurora{background:linear-gradient(135deg,#3b1f8f,#0fa3b1 60%,#8f1f6b)}.g-fireflies{background:radial-gradient(circle at 28% 62%,#ffd966 0,transparent 5%),radial-gradient(circle at 72% 34%,#ffd966 0,transparent 4%),radial-gradient(circle at 55% 75%,#ffd966 0,transparent 3%),#0a1026}
.g-web{background:linear-gradient(135deg,#0f4c81,#1b998b)}.g-html{background:linear-gradient(135deg,#5b3a8c,#c4574a)}
.bar{display:flex;gap:10px;align-items:center;margin:22px 0 18px;flex-wrap:wrap}
.search{display:flex;align-items:center;gap:8px;background:var(--raise);border:1px solid var(--line);border-radius:6px;padding:0 10px;color:var(--mut);flex:1;min-width:160px;max-width:300px}
.search input{all:unset;flex:1;padding:8px 0;color:var(--tx)}
.seg{display:flex;background:var(--raise);border:1px solid var(--line);border-radius:6px;padding:2px}
.seg button{all:unset;cursor:pointer;padding:5px 12px;border-radius:4px;color:var(--mut)}.seg button.on{background:#323846;color:var(--tx)}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(190px,1fr));gap:22px 18px}
.tile{cursor:pointer;position:relative}
.tile .pv{outline:2px solid transparent;outline-offset:2px;transition:outline-color .12s}
.tile:hover .pv{outline-color:#59a8ff66}.tile.on .pv{outline-color:var(--ac)}
.tile .nm{margin-top:8px;font-weight:600;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.tile .kd{color:var(--mut);font-size:12px}
.tag{position:absolute;top:8px;left:8px;background:var(--ac);color:#06223f;border-radius:20px;padding:2px 9px 2px 6px;font-size:12px;font-weight:600;display:flex;gap:4px;align-items:center}.tag svg{width:13px;height:13px;stroke-width:2.6}
.del{all:unset;position:absolute;top:8px;right:8px;width:28px;height:28px;border-radius:6px;background:#000a;display:grid;place-items:center;opacity:0;cursor:pointer}
.tile:hover .del{opacity:1}.del:hover{background:#d0394f}
.empty{border:1px dashed #3a4050;border-radius:12px;padding:44px 20px;text-align:center;color:var(--mut)}
.empty b{color:var(--tx)}
.set{max-width:720px}.grp{border:1px solid var(--line);border-radius:10px;overflow:hidden}
.row{display:flex;justify-content:space-between;align-items:center;gap:20px;padding:13px 18px;background:#1c1f27}.row+.row{border-top:1px solid var(--line)}
.row b{font-weight:600;display:block}.row small{color:var(--mut)}
select{background:var(--raise);color:var(--tx);border:1px solid var(--line);border-radius:6px;padding:6px 10px;font:inherit;min-width:190px}
.sw{position:relative;width:40px;height:22px;flex:none}.sw input{position:absolute;opacity:0;inset:0;margin:0;cursor:pointer;z-index:1}
.sw i{position:absolute;inset:0;background:#3a4050;border-radius:20px;transition:background .15s}
.sw i:before{content:'';position:absolute;width:16px;height:16px;left:3px;top:3px;background:#fff;border-radius:50%;transition:transform .15s}
.sw input:checked+i{background:var(--ac)}.sw input:checked+i:before{transform:translateX(18px)}
.rg{display:flex;align-items:center;gap:12px}.rg input{width:170px;accent-color:var(--ac)}.rg span{width:42px;text-align:right;color:var(--mut)}
.stats{display:grid;grid-template-columns:repeat(auto-fit,minmax(170px,1fr));gap:0;border:1px solid var(--line);border-radius:10px;overflow:hidden;margin-bottom:8px}
.stats div{padding:16px 18px;background:#1c1f27}.stats div+div{border-left:1px solid var(--line)}
.stats b{display:block;font-size:22px;font-weight:600}.stats span{color:var(--mut)}
.tips{margin:0;padding:0;list-style:none}.tips li{padding:12px 0;border-bottom:1px solid var(--line);max-width:640px}.tips b{display:block}.tips span{color:var(--mut)}
#modal{position:fixed;inset:0;background:#0009;display:none;place-items:center;z-index:5}#modal.show{display:grid}
#modal .box{background:#1f232c;border:1px solid var(--line);border-radius:12px;padding:22px;width:440px;max-width:90vw}
#modal input{width:100%;background:var(--bg);border:1px solid var(--line);color:var(--tx);border-radius:6px;padding:10px;margin:12px 0 16px;font:inherit}
#modal .r{display:flex;gap:10px;justify-content:flex-end}
@media(max-width:760px){aside{width:64px}.brand span,nav button span,.stat small,.stat .t{display:none}.hero{grid-template-columns:1fr}main{padding:20px}}
@media(prefers-reduced-motion:reduce){*{transition:none!important}}
</style></head><body>
<div id="app"><aside><div class="brand"><div class="mark"></div><span>LiveWall</span></div><nav id="nav"></nav><div class="sp"></div>
<div class="stat"><div class="l"><i id="dot"></i><span class="t" id="st">Starting</span></div><small id="mem"></small><button class="btn" id="pp" style="width:100%;justify-content:center"></button></div></aside>
<main id="main"></main></div>
<div id="modal"><div class="box"><b>Add a website</b><input id="url" placeholder="https://example.com"><div class="r"><button class="btn" id="mc">Cancel</button><button class="btn pri" id="mo">Add website</button></div></div></div>
<script>
const P={lib:'<rect x="3" y="3" width="7" height="7" rx="1.5"/><rect x="14" y="3" width="7" height="7" rx="1.5"/><rect x="3" y="14" width="7" height="7" rx="1.5"/><rect x="14" y="14" width="7" height="7" rx="1.5"/>',
dis:'<circle cx="12" cy="12" r="9"/><path d="M15.5 8.5l-2 5-5 2 2-5z"/>',set:'<path d="M4 7h10M18 7h2M4 17h2M10 17h10"/><circle cx="16" cy="7" r="2"/><circle cx="8" cy="17" r="2"/>',
perf:'<path d="M3 12h4l2-6 4 12 2-6h6"/>',next:'<path d="M5 5l9 7-9 7zM18 5v14"/>',pause:'<path d="M8 5v14M16 5v14"/>',play:'<path d="M7 4l13 8-13 8z"/>',
plus:'<path d="M12 5v14M5 12h14"/>',globe:'<circle cx="12" cy="12" r="9"/><path d="M3 12h18M12 3c3 3 3 15 0 18M12 3c-3 3-3 15 0 18"/>',
trash:'<path d="M4 7h16M9 7V4h6v3M6 7l1 13h10l1-13"/>',search:'<circle cx="11" cy="11" r="7"/><path d="M20 20l-4-4"/>',check:'<path d="M5 12l5 5 9-10"/>',code:'<path d="M9 8l-5 4 5 4M15 8l5 4-5 4"/>'};
const ic=n=>`<svg viewBox="0 0 24 24">${P[n]}</svg>`;
const $=s=>document.querySelector(s);let S=null,tab='library',last='',userP=false,q='',flt='all';
const send=(cmd,v,k)=>chrome.webview.postMessage({cmd,v,k});
const esc=s=>String(s).replace(/&/g,'&amp;').replace(/"/g,'&quot;').replace(/</g,'&lt;');
const DESC={'builtin:rain':'Falling green code','builtin:stars':'Flying through space','builtin:aurora':'Slowly shifting colour','builtin:fireflies':'Glowing particles at night'};
const KIND={video:'Video',image:'Image',web:'Website',html:'HTML page','built-in':'Built-in'};
function pv(it){let c='',m='';
 if(it.kind==='video'&&it.thumb)m=`<video src="${esc(it.thumb)}#t=0.5" muted preload="metadata"></video>`;
 else if(it.kind==='image'&&it.thumb)m=`<img src="${esc(it.thumb)}">`;
 else if(it.src.startsWith('builtin:'))c='g-'+it.src.slice(8);
 else if(it.kind==='web'){c='g-web';m=ic('globe')}else{c='g-html';m=ic('code')}
 return`<div class="pv ${c}">${m}</div>`}
function tile(it,rm){const on=it.src===S.current;
 return`<div class="tile${on?' on':''}" data-src="${esc(it.src)}">${pv(it)}${on?`<span class="tag">${ic('check')}Active</span>`:''}${rm?`<button class="del" data-rm="1" title="Remove from library" aria-label="Remove">${ic('trash')}</button>`:''}<div class="nm">${esc(it.name)}</div><div class="kd">${DESC[it.src]||KIND[it.kind]}</div></div>`}
const cur=()=>[...S.builtins.map(b=>({...b,kind:'built-in'})),...S.library].find(i=>i.src===S.current);
function grid(){const l=S.library.filter(i=>(flt==='all'||i.kind===flt)&&i.name.toLowerCase().includes(q.toLowerCase()));
 if(!S.library.length)return`<div class="empty"><b>Your library is empty</b><br>Add a video, GIF, image or HTML file to start building your collection.</div>`;
 if(!l.length)return`<div class="empty">No wallpapers match your search.</div>`;
 return`<div class="grid">${l.map(i=>tile(i,true)).join('')}</div>`}
const opt=(k,vals,c)=>`<select data-k="${k}">${vals.map(v=>`<option value="${v[0]}"${String(v[0])===String(c)?' selected':''}>${v[1]}</option>`).join('')}</select>`;
const sw=(k,on)=>`<label class="sw"><input type="checkbox" data-k="${k}"${on?' checked':''}><i></i></label>`;
const row=(t,d,c)=>`<div class="row"><div><b>${t}</b><small>${d}</small></div>${c}</div>`;
function render(){
 $('#nav').innerHTML=[['library','lib','My library'],['discover','dis','Discover'],['settings','set','Settings'],['perf','perf','Performance']]
  .map(n=>`<button data-t="${n[0]}" class="${tab===n[0]?'on':''}">${ic(n[1])}<span>${n[2]}</span></button>`).join('');
 let h='';
 if(tab==='library'){const c=cur();
  h=`<div class="hero">${c?pv(c):'<div class="pv"></div>'}<div><h1>${c?esc(c.name):'Nothing selected'}</h1><div class="meta">Now playing${c?' · '+KIND[c.kind]:''}</div>
  <div class="acts"><button class="btn pri" id="nx">${ic('next')}Next wallpaper</button><button class="btn" id="af">${ic('plus')}Add files</button><button class="btn" id="aw">${ic('globe')}Add website</button></div></div></div>
  <div class="bar"><div class="search">${ic('search')}<input id="q" placeholder="Search your library" value="${esc(q)}"></div>
  <div class="seg" id="seg">${[['all','All'],['video','Videos'],['image','Images'],['web','Websites'],['html','HTML']].map(f=>`<button data-f="${f[0]}" class="${flt===f[0]?'on':''}">${f[1]}</button>`).join('')}</div></div><div id="grid">${grid()}</div>`}
 if(tab==='discover')h=`<h1>Discover</h1><p class="sub">Built-in animated wallpapers. Nothing to download, very light on your PC.</p><div class="grid">${S.builtins.map(i=>tile({...i,kind:'built-in'},false)).join('')}</div>`;
 if(tab==='settings')h=`<div class="set"><h1>Settings</h1><p class="sub">Changes save automatically.</p>
  <h2>Playback</h2><div class="grp">`+
  row('Change wallpaper automatically','Cycles through your library and the built-in wallpapers',opt('rotate',[[0,'Off'],[5,'Every 5 minutes'],[15,'Every 15 minutes'],[30,'Every 30 minutes'],[60,'Every hour']],S.cfg.rotate))+
  row('Mute video sound','Videos start silent',sw('muted',S.cfg.muted))+
  row('Picture fit','How videos and images fill the screen',opt('fit',[['cover','Fill the screen'],['contain','Fit inside, with black bars']],S.cfg.fit))+`</div>
  <h2>Display</h2><div class="grp">`+
  row('Brightness','Dim the wallpaper so icons and text stand out',`<div class="rg"><input type="range" min="30" max="100" step="5" value="${S.cfg.bright}" data-k="bright"><span>${S.cfg.bright}%</span></div>`)+
  row('Show on all monitors','Uses more resources with several screens',sw('all',S.cfg.all))+`</div>
  <h2>Performance</h2><div class="grp">`+
  row('Animation frame rate','Lower uses less CPU and GPU for built-in wallpapers',opt('fps',[[15,'15 fps, lowest usage'],[24,'24 fps'],[30,'30 fps, recommended'],[60,'60 fps, smoothest']],S.cfg.fps))+
  row('Pause automatically','Freezes the wallpaper while it is hidden',opt('pauseMode',[['maximized','When any window is maximized'],['fullscreen','Only for fullscreen apps'],['never','Never']],S.cfg.pauseMode))+`</div>
  <h2>System</h2><div class="grp">`+row('Start with Windows','Runs quietly in the tray at sign-in',sw('startup',S.cfg.startup))+`</div></div>`;
 if(tab==='perf')h=`<div class="set"><h1>Performance</h1><p class="sub">What LiveWall is using right now.</p>
  <div class="stats"><div><b>${S.status.paused?'Paused':'Playing'}</b><span>Wallpaper</span></div><div><b>${S.status.mem} MB</b><span>Memory in use</span></div><div><b>${S.cfg.fps} fps</b><span>Animation limit</span></div></div>
  <ul class="tips"><li><b>Pauses when hidden</b><span>The wallpaper fully suspends when a game, video or maximized window covers the desktop, using almost no CPU or GPU.</span></li>
  <li><b>Stays out of your way</b><span>LiveWall runs at low priority, so your apps and games always get the processor first.</span></li>
  <li><b>This window is free</b><span>Closing it removes it from memory. Only the wallpaper keeps running in the tray.</span></li>
  <li><b>Recovers from crashes</b><span>If the wallpaper stops responding it reloads itself. Problems are logged to %AppData%\\LiveWall\\log.txt.</span></li>
  <li><b>Best video format</b><span>H.264 .mp4 at 1080p and 30 fps gives the lowest GPU use.</span></li></ul></div>`;
 $('#main').innerHTML=h}
function status(){const s=S.status;userP=s.user;$('#st').textContent=s.reason;$('#dot').className=s.paused?'p':'';$('#mem').textContent=s.mem+' MB in use';
 $('#pp').innerHTML=(userP?ic('play')+'Resume':ic('pause')+'Pause')}
chrome.webview.addEventListener('message',e=>{S=e.data;status();const k=JSON.stringify([S.library,S.builtins,S.current,S.cfg,tab==='perf'?S.status:0]);if(k!==last){last=k;render()}});
document.addEventListener('click',e=>{const t=e.target;
 const n=t.closest('nav button');if(n){tab=n.dataset.t;last='';render();return}
 const f=t.closest('#seg button');if(f){flt=f.dataset.f;render();return}
 if(t.closest('#af'))return send('addFiles');if(t.closest('#nx'))return send('next');
 if(t.closest('#aw')){$('#modal').classList.add('show');$('#url').focus();return}
 if(t.id==='mc')return $('#modal').classList.remove('show');
 if(t.id==='mo'){send('addUrl',$('#url').value.trim());$('#modal').classList.remove('show');return}
 if(t.closest('#pp'))return send('pause',!userP);
 const c=t.closest('.tile');if(c){if(t.closest('.del'))send('remove',c.dataset.src);else send('set',c.dataset.src)}});
document.addEventListener('input',e=>{const t=e.target;
 if(t.id==='q'){q=t.value;$('#grid').innerHTML=grid()}
 if(t.type==='range')t.nextElementSibling.textContent=t.value+'%'});
document.addEventListener('change',e=>{const t=e.target,k=t.dataset.k;if(k)send('cfg',t.type==='checkbox'?t.checked:t.value,k)});
document.addEventListener('keydown',e=>{if(e.key==='Enter'&&$('#modal').classList.contains('show'))$('#mo').click();if(e.key==='Escape')$('#modal').classList.remove('show')});
send('ready');
</script></body></html>
""";
}
