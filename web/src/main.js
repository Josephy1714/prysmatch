import './style.css';
const $=s=>document.querySelector(s), board=$('#board'), N=6, colors=['#429bdb','#ffb85d','#8f7de0','#45b99b','#db7181','#c8b75d','#5ab8c9'];
let level=1,moves=0,seconds=0,cars=[],undoStack=[],selected=null,drag=null,won=false,timer=null,soundOn=true,hints=3;
function layout(n){
 const target={id:0,x:0,y:2,len:2,axis:'H',target:true};
 const variants=[
  [[2,1,2],[4,0,3],[5,3,2]],
  [[2,2,2],[4,1,2],[5,0,3]],
  [[2,1,2],[3,0,3],[5,2,2]],
  [[2,2,2],[3,1,2],[5,0,3]],
  [[2,1,2],[4,0,3],[5,2,2]]
 ];
 const v=variants[(n-1)%variants.length],a=[target,...v.map((p,i)=>({id:i+1,x:p[0],y:p[1],len:p[2],axis:'V',target:false}))];
 const extras=[
  {x:0,y:4,len:2,axis:'H'},{x:3,y:5,len:2,axis:'H'},
  {x:0,y:0,len:2,axis:'H'},{x:1,y:4,len:2,axis:'H'}
 ];
 for(let i=0;i<Math.min(1+Math.floor((n-1)/5),extras.length);i++){const e={...extras[i],id:a.length,target:false};if(!a.some(c=>cells(c).some(([x,y])=>cells(e).some(([u,w])=>x===u&&y===w))))a.push(e)}
 return a;
}
const cells=c=>Array.from({length:c.len},(_,i)=>[c.x+(c.axis==='H'?i:0),c.y+(c.axis==='V'?i:0)]);
function layout(n){let a=base[(n-1)%base.length].map((v,i)=>({id:i,x:v[0],y:v[1],len:v[2],axis:v[3],target:i===0}));return a}
function occupied(skip){let s=new Set;cars.forEach(c=>{if(c!==skip)cells(c).forEach(([x,y])=>s.add(x+','+y))});return s}
function valid(c,skip){let o=occupied(skip);return cells(c).every(([x,y])=>x>=0&&y>=0&&x<6&&y<6&&!o.has(x+','+y))}
function draw(){board.innerHTML='';for(let i=0;i<36;i++){let d=document.createElement('i');d.className='cell';board.append(d)}
cars.forEach((c,i)=>{let b=document.createElement('button');b.className='car'+(c.target?' target':'')+(selected===c.id?' selected':'');b.style.setProperty('--car',c.target?'#ef6558':colors[(i+level)%colors.length]);b.style.gridColumn=(c.x+1)+' / span '+(c.axis==='H'?c.len:1);b.style.gridRow=(c.y+1)+' / span '+(c.axis==='V'?c.len:1);b.dataset.id=c.id;b.innerHTML='<span class="glass"></span><span class="wheel a"></span><span class="wheel b"></span>';b.addEventListener('pointerdown',start);board.append(b)});
$('#levelNo').textContent=String(level).padStart(2,'0');$('#moves').textContent=moves;$('#time').textContent=String(Math.floor(seconds/60)).padStart(2,'0')+':'+String(seconds%60).padStart(2,'0');$('#undo').disabled=!undoStack.length;$('#hint').textContent='HINT · '+hints;$('#progress').style.width=(level/30*100)+'%'}
function start(e){if(won)return;let c=cars.find(x=>x.id===+e.currentTarget.dataset.id);selected=c.id;drag={id:c.id,x:e.clientX,y:e.clientY,snapshot:cars.map(x=>({...x})),moved:false};board.setPointerCapture(e.pointerId);draw()}
function move(e){if(!drag)return;let c=cars.find(x=>x.id===drag.id),r=board.getBoundingClientRect(),unit=r.width/6,delta=c.axis==='H'?e.clientX-drag.x:e.clientY-drag.y,steps=Math.trunc(delta/unit);if(!steps)return;let dir=Math.sign(steps);for(let k=0;k<Math.abs(steps);k++){let n={...c};if(c.axis==='H')n.x+=dir;else n.y+=dir;if(valid(n,c)){c.x=n.x;c.y=n.y;drag.moved=true;drag.x+=c.axis==='H'?dir*unit:0;drag.y+=c.axis==='V'?dir*unit:0}else break}draw()}
function end(){if(!drag)return;if(drag.moved){undoStack.push(drag.snapshot);moves++;beep(220)}drag=null;draw();check()}
board.addEventListener('pointermove',move);board.addEventListener('pointerup',end);board.addEventListener('pointercancel',end);
function beep(f){if(!soundOn)return;try{let c=new AudioContext,o=c.createOscillator(),g=c.createGain();o.connect(g);g.connect(c.destination);o.frequency.value=f;g.gain.value=.04;o.start();o.stop(c.currentTime+.1);setTimeout(()=>c.close(),250)}catch{}}
function check(){if(cars[0].x+cars[0].len>=6){won=true;clearInterval(timer);beep(660);let stars=moves<5?3:moves<9?2:1;$('#stars').textContent='★'.repeat(stars)+'☆'.repeat(3-stars);$('#winMoves').textContent=moves+' MOVES';$('#win').classList.remove('hide');let u=+localStorage.gridlockUnlocked||1;localStorage.gridlockUnlocked=Math.max(u,level+1);localStorage['gridlockStars'+level]=Math.max(stars,+localStorage['gridlockStars'+level]||0)}}
function load(n){level=n;cars=layout(n);moves=0;seconds=0;undoStack=[];won=false;selected=null;$('#win').classList.add('hide');$('#levels').classList.add('hide');$('#home').classList.add('hide');draw();clearInterval(timer);timer=setInterval(()=>{if(!won){seconds++;draw()}},1000)}
$('#play').onclick=()=>load(Math.min(30,+localStorage.gridlockUnlocked||1));
$('#undo').onclick=()=>{if(undoStack.length&&!won){cars=undoStack.pop();moves=Math.max(0,moves-1);draw();beep(180)}};
$('#reset').onclick=()=>load(level);
$('#hint').onclick=()=>{if(hints<1||won)return;hints--;let t=cars[0],block=cars.find(c=>!c.target&&cells(c).some(([x,y])=>y===t.y&&x>=t.x+t.len));$('#toast').textContent=block?'Move the '+(block.axis==='V'?'vertical':'horizontal')+' car blocking the red car.':'Slide the red car right to escape.';$('#toast').classList.add('show');setTimeout(()=>$('#toast').classList.remove('show'),2100);draw()};
$('#next').onclick=()=>load(level===30?1:level+1);
$('#levelBtn').onclick=()=>{let g=$('#tiles');g.innerHTML='';let u=+localStorage.gridlockUnlocked||1;for(let i=1;i<=30;i++){let b=document.createElement('button');b.className='tile';b.textContent=String(i).padStart(2,'0')+'\n'+'★'.repeat(+localStorage['gridlockStars'+i]||0);b.disabled=i>u;b.onclick=()=>load(i);g.append(b)}$('#levels').classList.remove('hide')};
$('#closeLevels').onclick=()=>$('#levels').classList.add('hide');$('#homeBtn').onclick=()=>{$('#home').classList.remove('hide');clearInterval(timer)};$('#sound').onclick=()=>{soundOn=!soundOn;$('#sound').textContent=soundOn?'♪':'×'};
$('#how').onclick=()=>$('#howModal').classList.remove('hide');$('#closeHow').onclick=()=>$('#howModal').classList.add('hide');$('#closeWin').onclick=()=>$('#win').classList.add('hide');
draw();
