#!/usr/bin/env python3
"""Biblioteca sonora pròpia de Rescue: cap mostra externa. Reproduïble a 44,1 kHz."""
import math,random,wave,struct,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
SR=44100

def render(name,kind,duration,seed,notes=()):
 rng=random.Random(seed);phase=0.;low=0.;smooth=0.;data=[]
 for i in range(round(SR*duration)):
  t=i/SR;p=t/duration;n=rng.uniform(-1,1);low+=.025*(n-low);smooth+=.17*(n-smooth)
  attack=min(1,t/.004);tail=min(1,(duration-t)/.035)
  if kind=='shot':
   f=180+620*math.exp(-t*36);phase+=2*math.pi*f/SR
   x=(.6*math.sin(phase+2*math.sin(phase*.501))+.2*smooth)*math.exp(-t*30)+.25*low*math.exp(-t*9)
  elif kind=='boom':
   phase+=2*math.pi*(42+85*math.exp(-t*14))/SR
   x=.7*math.sin(phase)*math.exp(-t*6)+2.5*low*math.exp(-t*4)+.24*smooth*math.exp(-t*24)
  elif kind=='metal':
   x=sum(math.sin(t*2*math.pi*f)*math.exp(-t*(9+j*5)) for j,f in enumerate((173,431,731)))*.21+smooth*.4*math.exp(-t*30)
  elif kind=='whoosh':
   phase+=2*math.pi*(100+210*math.sin(p*math.pi))/SR
   x=(smooth*.65+low+math.sin(phase)*.13)*math.sin(math.pi*p)**1.5
  elif kind=='loop':
   # Tons amb cicles enters i modulació periòdica: continuïtat al punt de bucle.
   x=sum(math.sin(2*math.pi*f*t)*a for f,a in notes)
   x*=.85+.15*math.sin(2*math.pi*t/duration)
  else:
   x=0.;step=duration/(len(notes)+.8)
   for j,f in enumerate(notes):
    u=t-j*step
    if u>=0:x+=(math.sin(u*2*math.pi*f)+.25*math.sin(u*2*math.pi*f*2)+.09*math.sin(u*2*math.pi*f*3))*math.exp(-u*12)*min(1,u/.008)*.35
   x+=low*.12*math.exp(-t*15)
  data.append(x*(1 if kind=='loop' else attack*tail))
 peak=max(abs(v) for v in data) or 1
 gain=(.24 if kind=='loop' else .68)/peak
 return [max(-1,min(1,v*gain)) for v in data]

def main():
 folder=ROOT/'Assets/Audio/RescueSFX';folder.mkdir(exist_ok=True)
 specs={
 'Laser':('shot',.19),'Hostil':('shot',.27),'Bomba':('whoosh',.32),'Destruccio':('boom',.85),
 'Impacte':('metal',.22),'Xoc':('metal',.4),'TorretaTrencada':('metal',.65),'PatrullaTrencada':('boom',.65),'ArietTrencat':('metal',.55),
 'Roll':('whoosh',.5),'Feix':('whoosh',.7),
 'Avis':('chime',.32,(329.63,493.88)),'Millora':('chime',.55,(523.25,659.25,783.99)),
 'Recollida':('chime',.38,(587.33,880)),'Escut':('chime',.5,(261.63,392,523.25)),
 'Municio':('metal',.25),'Buit':('chime',.16,(146.83,)),
 'Checkpoint':('chime',.65,(392,493.88,587.33)),
 'CopJugador':('metal',.3),'MortJugador':('boom',1.0),'Reentrada':('whoosh',.65),
 'EscutBaix':('chime',.35,(220,277.18)),
 'Seleccionar':('metal',.065),'Confirmar':('chime',.25,(392,587.33)),
 'Victoria':('chime',1.3,(261.63,329.63,392,523.25)),'Derrota':('chime',1.2,(293.66,220,146.83)),
 'MotorRiu':('loop',2,((45,.7),(90,.25),(135,.1))),
 'MotorCel':('loop',2,((65,.4),(130,.3),(195,.1))),
 'MotorEspai':('loop',2,((55,.4),(110,.25),(165,.12))),
 'HistoriaAigua':('whoosh',.65),'HistoriaAgafar':('metal',.32),'HistoriaLlancar':('whoosh',.5),'HistoriaBoca':('metal',.38),
 'HistoriaMotor':('whoosh',.8),'HistoriaCanvi':('whoosh',.8),'HistoriaRaig':('whoosh',1),'HistoriaAvaria':('boom',.65),
 'HistoriaAterrar':('metal',.65),'HistoriaReunio':('chime',1,(392,493.88,587.33))}
 records=[]
 for j,(name,s) in enumerate(specs.items()):
  values=render(name,s[0],s[1],2800+j,s[2] if len(s)>2 else ())
  with wave.open(str(folder/(name+'.wav')),'wb') as f:
   f.setnchannels(1);f.setsampwidth(2);f.setframerate(SR);f.writeframes(struct.pack('<'+'h'*len(values),*(round(v*32767) for v in values)))
  records.append(dict(name=name,seconds=s[1],peak=max(abs(v) for v in values)))
 out=ROOT/'output/6h';out.mkdir(parents=True,exist_ok=True);(out/'sons-generats.json').write_text(json.dumps(records,indent=2))
if __name__=='__main__':main()
