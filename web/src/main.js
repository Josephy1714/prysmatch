import './style.css';
import * as THREE from 'three';
import { RoundedBoxGeometry } from 'three/addons/geometries/RoundedBoxGeometry.js';

const $=s=>document.querySelector(s), root=$('#world'), toast=$('#toast');
const N=6,CELL=1.9,HALF=N*CELL/2,ROAD_EXTRA=4.8;
let scene,camera,renderer,clock,raycaster,mouse,vehicles=[],occupancy=[],level=1,moves=0,escaped=0,animating=false,audioCtx=null,sfxOn=true,musicOn=false,ambienceNode=null;
const carColors=[0xc7463b,0x2464a5,0xe2a23b,0x247c68,0x7353a4,0xc9d1d2,0x293d50,0xb45b7e,0x93a34c,0xe6e0d4,0x5c7181,0x9c633e];
const themes=[
 {name:'MIDTOWN',place:'Central Business District',sky:0x9cb7c2,fog:0x9cb7c2,ground:0x63735f,lot:0x555e62,road:0x242d34,curb:0xc6c5bb,build:[0xaaa99f,0x748d99,0x9b9b91],glass:0x284957,leaf:0x47714c,sun:0xffe2bd,intensity:3.1,night:false},
 {name:'COASTLINE',place:'Harbour Promenade',sky:0x8ec4d0,fog:0x8ec4d0,ground:0x8caa87,lot:0xc4bba5,road:0x38464a,curb:0xf0e6d2,build:[0xe6d7b9,0x82aeb0,0xd5c4a4],glass:0x2b6570,leaf:0x397b5d,sun:0xffe6bf,intensity:3.3,night:false},
 {name:'INDUSTRIAL',place:'Eastside Freight Quarter',sky:0x8999a0,fog:0x8999a0,ground:0x62655e,lot:0x666766,road:0x272b2c,curb:0xb1a89a,build:[0x776c5d,0x8b7662,0x535d62],glass:0x354c54,leaf:0x526348,sun:0xe0c4a1,intensity:2.3,night:false},
 {name:'OLD TOWN',place:'Heritage Market Square',sky:0xc5b8a0,fog:0xc5b8a0,ground:0x9b9277,lot:0xb6a88e,road:0x48443e,curb:0xe0d3b8,build:[0xc5a47b,0xa9785d,0xd1bd9a],glass:0x3d555b,leaf:0x597348,sun:0xffd6a0,intensity:2.6,night:false},
 {name:'NEON DISTRICT',place:'Downtown After Dark',sky:0x111d31,fog:0x172438,ground:0x202b30,lot:0x30383e,road:0x11191f,curb:0x56616a,build:[0x263442,0x303348,0x293b48],glass:0x16394b,leaf:0x254d42,sun:0x91b8ff,intensity:.65,night:true},
 {name:'RAIN CITY',place:'West End After Rain',sky:0x4e6673,fog:0x536975,ground:0x3c514d,lot:0x444e52,road:0x171f25,curb:0x7b8b8c,build:[0x53616b,0x657178,0x45535e],glass:0x1a3544,leaf:0x345443,sun:0xb5d0e0,intensity:1.15,night:true}
];
const std=(c,r=.7,m=0)=>new THREE.MeshStandardMaterial({color:c,roughness:r,metalness:m});
const rounded=(parent,w,h,d,material,x=0,y=0,z=0,r=.12)=>{const o=new THREE.Mesh(new RoundedBoxGeometry(w,h,d,4,r),material);o.position.set(x,y,z);o.castShadow=true;o.receiveShadow=true;parent.add(o);return o};
const cube=(parent,w,h,d,material,x=0,y=0,z=0)=>{const o=new THREE.Mesh(new THREE.BoxGeometry(w,h,d),material);o.position.set(x,y,z);o.castShadow=true;o.receiveShadow=true;parent.add(o);return o};
const cyl=(parent,r,len,material,x,y,z,rotZ=0)=>{const o=new THREE.Mesh(new THREE.CylinderGeometry(r,r,len,20),material);o.position.set(x,y,z);o.rotation.z=rotZ;o.castShadow=true;parent.add(o);return o};
function makeCar(color,id,length){
 const g=new THREE.Group();g.userData.vehicle=id;
 const paint=new THREE.MeshPhysicalMaterial({color,roughness:.27,metalness:.48,clearcoat:1,clearcoatRoughness:.16});
 const dark=std(0x11181c,.8), glass=new THREE.MeshPhysicalMaterial({color:0x183744,roughness:.16,metalness:.38,clearcoat:1,transparent:true,opacity:.94});
 const chrome=std(0xb7c4c8,.23,.85),lamp=new THREE.MeshStandardMaterial({color:0xffe9bd,emissive:0xffd58b,emissiveIntensity:.45});
 const tail=new THREE.MeshStandardMaterial({color:0x8c171b,emissive:0xe32128,emissiveIntensity:.5});
 const depth=length*CELL*.72,width=1.26,bodyY=.48;
 rounded(g,width,bodyY,depth,paint,0,.5,0,.17);
 rounded(g,width*.82,.13,depth*.22,paint,0,.76,depth*.34,.07);
 rounded(g,width*.82,.12,depth*.2,paint,0,.74,-depth*.36,.06);
 const cabLen=Math.min(depth*.58,1.82),cabZ=depth*.015;
 rounded(g,width*.79,.53,cabLen,paint,0,.91,cabZ,.15);
 rounded(g,width*.72,.37,cabLen*.88,glass,0,.96,cabZ,.12);
 rounded(g,width*.76,.1,cabLen*.48,paint,0,1.2,cabZ,.07);
 // Window pillars and chrome beltline
 for(const x of [-width*.4,width*.4]){cube(g,.065,.39,cabLen*.92,paint,x,.96,cabZ);cube(g,.022,.022,depth*.68,chrome,x,.69,0)}
 // Front/rear fascia, grille and lamps
 rounded(g,width*.72,.15,.14,paint,0,.46,depth/2-.015,.045);
 rounded(g,width*.72,.15,.14,paint,0,.46,-depth/2+.015,.045);
 rounded(g,.46,.1,.035,chrome,0,.54,depth/2+.07,.02);
 for(const x of [-.48,.48]){rounded(g,.24,.105,.06,lamp,x,.58,depth/2-.04,.03);rounded(g,.24,.105,.06,tail,x,.58,-depth/2+.04,.03)}
 // Side mirrors and door handles
 for(const x of [-.77,.77]){rounded(g,.16,.1,.2,paint,x,.86,cabZ+cabLen*.3,.04);cube(g,.028,.028,.52,chrome,x,.63,0)}
 const wheels=[];
 for(const x of [-.75,.75])for(const z of [-depth*.34,depth*.34]){
  const wg=new THREE.Group();wg.position.set(x,.29,z);g.add(wg);
  const tire=new THREE.Mesh(new THREE.CylinderGeometry(.27,.27,.17,24),dark);tire.rotation.z=Math.PI/2;tire.castShadow=true;wg.add(tire);
  const rim=new THREE.Mesh(new THREE.CylinderGeometry(.18,.18,.18,20),chrome);rim.rotation.z=Math.PI/2;wg.add(rim);
  const hub=new THREE.Mesh(new THREE.CylinderGeometry(.07,.07,.19,16),std(0x414a50,.3,.75));hub.rotation.z=Math.PI/2;wg.add(hub);
  wheels.push(wg);
 }
 // Rear-view mirror, exhaust and subtle roof antenna
 rounded(g,.07,.08,.17,dark,0,1.27,-cabZ-cabLen*.3,.03);
 for(const x of [-.43,.43])cyl(g,.045,.1,chrome,x,.42,-depth/2,.0);
 g.traverse(o=>{if(o.isMesh)o.userData.vehicle=id});
 return {group:g,wheels,tail};
}
function clearScene(){scene.traverse(o=>{if(o.geometry)o.geometry.dispose();if(Array.isArray(o.material))o.material.forEach(m=>m.dispose());else if(o.material)o.material.dispose()});scene.clear()}
function building(x,z,w,d,h,color,theme,style=0){
 const g=new THREE.Group();g.position.set(x,0,z);scene.add(g);
 const body=std(color,.78,.08);rounded(g,w,h,d,body,0,h/2,0,.14);
 const roof=std(theme.night?0x101b27:0x353e42,.6,.3);cube(g,w+.18,.2,d+.18,roof,0,h+.08,0);
 const floors=Math.max(2,Math.floor(h/1.8)),cols=Math.max(2,Math.floor(w/1.45));
 const glass=new THREE.MeshStandardMaterial({color:theme.glass,roughness:.2,metalness:.3,emissive:theme.night?theme.glass:0x000000,emissiveIntensity:theme.night?.18:0});
 for(let f=0;f<floors;f++)for(let i=0;i<cols;i++){
  const wx=-w/2+(i+.5)*w/cols;
  const win=rounded(g,w/cols*.57,.78,.045,glass,wx,1.05+f*1.75,d/2+.035,.035);
  if(style===1)win.rotation.y=0;
 }
 cube(g,w*.68,.32,.11,std(theme.night?0x1d3042:0x3d4546),0,1.08,d/2+.12);
 const sign=cube(g,w*.42,.09,.035,std(theme.night?0x29a6bc:0xd9b36e,.35,.25),0,1.1,d/2+.2);
 if(theme.night){sign.material.emissive.setHex(0x147e99);sign.material.emissiveIntensity=1.2}
 return g;
}
function tree(x,z,theme,variant=0){
 const trunk=std(0x604b38),leaf=std(theme.leaf,.9);
 cyl(scene,.13,1.45,trunk,x,.72,z);
 const crown=new THREE.Mesh(variant===1?new THREE.SphereGeometry(.9,12,10):new THREE.IcosahedronGeometry(1,1),leaf);
 crown.position.set(x,1.85,z);crown.scale.set(variant===1?.9:1.1,variant===1?1.25:1.05,variant===1?.9:1.05);crown.castShadow=true;scene.add(crown);
}
function buildEnvironment(themeIndex){
 clearScene();const t=themes[themeIndex];scene.background=new THREE.Color(t.sky);scene.fog=new THREE.Fog(t.fog,30,75);
 scene.add(new THREE.HemisphereLight(t.night?0x8098c0:0xe9f5ff,t.ground,t.night?.8:1.75));
 const sun=new THREE.DirectionalLight(t.sun,t.intensity);sun.position.set(-13,28,15);sun.castShadow=true;sun.shadow.mapSize.set(2048,2048);sun.shadow.camera.left=-22;sun.shadow.camera.right=22;sun.shadow.camera.top=22;sun.shadow.camera.bottom=-22;sun.shadow.bias=-.0003;scene.add(sun);
 const ground=new THREE.Mesh(new THREE.PlaneGeometry(90,90),std(t.ground,1));ground.rotation.x=-Math.PI/2;ground.position.y=-.22;ground.receiveShadow=true;scene.add(ground);
 // A continuous city street ring surrounding the parking court
 const road=new THREE.Mesh(new THREE.PlaneGeometry(25,25),std(t.road,.94));road.rotation.x=-Math.PI/2;road.position.y=-.1;road.receiveShadow=true;scene.add(road);
 const lot=new THREE.Mesh(new THREE.PlaneGeometry(13.35,13.35),std(t.lot,.86));lot.rotation.x=-Math.PI/2;lot.position.y=-.025;lot.receiveShadow=true;scene.add(lot);
 // Concrete kerb around the parking court
 const curb=std(t.curb,.9);cube(scene,13.7,.18,.22,curb,0,.02,-6.83);cube(scene,13.7,.18,.22,curb,0,.02,6.83);cube(scene,.22,.18,13.7,curb,-6.83,.02,0);cube(scene,.22,.18,13.7,curb,6.83,.02,0);
 // Marked 6x6 bays: fine painted separators and stop lines
 const stripe=std(t.night?0x8395a5:0xe5e1d4,.8);
 for(let i=0;i<=N;i++){const p=-HALF+i*CELL;cube(scene,.035,.012,13.2,stripe,p,.012,0);cube(scene,13.2,.012,.035,stripe,0,.012,p)}
 // Four clearly marked exit roads and directional lane dashes
 const lane=std(t.night?0x8bb6c6:0xe5c979,.7);
 for(let i=0;i<5;i++){const p=-4.8+i*2.4;cube(scene,.09,.014,1.15,lane,p,.005,8.8);cube(scene,.09,.014,1.15,lane,p,.005,-8.8);cube(scene,1.15,.014,.09,lane,8.8,.005,p);cube(scene,1.15,.014,.09,lane,-8.8,.005,p)}
 // Crosswalks and road arrows at each side
 const cross=std(0xe8e8df,.8);
 for(let i=0;i<6;i++){const p=-2.7+i*1.08;cube(scene,.72,.018,.18,cross,p,.006,7.7);cube(scene,.72,.018,.18,cross,p,.006,-7.7);cube(scene,.18,.018,.72,cross,7.7,.006,p);cube(scene,.18,.018,.72,cross,-7.7,.006,p)}
 // Place-specific architecture: varied blocks on the far edges
 const b=t.build;
 if(themeIndex===0){building(-4.8,15,4.8,3.5,9,b[0],t);building(0,15.8,4.4,3.5,13,b[1],t);building(4.8,15,4.6,3.5,8,b[2],t,1)}
 else if(themeIndex===1){building(-4.6,15,4.5,3.8,5,b[0],t);building(0,15.8,4.2,3.8,7,b[1],t);building(4.7,15,4.5,3.8,5.5,b[2],t);const sea=new THREE.Mesh(new THREE.PlaneGeometry(30,8),std(0x3c9da9,.3,.2));sea.rotation.x=-Math.PI/2;sea.position.set(0, -.1,22);scene.add(sea)}
 else if(themeIndex===2){building(-4.8,15,5.5,4.4,6,b[0],t);building(0,15.7,4.5,4.5,7,b[1],t);building(4.8,15,5.5,4.4,6,b[2],t);for(let i=0;i<3;i++)cube(scene,1.7,1.6,.7,std([0x9b593a,0x53616b,0x9a794c][i]),-4+i*4,.8,12.5)}
 else if(themeIndex===3){building(-4.8,15,4.7,4.1,6,b[0],t);building(0,15.6,4.7,4.1,8,b[1],t);building(4.8,15,4.7,4.1,6,b[2],t);for(let x=-5;x<=5;x+=2.5)tree(x,-14,t,1)}
 else if(themeIndex===4){building(-4.8,15,5,4,11,b[0],t);building(0,15.8,4.6,4,15,b[1],t);building(4.8,15,5,4,10,b[2],t);for(const x of [-5,0,5]){const l=new THREE.PointLight(0x38b9ff,1.2,9);l.position.set(x,3,10);scene.add(l)}}
 else{building(-4.8,15,5,4,10,b[0],t);building(0,15.8,4.6,4,12,b[1],t);building(4.8,15,5,4,9,b[2],t);for(let x=-5;x<=5;x+=2.5)tree(x,-14,t)}
 // Sidewalk furniture, planting and lamp posts
 for(const x of [-5,0,5]){const planter=std(t.night?0x34464d:0x777d65);rounded(scene,1.35,.3,1.35,planter,x,.16,-10.6,.12);tree(x,-10.6,t,x===0?1:0)}
 for(const [x,z] of [[-8.7,8.6],[8.7,8.6],[-8.7,-8.6],[8.7,-8.6]]){
  cyl(scene,.075,3.5,std(0x303a40,.45,.6),x,1.75,z);
  const head=new THREE.MeshStandardMaterial({color:0xffe4ad,emissive:0xffc66e,emissiveIntensity:t.night?2.1:.3});
  rounded(scene,.65,.12,.22,head,x,3.5,z,.06);
  if(t.night){const light=new THREE.PointLight(0xffd69b,.85,8);light.position.set(x,3.2,z);scene.add(light)}
 }
 // Roadside benches and bollards make the space feel inhabited
 for(const x of [-5.5,5.5]){rounded(scene,1.6,.13,.45,std(0x624a37),x,.55,10.7,.05);for(const dx of [-.6,.6])cube(scene,.08,.5,.08,std(0x303b3d),x+dx,.28,10.7)}
 for(let i=-2;i<=2;i++){cyl(scene,.08,.7,std(0x303a3c),i*2.5,.35,7.15);cyl(scene,.085,.12,std(0xe1b95f),i*2.5,.68,7.15)}
 // Small contextual road details
 for(const z of [-11.9,11.9]){cube(scene,8,.22,.35,curb,0,.02,z)}
}
function cellList(orient,len,lane,start){return Array.from({length:len},(_,i)=>orient==='h'?[lane,start+i]:[start+i,lane])}
function pathList(car){const {orient,len,lane,start,dir}=car;if(orient==='h')return dir<0?Array.from({length:start},(_,i)=>[lane,i]):Array.from({length:N-start-len},(_,i)=>[lane,start+len+i]);return dir<0?Array.from({length:start},(_,i)=>[i,lane]):Array.from({length:N-start-len},(_,i)=>[start+len+i,lane])}
function candidateCars(){const out=[];for(const orient of ['h','v'])for(const len of [2,3])for(let lane=0;lane<N;lane++)for(let start=0;start<=N-len;start++)for(const dir of [-1,1])out.push({orient,len,lane,start,dir,cells:cellList(orient,len,lane,start) });return out}
function generatePuzzle(n){
 const target=Math.min(14,8+Math.floor((n-1)*.22));
 for(let attempt=0;attempt<100;attempt++){
  const occ=Array.from({length:N},()=>Array(N).fill(-1)),cars=[];
  for(let k=0;k<target;k++){
   const choices=[];
   for(const c of candidateCars()){
    if(c.cells.some(([r,col])=>occ[r][col]!==-1))continue;
    const path=pathList(c);if(path.some(([r,col])=>occ[r][col]!==-1))continue;
    let score=0;
    for(const old of cars){const oldPath=pathList(old);if(oldPath.some(([r,col])=>c.cells.some(([cr,cc])=>cr===r&&cc===col)))score++}
    const longBonus=(c.len===3?Math.min(2,n/9):0);
    choices.push({...c,score:score+longBonus+Math.random()*.25});
   }
   if(!choices.length)break;
   choices.sort((a,b)=>b.score-a.score);
   const pick=choices[Math.floor(Math.random()*Math.min(3,choices.length))];
   const id=cars.length;pick.id=id;
   pick.cells.forEach(([r,col])=>occ[r][col]=id);cars.push(pick);
  }
  if(cars.length===target)return {cars,occupancy:occ};
 }
 // Conservative fallback still produces a guaranteed-solvable puzzle.
 const occ=Array.from({length:N},()=>Array(N).fill(-1)),cars=[];
 for(let lane=0;lane<N;lane++){if(cars.length>=target)break;const c={id:cars.length,orient:'h',len:2,lane,start:0,dir:-1};c.cells=cellList(c.orient,c.len,c.lane,c.start);c.cells.forEach(([r,col])=>occ[r][col]=c.id);cars.push(c)}
 return {cars,occupancy:occ};
}
function blocked(v){return pathList(v).some(([r,c])=>occupancy[r][c]!==-1&&occupancy[r][c]!==v.id)}
function worldPosition(c){if(c.orient==='h')return new THREE.Vector3((c.start+(c.len-1)/2-2.5)*CELL,.03,(c.lane-2.5)*CELL);return new THREE.Vector3((c.lane-2.5)*CELL,.03,(c.start+(c.len-1)/2-2.5)*CELL)}
function orientation(c){return c.orient==='h'?(c.dir>0?Math.PI/2:-Math.PI/2):(c.dir>0?0:Math.PI)}
function spawnLevel(n){
 vehicles.forEach(v=>scene.remove(v.group));vehicles=[];
 const puzzle=generatePuzzle(n);occupancy=puzzle.occupancy.map(r=>r.slice());
 puzzle.cars.forEach((c,i)=>{
  const model=makeCar(carColors[(i*3+n*2)%carColors.length],c.id,c.len);
  model.group.position.copy(worldPosition(c));model.group.rotation.y=orientation(c);
  scene.add(model.group);vehicles.push({...c,...model,exiting:false,decor:false});
 });
 $('#level').textContent=String(n).padStart(2,'0');$('#district').textContent=themes[Math.floor((n-1)/5)%themes.length].place;
 $('#left').textContent=vehicles.length;$('#moves').textContent='0';$('#escaped').textContent='0';
 const difficulty=$('#difficulty');if(difficulty)difficulty.textContent=vehicles.length+' CARS';$('#progress').style.width=((n-1)/29*100)+'%';
}
function say(s){toast.textContent=s;toast.classList.add('show');clearTimeout(say.t);say.t=setTimeout(()=>toast.classList.remove('show'),2100)}
function audio(){if(!audioCtx)audioCtx=new(window.AudioContext||window.webkitAudioContext)();if(audioCtx.state==='suspended')audioCtx.resume();return audioCtx}
function noiseBuffer(c,duration){const b=c.createBuffer(1,Math.floor(c.sampleRate*duration),c.sampleRate),d=b.getChannelData(0);let last=0;for(let i=0;i<d.length;i++){const white=Math.random()*2-1;last=.985*last+.015*white;d[i]=last*3}return b}
function engineStart(){if(!sfxOn)return;const c=audio(),now=c.currentTime;
 const starter=c.createBufferSource();starter.buffer=noiseBuffer(c,.34);const sf=c.createBiquadFilter();sf.type='bandpass';sf.frequency.value=850;sf.Q.value=.7;const sg=c.createGain();sg.gain.setValueAtTime(.0001,now);sg.gain.linearRampToValueAtTime(.065,now+.05);sg.gain.exponentialRampToValueAtTime(.0001,now+.33);starter.connect(sf);sf.connect(sg);sg.connect(c.destination);starter.start(now);
 const o=c.createOscillator(),sub=c.createOscillator(),f=c.createBiquadFilter(),g=c.createGain();o.type='sawtooth';sub.type='triangle';o.frequency.setValueAtTime(38,now);o.frequency.exponentialRampToValueAtTime(76,now+.42);o.frequency.exponentialRampToValueAtTime(52,now+1.25);sub.frequency.setValueAtTime(19,now);sub.frequency.exponentialRampToValueAtTime(38,now+.4);f.type='lowpass';f.frequency.setValueAtTime(170,now);f.frequency.linearRampToValueAtTime(420,now+.4);f.frequency.linearRampToValueAtTime(220,now+1.3);g.gain.setValueAtTime(.0001,now);g.gain.linearRampToValueAtTime(.085,now+.09);g.gain.exponentialRampToValueAtTime(.0001,now+1.45);o.connect(f);sub.connect(f);f.connect(g);g.connect(c.destination);o.start(now);sub.start(now);o.stop(now+1.5);sub.stop(now+1.5)}
function driveSound(dir){if(!sfxOn)return;const c=audio(),now=c.currentTime;
 const o=c.createOscillator(),sub=c.createOscillator(),filter=c.createBiquadFilter(),gain=c.createGain(),pan=c.createStereoPanner();
 o.type='sawtooth';sub.type='triangle';o.frequency.setValueAtTime(62,now);o.frequency.exponentialRampToValueAtTime(185,now+1.1);o.frequency.exponentialRampToValueAtTime(108,now+2.4);sub.frequency.setValueAtTime(31,now);sub.frequency.exponentialRampToValueAtTime(92,now+1.2);filter.type='lowpass';filter.frequency.setValueAtTime(280,now);filter.frequency.linearRampToValueAtTime(1050,now+1.15);filter.frequency.exponentialRampToValueAtTime(400,now+2.4);gain.gain.setValueAtTime(.0001,now);gain.gain.linearRampToValueAtTime(.095,now+.2);gain.gain.setValueAtTime(.075,now+1.1);gain.gain.exponentialRampToValueAtTime(.0001,now+2.55);pan.pan.value=dir*.35;o.connect(filter);sub.connect(filter);filter.connect(gain);gain.connect(pan);pan.connect(c.destination);o.start(now);sub.start(now);o.stop(now+2.6);sub.stop(now+2.6);
 const tire=c.createBufferSource();tire.buffer=noiseBuffer(c,2.1);const tf=c.createBiquadFilter(),tg=c.createGain();tf.type='highpass';tf.frequency.value=500;tg.gain.setValueAtTime(.0001,now);tg.gain.linearRampToValueAtTime(.018,now+.45);tg.gain.exponentialRampToValueAtTime(.0001,now+2.1);tire.connect(tf);tf.connect(tg);tg.connect(pan);tire.start(now);
}
function blockedSound(){if(!sfxOn)return;const c=audio(),o=c.createOscillator(),g=c.createGain();o.type='triangle';o.frequency.setValueAtTime(155,c.currentTime);o.frequency.exponentialRampToValueAtTime(95,c.currentTime+.16);g.gain.setValueAtTime(.04,c.currentTime);g.gain.exponentialRampToValueAtTime(.0001,c.currentTime+.2);o.connect(g);g.connect(c.destination);o.start();o.stop(c.currentTime+.22)}
function stopMusic(showNotice=false){musicOn=false;$('#musicToggle').textContent='SCORE PENDING';if(showNotice)say('Original soundtrack is not included yet — audio credits are required')}
function collisionSound(){if(!sfxOn)return;const c=audio(),now=c.currentTime;
 const hit=c.createBufferSource();hit.buffer=noiseBuffer(c,.22);const low=c.createBiquadFilter(),hg=c.createGain();low.type='lowpass';low.frequency.setValueAtTime(180,now);low.frequency.exponentialRampToValueAtTime(65,now+.18);hg.gain.setValueAtTime(.0001,now);hg.gain.linearRampToValueAtTime(.12,now+.012);hg.gain.exponentialRampToValueAtTime(.0001,now+.2);hit.connect(low);low.connect(hg);hg.connect(c.destination);hit.start(now);
 const thump=c.createOscillator(),tg=c.createGain();thump.type='sine';thump.frequency.setValueAtTime(78,now);thump.frequency.exponentialRampToValueAtTime(38,now+.16);tg.gain.setValueAtTime(.09,now);tg.gain.exponentialRampToValueAtTime(.0001,now+.19);thump.connect(tg);tg.connect(c.destination);thump.start(now);thump.stop(now+.2)}
function firstBlocker(v){for(const [r,c] of pathList(v)){const id=occupancy[r][c];if(id!==-1&&id!==v.id)return vehicles.find(x=>x.id===id)}return null}
function bumpIntoBlocker(v,blocker){
 if(animating||v.jammed)return;animating=true;moves++;$('#moves').textContent=moves;engineStart();
 const ownFront=v.orient==='h'?v.start+(v.dir>0?v.len-1:0):v.start+(v.dir>0?v.len-1:0);
 const blockerCell=v.orient==='h'?blocker.cells.find(([r,c])=>r===v.lane&&((c-v.start)*v.dir>0)):blocker.cells.find(([r,c])=>c===v.lane&&((r-v.start)*v.dir>0));
 if(!blockerCell){animating=false;return}
 const blockerIndex=v.orient==='h'?blockerCell[1]:blockerCell[0];
 const gap=Math.abs(blockerIndex-ownFront);
 const travel=Math.max(.28,(gap-.72)*CELL);
 const dx=v.orient==='h'?v.dir:0,dz=v.orient==='v'?v.dir:0;
 const from=v.group.position.clone(),duration=.72,t0=performance.now();
 const animate=now=>{const t=Math.min(1,(now-t0)/(duration*1000)),ease=t*t*(3-2*t);
  v.group.position.x=from.x+dx*travel*ease;v.group.position.z=from.z+dz*travel*ease;
  v.wheels.forEach(w=>w.rotation.x-=((dx||dz)*.08));
  if(t<1)requestAnimationFrame(animate);else{v.jammed=true;v.jammedBlocker=blocker.id;animating=false;collisionSound();say('COLLISION — '+(blocker.id+1)+' is blocking your way. Clear another car first.')}
 };requestAnimationFrame(animate)
}
function exitCar(v){
 if(animating)return;animating=true;moves++;$('#moves').textContent=moves;engineStart();
 const dir=v.dir,dx=v.orient==='h'?dir:0,dz=v.orient==='v'?dir:0;
 const start=v.group.position.clone(),axis=v.orient==='h'?'x':'z',edge=(dir>0?3:-3)*CELL,coord=axis==='x'?start.x:start.z;
 const straight=Math.max(0,Math.abs(edge-coord)+ROAD_EXTRA),t0=performance.now();
 const sideStart=new THREE.Vector3(start.x+dx*straight,.03,start.z+dz*straight);
 // A broad quarter-turn carries the car from the exit spur into the perimeter highway.
 const turnRadius=1.9;
 let control,end,tangent;
 if(v.orient==='h'&&dir>0){control=new THREE.Vector3(12.4,.03,sideStart.z);end=new THREE.Vector3(12.4,.03,sideStart.z+turnRadius);tangent=new THREE.Vector3(0,0,1)}
 else if(v.orient==='h'&&dir<0){control=new THREE.Vector3(-12.4,.03,sideStart.z);end=new THREE.Vector3(-12.4,.03,sideStart.z-turnRadius);tangent=new THREE.Vector3(0,0,-1)}
 else if(v.orient==='v'&&dir>0){control=new THREE.Vector3(sideStart.x,.03,12.4);end=new THREE.Vector3(sideStart.x-turnRadius,.03,12.4);tangent=new THREE.Vector3(-1,0,0)}
 else{control=new THREE.Vector3(sideStart.x,.03,-12.4);end=new THREE.Vector3(sideStart.x+turnRadius,.03,-12.4);tangent=new THREE.Vector3(1,0,0)}
 const cruise=4.6,turnDuration=1.15,straightDuration=Math.max(.9,straight*.13),total=straightDuration+turnDuration+cruise/4.2;
 setTimeout(()=>driveSound(dx||dz),260);v.tail.emissiveIntensity=1.5;
 const animate=now=>{
  const elapsed=(now-t0)/1000;let pos,tx,tz;
  if(elapsed<straightDuration){const t=Math.min(1,elapsed/straightDuration),ease=t*t*(3-2*t);pos=start.clone().add(new THREE.Vector3(dx,0,dz).multiplyScalar(straight*ease));tx=dx;tz=dz}
  else if(elapsed<straightDuration+turnDuration){const t=Math.min(1,(elapsed-straightDuration)/turnDuration),u=1-t;pos=sideStart.clone().multiplyScalar(u*u).add(control.clone().multiplyScalar(2*u*t)).add(end.clone().multiplyScalar(t*t));const deriv=control.clone().sub(sideStart).multiplyScalar(2*u).add(end.clone().sub(control).multiplyScalar(2*t));tx=deriv.x;tz=deriv.z}
  else{const t=Math.min(1,(elapsed-straightDuration-turnDuration)/(cruise/4.2));pos=end.clone().add(tangent.clone().multiplyScalar(cruise*t));tx=tangent.x;tz=tangent.z}
  v.group.position.copy(pos);v.group.rotation.y=Math.atan2(tx,tz);
  const speed=Math.hypot(tx,tz);v.wheels.forEach(w=>w.rotation.x-=speed*.16);
  if(elapsed<total)requestAnimationFrame(animate);else{
   scene.remove(v.group);v.exiting=true;v.cells.forEach(([r,c])=>occupancy[r][c]=-1);
   escaped++;$('#left').textContent=vehicles.filter(x=>!x.exiting).length;$('#escaped').textContent=escaped;animating=false;
   if(escaped===vehicles.length)winLevel();
  }
 };requestAnimationFrame(animate)
}
function winLevel(){
 const c=audio();[523.25,659.25,783.99].forEach((f,i)=>{const o=c.createOscillator(),g=c.createGain();o.type='sine';o.frequency.value=f;g.gain.setValueAtTime(.0001,c.currentTime+i*.14);g.gain.linearRampToValueAtTime(.045,c.currentTime+i*.14+.03);g.gain.exponentialRampToValueAtTime(.0001,c.currentTime+i*.14+.42);o.connect(g);g.connect(c.destination);o.start(c.currentTime+i*.14);o.stop(c.currentTime+i*.14+.45)});
 $('#winTitle').textContent='DISTRICT CLEARED';$('#winText').textContent='You freed '+vehicles.length+' vehicles in '+moves+' moves.';$('#win').classList.remove('hide');
 localStorage.gridlockProgress=Math.max(+localStorage.gridlockProgress||1,level+1);
}
function load(n){
 level=n;moves=0;escaped=0;animating=false;$('#win').classList.add('hide');$('#home').classList.add('hide');
 const themeIndex=Math.floor((n-1)/5)%themes.length;buildEnvironment(themeIndex);spawnLevel(n);stopMusic();
}
function resize(){
 const aspect=innerWidth/innerHeight,base=N*CELL+1.45,viewW=base*Math.max(1,aspect),viewH=viewW/aspect;
 camera.left=-viewW/2;camera.right=viewW/2;camera.top=viewH/2;camera.bottom=-viewH/2;camera.updateProjectionMatrix();
 renderer.setSize(innerWidth,innerHeight);renderer.setPixelRatio(Math.min(devicePixelRatio,1.6));
}
function pick(e){
 const r=renderer.domElement.getBoundingClientRect();mouse.x=(e.clientX-r.left)/r.width*2-1;mouse.y=-(e.clientY-r.top)/r.height*2+1;raycaster.setFromCamera(mouse,camera);
 const hits=raycaster.intersectObjects(scene.children,true);let id=null;
 for(const hit of hits){let o=hit.object;while(o&&o.userData.vehicle===undefined)o=o.parent;if(o&&o.userData.vehicle!==undefined){id=o.userData.vehicle;break}}
 if(id===null||animating)return;const v=vehicles.find(x=>x.id===id);if(!v||v.exiting)return;
 const blocker=firstBlocker(v);
 if(blocker){if(v.jammed){blockedSound();say('STILL BLOCKED — remove vehicle '+(blocker.id+1)+' first');return}bumpIntoBlocker(v,blocker);return}
 exitCar(v);
}
function makeLevelPicker(){
 const g=$('#levelGrid');g.innerHTML='';
 for(let i=1;i<=30;i++){const b=document.createElement('button');b.textContent=String(i).padStart(2,'0');b.disabled=i>(+localStorage.gridlockProgress||1);b.onclick=()=>{load(i);$('#levels').classList.add('hide')};g.append(b)}
 $('#levels').classList.remove('hide');
}
function loop(){requestAnimationFrame(loop);renderer.render(scene,camera)}
$('#play').onclick=()=>load(Math.min(30,+localStorage.gridlockProgress||1));
$('#next').onclick=()=>load(level===30?1:level+1);
$('#levelsBtn').onclick=makeLevelPicker;
$('#closeLevels').onclick=()=>$('#levels').classList.add('hide');
$('#sound').onclick=()=>{sfxOn=!sfxOn;$('#sound').textContent=sfxOn?'SFX ON':'SFX OFF';if(sfxOn)audio()};
$('#musicToggle').onclick=()=>stopMusic(true);
$('#homeBtn').onclick=()=>{$('#home').classList.remove('hide')};
$('#restart').onclick=()=>load(level);
$('#how').onclick=()=>$('#howModal').classList.remove('hide');
$('#closeHow').onclick=()=>$('#howModal').classList.add('hide');
$('#closeWin').onclick=()=>$('#win').classList.add('hide');
addEventListener('resize',resize);
scene=new THREE.Scene();camera=new THREE.OrthographicCamera(-7,7,15,-15,.1,120);camera.position.set(0,36,2.5);camera.lookAt(0,0,0);
renderer=new THREE.WebGLRenderer({antialias:true,powerPreference:'high-performance'});renderer.shadowMap.enabled=true;renderer.shadowMap.type=THREE.PCFSoftShadowMap;renderer.toneMapping=THREE.ACESFilmicToneMapping;renderer.toneMappingExposure=1.12;root.appendChild(renderer.domElement);
clock=new THREE.Clock();raycaster=new THREE.Raycaster();mouse=new THREE.Vector2();resize();
buildEnvironment(0);spawnLevel(1);renderer.domElement.addEventListener('pointerdown',pick);$('#home').classList.remove('hide');loop();
