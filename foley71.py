from pathlib import Path
import wave, numpy as np
root=Path(__file__).resolve().parent
samples=root/'art'/'foley-source'
samples.mkdir(exist_ok=True)
out=root/'art'/'FoleyMix'
S=32000
def clip(name):
 file=samples/(name+'.pcm')
 if not file.exists():
  prev=root.parent/'Griffith-0.6'
  if name.startswith(('swosh','hits','wood','metal','wet','PCM')):
   x=np.fromfile(next((prev/'raw').glob(name+'*')),'<i2')
  else:
   with wave.open(str(prev/'foley'/(name+'.wav'))) as w:
    a=np.frombuffer(w.readframes(w.getnframes()),'u1').reshape(-1,3)
   x=(a[:,1]+256*a[:,2].astype('i4')).astype('<i2').astype(float)
   x=x[:len(x)//6*6].reshape(-1,6).mean(axis=1)
   start=max(0,np.argmax(abs(x))-2000);x=x[start:start+18000]
  x.astype('<i2').tofile(file)
 return np.fromfile(file,'<i2').astype(float)/32768
sw='swosh-19';air='swosh-17';hit='hits_hit09';rock='wood_impact_crack07';rattle='metal_interactions_metal_interaction2';flap='wet_towel_on_body_wet_towel_on_body-05'
ring='Mace Norse Sword Blade';iron='Axe Norse Sword Blade on Blade';edge='Sabre Katana Blade on Blade';haft='Mace Spear Haft';tick='PCM_thwack-04';zipper='swosh-22'
sounds=[
 [(sw,-54,.71,.35),(iron,0,.76,.55),(hit,9,.82,.7)],
 [(rattle,-71,.74,.32),(ring,0,.64,.86),(haft,14,.72,.6),(rock,39,.65,.35)],
 [(haft,-92,1.2,.2),(air,-32,1.5,.33),(edge,0,1.2,.74),(tick,4,1,.25)],
 [(rock,-94,1.56,.19),(tick,-51,1.7,.45),(zipper,-32,1.72,.48),(haft,0,1.35,.56)],
 [(flap,-65,-.7,.25),(sw,-32,.95,.49),(tick,0,.83,.35),(flap,17,.85,.35)],
 [(hit,-65,-.64,.24),(sw,-42,.6,.46),(flap,0,.67,.77),(hit,10,.56,.84),(rock,23,.62,.44)],
 [(rock,-89,.66,.33),(rattle,-32,1.08,.31),(haft,0,.47,.64),(iron,18,.58,.64),(rock,60,1.33,.48),(edge,125,1.47,.21),(sw,186,.47,.33)],
 [(haft,-96,.88,.23),(haft,-52,.72,.23),(sw,-22,1.48,.52),(iron,0,.98,.63),(edge,16,1.5,.35),(hit,6,1.13,.51)],
 [(rock,-76,.71,.29),(tick,-37,.82,.43),(air,-28,1.28,.63),(haft,0,.83,.76),(flap,12,.76,.33),(zipper,36,1.36,.19)],
 [(flap,-63,-.56,.37),(sw,-27,.66,.39),(flap,0,.61,.46),(hit,0,.53,.51),(air,69,.67,.39),(tick,94,.67,.23),(flap,116,.79,.36)]]
def render(layers,length=.69):
 t=np.arange(round(length*S))/S-.12
 z=t*0
 for name,at,rate,gain in layers:
  x=clip(name)
  if rate<0:x=x[::-1]
  fr=np.fft.rfftfreq(len(x),1/S)*abs(rate)
  x=np.fft.irfft(np.fft.rfft(x)*(1-1/(1+(fr/60)**4))/(1+(fr/12800)**6),len(x))
  anchor=np.argmax(abs(x)) if name.startswith('swosh') or rate<0 else np.argmax(abs(x)>.17*max(abs(x)))
  u=t-at*.001
  s=np.interp(anchor+u*S*abs(rate),np.arange(len(x)),x,left=0,right=0)
  s*=np.clip((u+.12)/.04,0,1)*np.clip((.43-u)/.28,0,1)
  z+=s*gain/max(.0001,max(abs(s)))
 for n in (929,1567,2603,4075):z[n:]+=z[:-n]*.087
 z*=np.clip(np.arange(len(z))/240,0,1)*np.clip(np.arange(len(z))[::-1]/2000,0,1)
 z=np.tanh(z*.19/max(.08,np.sqrt(np.mean(z[2400:8300]**2))))
 return .82*z/max(abs(z))
def write(p,x):
 with wave.open(str(p),'wb') as w:
  w.setparams((1,2,S,0,'NONE','NONE'));w.writeframes((x*32766).astype('<i2').tobytes())
if __name__=='__main__':
 demo=[]
 for i in range(5):
  for k in [0,2,1]:
   a=sounds[5*k+i] if k!=2 else [(sw,-57,-.58,.35),(hit,0,.52,.54),(rock,16,.77,.41)]+[(n,ms+162,r,v*.76) for n,ms,r,v in sounds[i+5]]
   y=render(a,.89 if k==2 else .69)
   write(out/f'Apostle{i+7}_{k}.wav',y);demo.extend([y,np.zeros(8000)])
 write(root/'使徒拟音.wav',np.concatenate(demo))
