import './style.css';
import * as THREE from 'three';

const $=s=>document.querySelector(s);
const root=$('#world'),toast=$('#toast');
let scene,camera,renderer,clock,raycaster,mouse,vehicles=[],level=1,moves=0,escaped=0,locked=false,selected=null,animating=false,audioCtx=null,musicOn=true,sfxOn=true,musicTimer=null,musicNodes=[],ambience=null;
const palette=[0xd94f42,0x246bba,0xe0a13b,0x278b72,0x7255a6,0xd1d6d9,0x273b4e,0xb65d86,0x9aab4a,0xe0e0d8];
const mat=(color,roughness=.65,metalness=0)=>new THREE.MeshStandardMaterial({color,roughness,metalness});
const asphalt=mat(0x30383e,.95),concrete=mat(0x9a9b94,.9),white=mat(0xe8e6dc,.8),yellow=mat(0xf4c64e,.65),glass= new THREE.MeshPhysicalMaterial({color:0x18313d,metalness:.45,roughness:.18,clearcoat:1,transparent:true,opacity:.94}),rubber=mat(0x101316,.9),chrome=mat(0xb7c1c5,.25,.85),leafMats=[mat(0x315b42),mat(0x47734b),mat(0x66844c)];
function box(parent,w,h,d,m,x=0,y=0,z=0,r=0){const o=new THREE.Mesh(new THREE.BoxGeometry(w,h,d),m);o.position.set(x,y,z);o.rotation.y=r;o.castShadow=true;o.receiveShadow=true;parent.add(o);return o}
function cylinder(parent,rad,len,m,x,y,z,rx=0,rz=0){const o=new THREE.Mesh(new THREE.CylinderGeometry(rad,rad,len,16),m);o.position.set(x,y,z);o.rotation.set(rx,0,rz);o.castShadow=true;parent.add(o);return o}
function makeCar(color,id){
 const g=new THREE.Group();g.userData={id};const paint=new THREE.MeshPhysicalMaterial({color,roughness:.28,metalness:.52,clearcoat:1,clearcoatRoughness:.16});
 // Detailed sculpted-looking lower body, bonnet and rear deck
 box(g,1.72,.48,3.12,paint,0,.57,0);box(g,1.64,.24,1.04,paint,0,.76,-.98);box(g,1.64,.22,.8,paint,0,.72,1.13);
 // cabin and panoramic glazing
 const cabin=box(g,1.38,.66,1.55,paint,0,.98,-.08);cabin.scale.y=.92;
 box(g,1.28,.48,1.38,glass,0,1.04,-.08);
 // roof, window pillars, bumpers
 box(g,1.32,.11,.72,paint,0,1.38,-.1);
 for(const x of [-.69,.69])for(const z of [-.78,.61])box(g,.09,.55,.1,paint,x,1.05,z);
 box(g,1.75,.2,.18,paint,0,.48,1.53);box(g,1.75,.2,.18,paint,0,.48,-1.55);
 // front grille and headlights, rear lamps
 box(g,.72,.16,.035,chrome,0,.57,1.625);for(const x of [-.61,.61]){box(g,.34,.14,.06,mat(0xf8e7b3,.3),x,.69,1.61);box(g,.34,.14,.06,mat(0xb92c28,.35),x,.68,-1.61)}
 // wheels with rims and hubs
 const wheels=[];for(const x of [-.88,.88])for(const z of [-.99,.99]){const w=cylinder(g,.38,.2,rubber,x,.38,z,0,Math.PI/2);const rim=cylinder(g,.22,.207,chrome,x,.38,z,0,Math.PI/2);wheels.push(w,rim);cylinder(g,.095,.215,mat(0x343b40,.3,.7),x,.38,z,0,Math.PI/2)}
 // side mirrors and door details
 for(const x of [-.92,.92]){box(g,.2,.13,.25,paint,x,.9,.48);box(g,.025,.025,.85,chrome,x,.7,-.02)}
 g.traverse(o=>{if(o.isMesh){o.userData.vehicle=id}});g.position.y=0;return {group:g,wheels};
}
function buildWorld(){
 scene=new THREE.Scene();scene.background=new THREE.Color(0x9db9c4);scene.fog=new THREE.Fog(0x9db9c4,38,95);
 camera=new THREE.PerspectiveCamera(43,innerWidth/innerHeight,.1,160);camera.position.set(18,24,28);camera.lookAt(0,0,0);
 renderer=new THREE.WebGLRenderer({antialias:true,alpha:false,powerPreference:'high-performance'});renderer.setPixelRatio(Math.min(devicePixelRatio,1.65));renderer.setSize(innerWidth,innerHeight);renderer.shadowMap.enabled=true;renderer.shadowMap.type=THREE.PCFSoftShadowMap;renderer.toneMapping=THREE.ACESFilmicToneMapping;renderer.toneMappingExposure=1.18;root.appendChild(renderer.domElement);
 clock=new THREE.Clock();raycaster=new THREE.Raycaster();mouse=new THREE.Vector2();
 scene.add(new THREE.HemisphereLight(0xe5f5ff,0x52604c,2.05));
 const sun=new THREE.DirectionalLight(0xffe4bc,3.1);sun.position.set(-16,28,14);sun.castShadow=true;sun.shadow.mapSize.set(2048,2048);sun.shadow.camera.left=-28;sun.shadow.camera.right=28;sun.shadow.camera.top=28;sun.shadow.camera.bottom=-28;sun.shadow.bias=-.00025;scene.add(sun);
 // Full urban site ground and landscaped perimeter
 const ground= new THREE.Mesh(new THREE.PlaneGeometry(100,100),mat(0x68765f,1));ground.rotation.x=-Math.PI/2;ground.position.y=-.16;ground.receiveShadow=true;scene.add(ground);
 // paved parking court
 const lot=new THREE.Mesh(new THREE.PlaneGeometry(23,19),mat(0x777d7e,.92));lot.rotation.x=-Math.PI/2;lot.position.set(-1,0,-3.5);lot.receiveShadow=true;scene.add(lot);
 // exit road and proper asphalt / markings
 const road=new THREE.Mesh(new THREE.PlaneGeometry(50,9),asphalt);road.rotation.x=-Math.PI/2;road.position.set(1,-.02,9.2);road.receiveShadow=true;scene.add(road);
 const road2=new THREE.Mesh(new THREE.PlaneGeometry(9,34),asphalt);road2.rotation.x=-Math.PI/2;road2.position.set(20,-.015,-3);road2.receiveShadow=true;scene.add(road2);
 // kerbs, sidewalks and road lane markings
 box(scene,24,.22,.35,concrete,-1,.12,6.15);box(scene,24,.22,.35,concrete,-1,.12,12.1);
 for(let x=-22;x<23;x+=5)box(scene,2.5,.018,.13,yellow,x,.005,9.2);
 for(let z=-18;z<12;z+=4)box(scene,.13,.018,2,white,20,.006,z);
 // parking bay stripes and wheel stops
 for(let x=-9;x<=7;x+=4)for(let z=-10;z<=3;z+=3.7){box(scene,.055,.018,3.35,white,x-1.35,.02,z);box(scene,.055,.018,3.35,white,x+1.35,.02,z);box(scene,2.5,.07,.16,concrete,x,.08,z-1.65)}
 // sidewalks, planted medians, street furniture
 box(scene,30,.24,2.1,concrete,-1,.02,14);box(scene,2.2,.24,30,concrete,-13,.02,-1);
 for(let x=-12;x<=12;x+=6){box(scene,1.2,.45,1.2,mat(0x667a55),x,.18,15);const trunk=cylinder(scene,.16,2.1,mat(0x6c4a30),x,1.3,15);const crown=new THREE.Mesh(new THREE.IcosahedronGeometry(1.35,1),leafMats[(x+12)/6%3]);crown.position.set(x,2.9,15);crown.scale.set(1,1.1,1);crown.castShadow=true;scene.add(crown)}
 // urban architecture: commercial block facades with windows and signs
 function building(x,z,w,d,h,base,sign){const g=new THREE.Group();g.position.set(x,0,z);scene.add(g);box(g,w,h,d,mat(base,.8),0,h/2,0);box(g,w+.25,.3,d+.25,mat(0x303a42),0,h+.12,0);
  const floors=Math.floor(h/1.8);for(let f=0;f<floors;f++)for(let i=0;i<Math.max(2,Math.floor(w/1.7));i++){const ww=w/Math.max(2,Math.floor(w/1.7))*.53;box(g,ww,.85,.035,mat(0x294b5c,.2,.3),-w/2+(i+.5)*w/Math.max(2,Math.floor(w/1.7)),1.15+f*1.8,d/2+.025)}
  box(g,w*.7,.38,.12,mat(0x24333a),0,1.2,d/2+.1);const label=new THREE.Mesh(new THREE.BoxGeometry(w*.45,.12,.035),mat(0xe4b45d,.4,.3));label.position.set(0,1.23,d/2+.18);g.add(label);return g}
 building(-18,-5,9,12,9,0xb7b3a7,'MARKET');building(-18,8,8,10,13,0x858f91,'');building(2,-19,13,9,12,0xb0a18c,'');building(18,-20,10,9,16,0x879da3,'');
 // streetlights with warm luminous heads
 for(const [x,z] of [[-12,11],[8,11],[22,5],[22,-12]]){cylinder(scene,.09,4,mat(0x313b3e),x,2,z);box(scene,.75,.12,.18,mat(0xe9d7a5,.3),x+.3,4,z);const l=new THREE.PointLight(0xffd79a,.7,9);l.position.set(x+.3,3.8,z);scene.add(l)}
 // parked background traffic on distant cross street
 for(let i=0;i<4;i++){const bg=makeCar(palette[(i+3)%palette.length],-10-i);bg.group.scale.setScalar(.82);bg.group.rotation.y=Math.PI/2;bg.group.position.set(12+i*3,.02,-23);scene.add(bg.group)}
 // decorative bollards
 for(let x=-10;x<=9;x+=3){cylinder(scene,.12,.75,mat(0x333c40),x,.38,6.4);cylinder(scene,.125,.13,yellow,x,.68,6.4)}
}
function spawnLevel(n){
 vehicles.forEach(v=>scene.remove(v.group));vehicles=[];const cols=[-7,-2.3,2.4,7.1],rows=[-8,-4,0,4];let count=Math.min(16,8+Math.floor((n-1)*.65));
 // Dense but solvable queues: cars in columns must clear from the front of each queue first.
 for(let i=0;i<count;i++){const col=i%4,row=Math.floor(i/4),x=cols[col],z=rows[row]+((n+i)%3)*.12;const model=makeCar(palette[(i*3+n)%palette.length],i);model.group.position.set(x,.03,z);model.group.rotation.y=0;scene.add(model.group);vehicles.push({id:i,group:model.group,wheels:model.wheels,x,z,exiting:false,scale:1})}
 // A few cross-lane parked vans add visual variety without blocking the exit route.
 if(n>3){for(let i=0;i<Math.min(2,Math.floor(n/5));i++){const model=makeCar(palette[(n+i+4)%palette.length],100+i);model.group.scale.set(1.12,1.08,1.12);model.group.position.set(-10+i*4,.03,-10);model.group.rotation.y=Math.PI/2;scene.add(model.group);vehicles.push({id:100+i,group:model.group,wheels:model.wheels,x:-10+i*4,z:-10,exiting:false,decor:true})}}
 $('#level').textContent=String(n).padStart(2,'0');$('#left').textContent=vehicles.filter(v=>!v.decor).length;$('#moves').textContent=moves;$('#escaped').textContent=escaped;
}
function blocked(v){return vehicles.some(o=>o!==v&&!o.exiting&&!o.decor&&Math.abs(o.x-v.x)<2.5&&o.z>v.z&&o.z-v.z<4.1)}
function say(s){toast.textContent=s;toast.classList.add('show');clearTimeout(say.t);say.t=setTimeout(()=>toast.classList.remove('show'),2100)}
function audio(){if(!audioCtx)audioCtx=new (window.AudioContext||window.webkitAudioContext)();if(audioCtx.state==='suspended')audioCtx.resume();return audioCtx}
function tone(freq,dur,type='sine',vol=.05,when=0){if(!sfxOn)return;const c=audio(),o=c.createOscillator(),g=c.createGain();o.type=type;o.frequency.setValueAtTime(freq,c.currentTime+when);g.gain.setValueAtTime(.0001,c.currentTime+when);g.gain.exponentialRampToValueAtTime(vol,c.currentTime+when+.025);g.gain.exponentialRampToValueAtTime(.0001,c.currentTime+when+dur);o.connect(g);g.connect(c.destination);o.start(c.currentTime+when);o.stop(c.currentTime+when+dur+.04)}
function engineStart(){if(!sfxOn)return;const c=audio(),o=c.createOscillator(),g=c.createGain(),f=c.createBiquadFilter();o.type='sawtooth';o.frequency.setValueAtTime(48,c.currentTime);o.frequency.exponentialRampToValueAtTime(115,c.currentTime+.45);o.frequency.exponentialRampToValueAtTime(72,c.currentTime+1.7);f.type='lowpass';f.frequency.value=260;g.gain.setValueAtTime(.0001,c.currentTime);g.gain.exponentialRampToValueAtTime(.14,c.currentTime+.08);g.gain.exponentialRampToValueAtTime(.0001,c.currentTime+1.9);o.connect(f);f.connect(g);g.connect(c.destination);o.start();o.stop(c.currentTime+2)}
function driveSound(){if(!sfxOn)return;const c=audio(),o=c.createOscillator(),g=c.createGain(),f=c.createBiquadFilter();o.type='sawtooth';o.frequency.setValueAtTime(85,c.currentTime);o.frequency.exponentialRampToValueAtTime(240,c.currentTime+1.1);o.frequency.exponentialRampToValueAtTime(130,c.currentTime+2.5);f.type='lowpass';f.frequency.setValueAtTime(450,c.currentTime);f.frequency.linearRampToValueAtTime(1300,c.currentTime+1.2);g.gain.setValueAtTime(.0001,c.currentTime);g.gain.exponentialRampToValueAtTime(.12,c.currentTime+.12);g.gain.setValueAtTime(.1,c.currentTime+1.1);g.gain.exponentialRampToValueAtTime(.0001,c.currentTime+2.6);o.connect(f);f.connect(g);g.connect(c.destination);o.start();o.stop(c.currentTime+2.7);tone(900,.12,'triangle',.025,.12)}
function startMusic(){if(!musicOn||musicTimer)return;const c=audio();const master=c.createGain();master.gain.value=.025;master.connect(c.destination);const notes=[110,130.81,164.81,146.83];let step=0;musicTimer=setInterval(()=>{if(!musicOn)return;const t=c.currentTime;const root=notes[Math.floor(step/4)%4];[root,root*1.5,root*2].forEach((f,i)=>{const o=c.createOscillator(),g=c.createGain();o.type=i===0?'triangle':'sine';o.frequency.value=f;g.gain.setValueAtTime(.0001,t);g.gain.linearRampToValueAtTime(i===0?.5:.22,t+.35);g.gain.exponentialRampToValueAtTime(.0001,t+1.8);o.connect(g);g.connect(master);o.start(t);o.stop(t+1.9)});if(step%4===0)tone(root*2,.12,'sine',.009);step++},850);musicNodes=[master]}
function stopMusic(){if(musicTimer){clearInterval(musicTimer);musicTimer=null}musicNodes.forEach(n=>{try{n.disconnect()}catch{}});musicNodes=[]}
function pointer(e){const r=renderer.domElement.getBoundingClientRect();mouse.x=(e.clientX-r.left)/r.width*2-1;mouse.y=-(e.clientY-r.top)/r.height*2+1;raycaster.setFromCamera(mouse,camera);const hits=raycaster.intersectObjects(scene.children,true);let id;for(const h of hits){let o=h.object;while(o&&!Number.isInteger(o.userData.vehicle))o=o.parent;if(o){id=o.userData.vehicle;break}}if(id===undefined)return;const v=vehicles.find(x=>x.id===id);if(!v||v.exiting||v.decor||animating)return;if(blocked(v)){tone(115,.18,'square',.035);say('PATH BLOCKED — clear the car ahead first');return}exitCar(v)}
function exitCar(v){animating=true;moves++;$('#moves').textContent=moves;engineStart();setTimeout(driveSound,330);const start=v.group.position.clone(),duration=2.8,t0=clock.elapsedTime;const animate=()=>{const t=Math.min(1,(clock.elapsedTime-t0)/duration),ease=t*t*(3-2*t);v.group.position.z=start.z+ease*17;v.group.position.x=start.x+Math.sin(ease*Math.PI/2)*5;v.group.rotation.y=-Math.min(1,ease)*.55;v.wheels.forEach(w=>{if(w.geometry.type==='CylinderGeometry')w.rotation.x-=.35});v.group.position.y=.03+Math.sin(t*Math.PI)*.035;if(t<1)requestAnimationFrame(animate);else{scene.remove(v.group);v.exiting=true;escaped++;$('#left').textContent=vehicles.filter(x=>!x.decor&&!x.exiting).length;$('#escaped').textContent=escaped;animating=false;if(escaped>=vehicles.filter(x=>!x.decor).length)winLevel()}};requestAnimationFrame(animate)}
function winLevel(){locked=true;tone(523,.3,'sine',.06);tone(659,.3,'sine',.05,.18);tone(784,.55,'sine',.05,.36);$('#winTitle').textContent='LOT CLEARED';$('#winText').textContent='You freed every vehicle in '+moves+' moves.';$('#win').classList.remove('hide');localStorage.gridlockProgress=Math.max(+localStorage.gridlockProgress||1,level+1)}
function load(n){level=n;moves=0;escaped=0;locked=false;animating=false;$('#win').classList.add('hide');$('#home').classList.add('hide');spawnLevel(n);startMusic()}
function makeLevelPicker(){const g=$('#levelGrid');g.innerHTML='';for(let i=1;i<=30;i++){const b=document.createElement('button');b.textContent=String(i).padStart(2,'0');b.disabled=i>(+localStorage.gridlockProgress||1);b.onclick=()=>{load(i);$('#levels').classList.add('hide')};g.append(b)}$('#levels').classList.remove('hide')}
function loop(){requestAnimationFrame(loop);const dt=Math.min(clock.getDelta(),.04);if(selected)selected.group.scale.lerp(new THREE.Vector3(1.025,1,1.025),.12);renderer.render(scene,camera)}
$('#play').onclick=()=>load(Math.min(30,+localStorage.gridlockProgress||1));$('#next').onclick=()=>load(level===30?1:level+1);$('#levelsBtn').onclick=makeLevelPicker;$('#closeLevels').onclick=()=>$('#levels').classList.add('hide');$('#sound').onclick=()=>{sfxOn=!sfxOn;musicOn=sfxOn;$('#sound').textContent=sfxOn?'♫':'×';if(musicOn)startMusic();else stopMusic()};$('#homeBtn').onclick=()=>{$('#home').classList.remove('hide');stopMusic()};$('#restart').onclick=()=>load(level);$('#how').onclick=()=>$('#howModal').classList.remove('hide');$('#closeHow').onclick=()=>$('#howModal').classList.add('hide');$('#closeWin').onclick=()=>$('#win').classList.add('hide');$('#musicToggle').onclick=()=>{musicOn=!musicOn;$('#musicToggle').textContent=musicOn?'MUSIC ON':'MUSIC OFF';if(musicOn)startMusic();else stopMusic()};
addEventListener('resize',()=>{camera.aspect=innerWidth/innerHeight;camera.updateProjectionMatrix();renderer.setSize(innerWidth,innerHeight);renderer.setPixelRatio(Math.min(devicePixelRatio,1.65))});
buildWorld();spawnLevel(1);renderer.domElement.addEventListener('pointerdown',pointer);$('#home').classList.remove('hide');loop();
