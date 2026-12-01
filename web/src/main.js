import * as THREE from 'three';
import './style.css';

const root=document.querySelector('#game');
const scene=new THREE.Scene();
scene.background=new THREE.Color(0x8bb8d0);
scene.fog=new THREE.Fog(0x8bb8d0,65,150);
const camera=new THREE.PerspectiveCamera(42,innerWidth/innerHeight,.1,240);
camera.position.set(0,39,49);
const renderer=new THREE.WebGLRenderer({antialias:true,powerPreference:'high-performance'});
renderer.setPixelRatio(Math.min(devicePixelRatio,1.65));
renderer.setSize(innerWidth,innerHeight);
renderer.shadowMap.enabled=true;renderer.shadowMap.type=THREE.PCFSoftShadowMap;
renderer.outputColorSpace=THREE.SRGBColorSpace;
renderer.toneMapping=THREE.ACESFilmicToneMapping;renderer.toneMappingExposure=1.12;
root.appendChild(renderer.domElement);
scene.add(new THREE.HemisphereLight(0xd9efff,0x35513c,2.0));
const sun=new THREE.DirectionalLight(0xfff3df,2.4);sun.position.set(-24,45,22);sun.castShadow=true;sun.shadow.mapSize.set(2048,2048);sun.shadow.camera.left=-42;sun.shadow.camera.right=42;sun.shadow.camera.top=52;sun.shadow.camera.bottom=-52;scene.add(sun);
const mat=(color,roughness=.8)=>new THREE.MeshStandardMaterial({color,roughness});
const grass=mat(0x277443),lineMat=new THREE.MeshBasicMaterial({color:0xeaf6e8}),white=mat(0xf4f1e7),black=mat(0x151b20),skinTones=[0x7b4933,0x9b6044,0xb87955,0x633b2d,0xd19a72].map(c=>mat(c));
const field=new THREE.Mesh(new THREE.PlaneGeometry(68,106),grass);field.rotation.x=-Math.PI/2;field.receiveShadow=true;scene.add(field);
const stripeMats=[0x2d7e49,0x287343];for(let i=0;i<10;i++){const s=new THREE.Mesh(new THREE.PlaneGeometry(68,10.6),mat(stripeMats[i%2]));s.rotation.x=-Math.PI/2;s.position.set(0,.006,-47.7+i*10.6);scene.add(s)}
function line(x,z,w,h){const m=new THREE.Mesh(new THREE.PlaneGeometry(w,h),lineMat);m.rotation.x=-Math.PI/2;m.position.set(x,.025,z);scene.add(m)}
line(0,-52,68,.18);line(0,52,68,.18);line(-34,0,.18,104);line(34,0,.18,104);line(0,0,68,.16);const circle=new THREE.Mesh(new THREE.RingGeometry(9.05,9.22,64),lineMat);circle.rotation.x=-Math.PI/2;circle.position.y=.03;scene.add(circle);
function box(x,y,z,w,h,d,material){const m=new THREE.Mesh(new THREE.BoxGeometry(w,h,d),material);m.position.set(x,y,z);m.castShadow=true;m.receiveShadow=true;scene.add(m);return m}
for(const z of [-52,52]){box(0,1.25,z,15,2.5,.35,white);box(-7.5,1.25,z, .35,2.5,4,white);box(7.5,1.25,z,.35,2.5,4,white);box(0,2.5,z,15,.2,.3,white);line(0,z<0?-40:40,40,.15);line(0,z<0?-40:40,.15,24)}
// Stand tiers and roof silhouettes give the pitch a contained stadium atmosphere.
for(const side of [-1,1]){const stand=box(side*39,5,0,9,10,105,mat(side<0?0x24394b:0x1c3042));stand.position.x=side*39;for(let row=0;row<5;row++){const band=box(side*39,1.3+row*1.55,0,9.2,.18,105,mat(row%2?0x52677a:0x3d5265));band.position.x=side*39}}
const ballGeo=new THREE.SphereGeometry(.36,20,16);const ball=new THREE.Mesh(ballGeo,white);ball.castShadow=true;ball.position.set(0,.36,0);scene.add(ball);const ballLines=new THREE.Group();ball.add(ballLines);for(let i=0;i<5;i++){const patch=new THREE.Mesh(new THREE.CircleGeometry(.105,6),black);patch.position.set(Math.sin(i*1.25)*.23,Math.cos(i*1.25)*.23,.24);patch.lookAt(new THREE.Vector3(patch.position.x*2,patch.position.y*2,1));ballLines.add(patch)}
const teams=[{name:'Nairobi Comets',color:0x0879d1,short:0xf4f8ff,home:true},{name:'Coastal United',color:0xe84c39,short:0xf9e8df,home:false}];
const names=['Jay','Joseph','Lameck','Scott','Einstein','Ernest','Musa','Brian','Kevin','Daniel','Ethan','Noah','Amani','Timo','Kato','Zuri','Sam','Leo','Mika','Owen','Alex','Juma'];
const formations=[[-26,-38],[-9,-39],[9,-39],[26,-38],[-18,-22],[0,-24],[18,-22],[-24,-7],[-8,-5],[8,-5],[24,-7]];
const awayForm=[[-26,38],[-9,39],[9,39],[26,38],[-18,22],[0,24],[18,22],[-24,7],[-8,5],[8,5],[24,7]];
const players=[];let controlled=null,paused=false,elapsed=0,half=1,homeScore=0,awayScore=0,ballOwner=null,ballVel=new THREE.Vector3(),lastTouch=0;
const v=(x=0,y=0,z=0)=>new THREE.Vector3(x,y,z);
function capsule(parent,r1,r2,len,material,y){const mesh=new THREE.Mesh(new THREE.CylinderGeometry(r1,r2,len,10),material);mesh.position.y=y;mesh.castShadow=true;parent.add(mesh);return mesh}
function makePlayer(team,index){const g=new THREE.Group();scene.add(g);const skin=skinTones[(index*3+team*2)%skinTones.length],kit=mat(teams[team].color),shorts=mat(teams[team].short),boots=mat(0x171b21),socks=mat(teams[team].color);
const torso=new THREE.Mesh(new THREE.CapsuleGeometry(.48,.72,5,10),kit);torso.position.y=1.55;torso.castShadow=true;g.add(torso);
const neck=capsule(g,.13,.13,.22,skin,2.08);const head=new THREE.Mesh(new THREE.SphereGeometry(.29,16,14),skin);head.position.y=2.42;head.scale.set(.86,1.06,.92);head.castShadow=true;g.add(head);
const hair=mat([0x17130f,0x281b15,0x38261d,0x111820][index%4]);const cap=new THREE.Mesh(new THREE.SphereGeometry(.295,14,10,0,Math.PI*2,0,Math.PI*.53),hair);cap.position.y=2.52;cap.castShadow=true;g.add(cap);
const nose=new THREE.Mesh(new THREE.SphereGeometry(.055,8,8),skin);nose.position.set(0,2.39,.27);g.add(nose);
const shortsMesh=new THREE.Mesh(new THREE.CapsuleGeometry(.37,.28,4,8),shorts);shortsMesh.position.y=.98;g.add(shortsMesh);
const limbs=[];for(const side of [-1,1]){const shoulder=new THREE.Group();shoulder.position.set(side*.48,1.85,0);g.add(shoulder);capsule(shoulder,.13,.105,.58,skin,-.3);const leg=new THREE.Group();leg.position.set(side*.21,1.02,0);g.add(leg);capsule(leg,.16,.12,.68,skin,-.36);const sock=new THREE.Mesh(new THREE.CylinderGeometry(.13,.14,.38,9),socks);sock.position.y=-.58;leg.add(sock);const boot=new THREE.Mesh(new THREE.BoxGeometry(.23,.14,.42),boots);boot.position.set(0,-.82,.12);boot.castShadow=true;leg.add(boot);limbs.push({shoulder,leg,side})}
const shirtNo=new THREE.Mesh(new THREE.PlaneGeometry(.22,.26),mat(0xffffff));shirtNo.position.set(0,1.6,.485);g.add(shirtNo);
const p={group:g,team,index,name:names[(index+team*11)%names.length],homePos:v(team?awayForm[index][0]:formations[index][0],0,team?awayForm[index][1]:formations[index][1]),limbs,speed:5.5+(index%4)*.25,stamina:1,hasBall:false,phase:Math.random()*6.28};p.group.position.copy(p.homePos);players.push(p);return p}
for(let t=0;t<2;t++)for(let i=0;i<11;i++)makePlayer(t,i);
controlled=players[7];controlled.group.scale.setScalar(1.02);
function nearest(team,pos){let best=null,d=1e9;for(const p of players)if(p.team===team){const q=p.group.position.distanceToSquared(pos);if(q<d){d=q;best=p}}return best}
function giveBall(p){if(ballOwner)ballOwner.hasBall=false;ballOwner=p;if(p)p.hasBall=true}
function resetKickoff(){giveBall(players[9]);ball.position.set(0,.36,0);ballVel.set(0,0,0);players.forEach(p=>{p.group.position.copy(p.homePos);p.group.rotation.y=p.team===0?0:Math.PI})}
resetKickoff();
const clockEl=document.querySelector('#clock'),msg=document.querySelector('#message'),homeEl=document.querySelector('#homeScore'),awayEl=document.querySelector('#awayScore'),overlay=document.querySelector('#overlay');
function say(s){msg.textContent=s;msg.style.opacity=1;clearTimeout(say.timer);say.timer=setTimeout(()=>msg.style.opacity=.0,1800)}
function score(team){if(team===0)homeScore++;else awayScore++;homeEl.textContent=homeScore;awayEl.textContent=awayScore;say('GOOOAL!');giveBall(null);setTimeout(resetKickoff,1200)}
function kick(power,loft=false,through=false){if(!controlled)return;const target=controlled.group.position.clone();const goalZ=controlled.team===0?-53:53;let dir=v(0,0,goalZ-target.z).normalize();if(!through){const candidates=players.filter(p=>p.team===controlled.team&&p!==controlled).sort((a,b)=>a.group.position.distanceToSquared(target)-b.group.position.distanceToSquared(target));if(candidates.length&&power<12){dir=candidates[0].group.position.clone().sub(target).normalize();dir.y=loft?.25:.02;}}else{dir.x+=(Math.random()-.5)*.12;dir.y=.06}
ball.position.copy(controlled.group.position).add(v(0,1.1,.5));ballVel.copy(dir.multiplyScalar(power));if(loft)ballVel.y=5.5;giveBall(null);say(through?'THROUGH BALL':power>15?'SHOT!':'PASS')}
function steal(p){if(ballOwner&&ballOwner.team!==p.team&&p.group.position.distanceTo(ballOwner.group.position)<1.55){giveBall(p);ballVel.set(0,0,0);if(p.team===0){controlled=p;say('POSSESSION WON')}}}
function moveToward(p,target,dt,speed){const d=target.clone().sub(p.group.position);d.y=0;const dist=d.length();if(dist>.08){d.normalize();p.group.position.addScaledVector(d,Math.min(dist,speed*dt));p.group.rotation.y=Math.atan2(d.x,d.z)}}
let joy=v(),sprinting=false;
function userMove(dt){const p=controlled;if(!p)return;let dx=joy.x,dz=joy.z;if(keys.has('ArrowLeft')||keys.has('a'))dx-=1;if(keys.has('ArrowRight')||keys.has('d'))dx+=1;if(keys.has('ArrowUp')||keys.has('w'))dz-=1;if(keys.has('ArrowDown')||keys.has('s'))dz+=1;const len=Math.hypot(dx,dz);if(len>.1){dx/=Math.max(1,len);dz/=Math.max(1,len);const sp=p.speed*(sprinting?1.45:1);p.group.position.x+=dx*sp*dt;p.group.position.z+=dz*sp*dt;p.group.rotation.y=Math.atan2(dx,dz)}p.group.position.x=THREE.MathUtils.clamp(p.group.position.x,-32,32);p.group.position.z=THREE.MathUtils.clamp(p.group.position.z,-50,50);if(ballOwner===p&&p.group.position.distanceTo(ball.position)>1.2)ballOwner=null}
function ai(dt){for(const p of players){if(p===controlled)continue;const own=ballOwner===p;let target=p.homePos.clone();if(!ballOwner){if(nearest(p.team,ball.position)===p)target=ball.position.clone()}else if(ballOwner.team!==p.team){if(nearest(p.team,ballOwner.group.position)===p)target=ballOwner.group.position.clone();else target.lerp(ballOwner.group.position,.16)}else if(p.team===ballOwner.team){if(p.index===9||p.index===10)target.z+=p.team===0?-5:5;target.x+=Math.sin(elapsed*.45+p.index)*1.2}
if(own){const goal=p.team===0?-52:52;const toward=v(0,0,goal-p.group.position.z);if(Math.abs(toward.z)<19&&Math.random()<dt*.7){ball.position.copy(p.group.position).add(v(0,1,0));ballVel.set((Math.random()-.5)*3,1.5,Math.sign(toward.z)*15);giveBall(null)}else moveToward(p,v(p.group.position.x*.72,0,goal),dt,p.speed*.65)}else moveToward(p,target,dt,p.speed*(p.team===ballOwner?.team?1:.92));steal(p)}
}
function animatePlayers(t){for(const p of players){const moving=p.group.position.distanceTo(p.homePos)>.4||p===controlled&&joy.length()>.1;for(const l of p.limbs){const swing=moving?Math.sin(t*9+p.phase+(l.side>0?Math.PI:0))*.58:Math.sin(t*2+p.phase)*.035;l.leg.rotation.x=swing;l.shoulder.rotation.x=-swing*.55}p.group.position.y=Math.abs(Math.sin(t*9+p.phase))*(moving?.045:0)}}
function updateBall(dt){if(ballOwner){const p=ballOwner;const forward=v(Math.sin(p.group.rotation.y)*.7,0,Math.cos(p.group.rotation.y)*.7);ball.position.copy(p.group.position).add(forward).add(v(0,.38,0));ball.rotation.x+=dt*4;ball.rotation.z+=dt*3}else{ballVel.y-=9.8*dt;ball.position.addScaledVector(ballVel,dt);if(ball.position.y<.36){ball.position.y=.36;ballVel.y=Math.abs(ballVel.y)>.8?ballVel.y*-.42:0;ballVel.x*=.985;ballVel.z*=.985}ball.rotation.x+=dt*ballVel.z*1.7;ball.rotation.z-=dt*ballVel.x*1.7}
if(ball.position.z<-52.3&&Math.abs(ball.position.x)<7.4)score(0);if(ball.position.z>52.3&&Math.abs(ball.position.x)<7.4)score(1);ball.position.x=THREE.MathUtils.clamp(ball.position.x,-33,33);if(Math.abs(ball.position.z)>53){ball.position.z=Math.sign(ball.position.z)*53;ballVel.z*=-.35}
if(!ballOwner){const p=nearest(0,ball.position);if(p&&p.group.position.distanceTo(ball.position)<1.15&&ball.position.y<1.6){giveBall(p);controlled=p;say('BALL CONTROL')}}}
function updateCamera(dt){const target=controlled?controlled.group.position:v();const desired=v(target.x*.25,37,target.z+46);camera.position.lerp(desired,1-Math.exp(-dt*1.6));camera.lookAt(target.x*.2,0,target.z-2)}
function updateClock(dt){elapsed+=dt;const gameSeconds=Math.floor(elapsed*1.65);const total=gameSeconds%540;const minutes=Math.floor(total/60),seconds=total%60;clockEl.textContent=String(minutes).padStart(2,'0')+':'+String(seconds).padStart(2,'0');if(half===1&&gameSeconds>=540){half=2;elapsed=0;say('HALF TIME');giveBall(null);setTimeout(()=>{players.forEach(p=>{p.team===0?p.homePos.z*=-1:p.homePos.z*=-1});resetKickoff();say('SECOND HALF')},3500)}else if(half===2&&gameSeconds>=540){paused=true;document.querySelector('#overlayTitle').textContent='FULL TIME';document.querySelector('#overlayText').textContent='Nairobi Comets '+homeScore+' — '+awayScore+' Coastal United';overlay.classList.remove('hidden')}}
const keys=new Set();addEventListener('keydown',e=>{keys.add(e.key);if(e.key===' '){e.preventDefault();kick(17)}if(e.key==='Shift')sprinting=true});addEventListener('keyup',e=>{keys.delete(e.key);if(e.key==='Shift')sprinting=false});
document.querySelectorAll('[data-action]').forEach(b=>{const action=b.dataset.action;const down=e=>{e.preventDefault();if(action==='shoot')kick(20);if(action==='pass')kick(9);if(action==='through')kick(14,false,true);if(action==='switch'){const team=players.filter(p=>p.team===0);controlled=team[(team.indexOf(controlled)+1)%team.length]}if(action==='tackle'){for(const p of players)if(p.team!==0&&p.group.position.distanceTo(controlled.group.position)<2.3)steal(controlled)}if(action==='sprint')sprinting=true};const up=()=>{if(action==='sprint')sprinting=false};b.addEventListener('pointerdown',down);b.addEventListener('pointerup',up);b.addEventListener('pointercancel',up);b.addEventListener('contextmenu',e=>e.preventDefault())});
const zone=document.querySelector('#stick-zone'),knob=document.querySelector('#knob');let pointer=null;zone.addEventListener('pointerdown',e=>{pointer=e.pointerId;zone.setPointerCapture(pointer);stick(e)});zone.addEventListener('pointermove',e=>{if(e.pointerId===pointer)stick(e)});function stick(e){const r=zone.getBoundingClientRect(),cx=r.left+r.width/2,cy=r.top+r.height/2;let x=(e.clientX-cx)/(r.width*.32),z=(e.clientY-cy)/(r.height*.32);const l=Math.hypot(x,z);if(l>1){x/=l;z/=l}joy.set(x,0,z);knob.style.transform='translate('+x*27+'px,'+z*27+'px)'}function endStick(){pointer=null;joy.set(0,0,0);knob.style.transform='translate(0,0)'}zone.addEventListener('pointerup',endStick);zone.addEventListener('pointercancel',endStick);
document.querySelector('#pauseBtn').onclick=()=>{paused=true;document.querySelector('#overlayTitle').textContent='MATCH PAUSED';document.querySelector('#overlayText').textContent='Take a breather, then get back out there.';overlay.classList.remove('hidden')};document.querySelector('#resumeBtn').onclick=()=>{paused=false;overlay.classList.add('hidden')};document.querySelector('#restartBtn').onclick=()=>{homeScore=awayScore=0;homeEl.textContent=awayEl.textContent='0';elapsed=0;half=1;paused=false;resetKickoff();overlay.classList.add('hidden')};
let last=performance.now();function frame(now){requestAnimationFrame(frame);const dt=Math.min((now-last)/1000,.04);last=now;if(!paused){userMove(dt);ai(dt);updateBall(dt);animatePlayers(now/1000);updateCamera(dt);updateClock(dt)}renderer.render(scene,camera)}requestAnimationFrame(frame);
addEventListener('resize',()=>{camera.aspect=innerWidth/innerHeight;camera.updateProjectionMatrix();renderer.setSize(innerWidth,innerHeight);renderer.setPixelRatio(Math.min(devicePixelRatio,1.65))});
document.addEventListener('visibilitychange',()=>{if(document.hidden)paused=true});
say('KICK OFF');
