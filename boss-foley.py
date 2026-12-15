from foley71 import *
# All offsets in ms relative to the instant of contact. Recordings are project-local.
# Each entry: wind-up, unblocked, fully blocked. Avoid layering three full-volume hits.
moves=[
 # Zodd
 ([(air,-64,.74,.52),(sw,-27,.85,.42)],[(hit,0,.78,.85),(flap,9,.71,.35),(rock,23,.91,.25)],[(iron,0,.83,.79),(haft,11,.87,.45),(rattle,24,.97,.21)]),
 ([(rock,-90,.64,.27),(rattle,-54,.66,.32),(air,-29,.58,.55)],[(rock,0,.64,.71),(hit,6,.59,.69),(flap,31,.7,.24)],[(ring,0,.57,.81),(rock,11,.79,.54),(iron,42,.65,.22)]),
 ([(flap,-79,-.43,.27),(sw,-49,.45,.63),(hit,-28,-.51,.35)],[(hit,0,.48,.95),(rock,7,.53,.54),(haft,29,.54,.38),(air,60,.46,.21)],[(iron,0,.48,.86),(ring,6,.57,.62),(rock,21,.61,.39),(rattle,62,.63,.34)]),
 # Rose knight
 ([(rattle,-74,.85,.28),(sw,-29,.74,.48)],[(haft,0,.82,.67),(hit,5,.8,.73),(ring,18,.68,.26)],[(ring,0,.77,.86),(iron,8,.82,.43),(rattle,38,.93,.28)]),
 ([(edge,-96,-1.25,.23),(zipper,-34,1.28,.72)],[(tick,0,.84,.46),(flap,3,.94,.52),(hit,9,.83,.69),(edge,23,1.18,.2)],[(edge,0,1.05,.79),(iron,8,.94,.59),(ring,37,1.27,.27)]),
 ([(haft,-94,.81,.41),(rock,-59,.86,.32),(air,-23,1.32,.74)],[(haft,0,.91,.59),(tick,7,1.16,.52),(hit,12,.62,.61)],[(iron,0,1.04,.78),(haft,8,.7,.55),(edge,13,1.43,.44)]),
 ([(ring,-54,-.72,.34),(air,-34,-.59,.55)],[(edge,0,.72,.54),(hit,6,.56,.8),(sw,68,.47,.41)],[(iron,0,.68,.74),(edge,5,1.12,.53),(sw,38,.55,.27)]),
 # Council: inverted sweep, wet bloom, lash, collapsing air
 ([(edge,-39,-1.35,.26),(zipper,-23,-.64,.61)],[(tick,0,.96,.61),(hit,5,.73,.72),(edge,45,.88,.21)],[(edge,0,1.19,.7),(rattle,19,.87,.48),(sw,49,.74,.26)]),
 ([(flap,-73,-.68,.32),(rock,-47,-.58,.24),(sw,-22,.52,.63)],[(flap,0,.62,.71),(hit,9,.61,.71),(rock,42,.69,.35),(flap,75,.52,.22)],[(ring,0,.62,.78),(flap,16,.65,.52),(rattle,45,.62,.35)]),
 ([(sw,-76,-.76,.32),(zipper,-25,1.45,.7)],[(flap,0,1.15,.85),(tick,5,.91,.6),(hit,14,.85,.42)],[(edge,0,1.31,.72),(iron,8,.95,.54),(flap,20,.86,.37)]),
 ([(ring,-61,-.47,.33),(air,-44,-.41,.5),(hit,-23,-.49,.62)],[(hit,0,.43,.96),(haft,4,.54,.52),(rock,14,.47,.45),(ring,42,.43,.34),(sw,72,.36,.24)],[(ring,0,.45,.88),(iron,5,.52,.62),(rock,24,.51,.59),(air,81,.44,.25)])]
demo=[]
for i,layers in enumerate(moves):
 form,slot=(3,i) if i<3 else (4,i-3) if i<7 else (5,i-7)
 cues=[]
 for k,layer in enumerate(layers):
  # Wind buffer begins 180 ms before contact; impact begins at contact.
  y=render([(n,ms+(60 if k==0 else 0),r,g) for n,ms,r,g in layer],.78)
  if k==0:
   y=y[:int(.21*S)].copy()
   y[-int(.052*S):]*=np.linspace(1,0,int(.052*S))
   y*=.52
  else:
   y=y[int(.12*S):].copy()
   y[:24]*=np.linspace(0,1,24)
   y*=.84/np.max(abs(y))
   peak=int(np.argmax(abs(y)))
   assert peak<.1*S,(i,k,peak)
  assert np.isfinite(y).all() and abs(y).max()<.9
  write(out/f'Boss{form}_{slot}_{k}.wav',y)
  cues.append(y)
 for k in (1,2):
  sample=np.zeros(S)
  sample[:len(cues[0])]+=cues[0]*.65
  start=int(.18*S)
  sample[start:start+len(cues[k])]+=cues[k]
  demo.append(sample*.91)
write(root/'首领拟音.wav',np.concatenate(demo))
print(len(moves),'moves,',len(demo),'contacts')
