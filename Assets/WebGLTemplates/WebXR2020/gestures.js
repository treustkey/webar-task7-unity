(()=>{
 const overlay=document.createElement('div');overlay.id='ar-gestures';overlay.style.cssText='position:fixed;inset:0;display:none;touch-action:none;color:white;font:16px sans-serif';
 overlay.innerHTML='<div style="position:absolute;top:16px;left:16px;background:#132b3ddd;padding:14px;border-radius:12px">Задание 7 · WebAR<br><small>Потяните куб · два пальца — масштаб</small><br><button id="reset-cube">Вернуть в центр</button> <button id="exit-ar">Выйти из AR</button></div>';
 document.body.append(overlay);let session;
 const send=(method,value='')=>{if(unityInstance)unityInstance.SendMessage('Interactive Cube',method,value);};
 if(navigator.xr){const original=navigator.xr.requestSession.bind(navigator.xr);navigator.xr.requestSession=async(mode,options={})=>{
 if(mode==='immersive-ar'){options={...options,optionalFeatures:[...new Set([...(options.optionalFeatures||[]),'dom-overlay'])],domOverlay:{root:overlay}};}
 const s=await original(mode,options);if(mode==='immersive-ar'){session=s;overlay.style.display=s.domOverlayState?'block':'none';s.addEventListener('end',()=>{overlay.style.display='none';session=null;});}return s;};}
 overlay.querySelector('#reset-cube').onclick=()=>send('Recenter');overlay.querySelector('#exit-ar').onclick=()=>session?.end();
 function bind(surface){let pointers=new Map(),distance=0,previous=0;
 surface.addEventListener('beforexrselect',e=>e.preventDefault());
 const pos=e=>{let r=surface.getBoundingClientRect();return ((e.clientX-r.left)/r.width)+','+((e.clientY-r.top)/r.height);};
 surface.addEventListener('pointerdown',e=>{if(e.target.closest('button'))return;e.preventDefault();surface.setPointerCapture(e.pointerId);pointers.set(e.pointerId,e);if(pointers.size===1)send('TouchBegin',pos(e));if(pointers.size===2){let p=[...pointers.values()];distance=Math.hypot(p[0].clientX-p[1].clientX,p[0].clientY-p[1].clientY);}});
 surface.addEventListener('pointermove',e=>{if(!pointers.has(e.pointerId))return;e.preventDefault();pointers.set(e.pointerId,e);if(pointers.size===2){let p=[...pointers.values()],d=Math.hypot(p[0].clientX-p[1].clientX,p[0].clientY-p[1].clientY);if(distance>0)send('TouchScale',String(d/distance));distance=d;}else if(pointers.size===1)send('TouchMove',pos(e));});
 const end=e=>{pointers.delete(e.pointerId);distance=0;send('TouchEnd');};surface.addEventListener('pointerup',end);surface.addEventListener('pointercancel',end);
 surface.addEventListener('wheel',e=>{e.preventDefault();send('TouchScale',String(Math.exp(-e.deltaY*.001)));},{passive:false});}
 bind(overlay);bind(document.querySelector('#unity-canvas'));
})();
