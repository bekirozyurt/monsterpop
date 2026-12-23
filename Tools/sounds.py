"""Build the original Monster Pop sound bank. Python standard library only."""
from math import cos, sin, pi, exp, tanh
from pathlib import Path
from random import Random
import sys, wave, struct

ROOT = Path(__file__).resolve().parents[1] / "Assets/Resources/Sounds"
ROOT.mkdir(parents=True, exist_ok=True)
RATE = 44100
rand = Random(41)
bank = {}

def note(buf, start, duration, pitch, strength, end=None, kind="wood"):
    offset=int(start*RATE)
    size=int(duration*RATE)
    phase=0
    for i in range(size):
        t=i/RATE
        u=i/size
        freq=pitch if end is None else pitch+(end-pitch)*(1-(1-u)**2)
        phase+=2*pi*freq/RATE
        env=min(1,t/.002)*min(1,(duration-t)/.014)
        if kind=="wood":
            value=exp(-5*u)*(sin(phase)+.24*sin(2*phase)*exp(-9*u)+.26*sin(3.98*phase)*exp(-22*u))
        elif kind=="bell":
            value=exp(-4*u)*(.63*sin(phase)+.34*sin(2.007*phase)+.12*sin(3.03*phase)*exp(-4*u))
        else:
            value=sin(pi*(u**.56))*(sin(phase)+.18*sin(2*phase))
        buf[offset+i]+=strength*env*value

def air(buf,start,duration,gain):
    lo=hi=0
    for i in range(int(duration*RATE)):
        u=i/(duration*RATE)
        r=rand.uniform(-1,1)
        hi+=(r-hi)*(.12+.32*u)
        lo+=(r-lo)*.07
        buf[int(start*RATE)+i]+=gain*(hi-lo)*sin(pi*u)**2

def make(key, notes, noises=()):
    span=max([n[0]+n[1] for n in list(notes)+list(noises)])+.01
    buf=[0.0]*int(span*RATE)
    for args in notes:note(buf,*args)
    for args in noises:air(buf,*args)
    buf=[.94*tanh(x) for x in buf]
    bank[key]=buf
    write(ROOT/(key+".wav"),buf)

def write(path,buf):
    assert all(abs(v)<1 for v in buf)
    with wave.open(str(path),"wb") as f:
        f.setparams((1,2,RATE,0,"NONE","NONE"))
        f.writeframes(struct.pack("<%dh"%len(buf),*(round(v*32767) for v in buf)))

# Muted mallets, a cushioned low pop and a small puff of air.
make("pick",[(0,.09,195,.24,330,"bubble"),(.016,.13,392,.11)])
make("button",[(0,.074,260,.24,390,"bubble"),(.027,.16,493.88,.15)])
make("swish",[(0,.12,145,.13,290,"bubble")],[(0,.14,.19)])
make("bounce",[(0,.135,267,.29,127,"bubble"),(.11,.104,193,.17,114,"bubble")])
make("land",[(0,.088,190,.16,90,"bubble"),(.04,.086,264,.10,126,"bubble")])
for i,f in enumerate([261.63,329.63,392,440,523.25],1):
    make("pop"+str(i),[(0,.118,184,.54,68,"bubble"),
          (.014,.075,210,.36,390,"bubble"),(.057,.076,304,.19,225,"bubble"),
          (.02,.275,f,.34),(.075,.23,f*1.5,.125)],[(0,.076,.19)])
make("ice",[(i*.041,.27,f,.16,None,"bell") for i,f in enumerate([659.25,784,988])],[(0,.112,.24)])
win=[(i*.115,.42,f,.46) for i,f in enumerate([329.63,392,493.88,659.25])]
win+=[(.51,.84,f,.215,None,"bell") for f in [329.63,493.88,659.25,988]]
win+=[(.51,.64,164.81,.46),(.63,.55,784,.145,None,"bell")]
make("win",win)
make("retry",[(0,.36,369.99,.32),(.15,.38,293.66,.34),(.33,.52,220,.37),(.34,.61,146.83,.25)])

# Vowel centres and relative mouth opening. The sound source has a breathy
# attack, rounded body, slight pitch drift, and smoothly moving resonances.
mouth={
    "m":(260,825,1880,.56), "u":(325,785,1860,.83),
    "o":(455,910,2190,.97), "a":(713,1210,2360,1),
    "e":(560,1670,2240,.91), "i":(355,1970,2590,.80),
    "w":(290,655,1380,.69), "r":(460,990,1330,.83)
}
def curve(nodes,u):
    v=u*(len(nodes)-1)
    j=min(len(nodes)-2,int(v))
    r=(1-cos(pi*(v-j)))/2
    return nodes[j]*(1-r)+nodes[j+1]*r

def voice(name,parts,body,texture,flutter,ambience,accent):
    buf=[0.0]*int(.492*RATE)
    species=name.rstrip("2")
    # Source texture, vowel emphasis and air differ with the character.
    softness,brightness,air_level={
        "Pip":(1.22,1.14,.19), "Miso":(.62,1.8,.18),
        "Sprout":(1.08,.75,.10), "Frost":(.9,.8,.41),
        "Ember":(.5,1.2,.3), "Boo":(1.9,.43,.38)
    }[species]
    for start,duration,pitches,phones,level in parts:
        forms=list(zip(*(mouth[k] for k in phones)))
        phase=rand.random()*.3
        breath=0
        for j in range(int(RATE*duration)):
            t=j/RATE
            u=t/duration
            f=curve(pitches,u)*(1+.009*sin(37*t)+.005*sin(73*t)+.003*sin(131*t))
            phase+=2*pi*f/RATE
            if j%12==0:
                one,two,three,open_amount=[curve(a,u) for a in forms]
                weights=[]
                for h in range(1,16):
                    freq=f*h
                    def resonance(center,width):
                        return exp(-.5*((freq-center*body)/width)**2)
                    weight=(.26+.97*resonance(one,144)+brightness*(.41*resonance(two,201)+.12*resonance(three,275)))
                    weight*=exp(-(freq/1850)**2)/h**softness
                    weights.append(weight)
            env=min(1,t/.027)*min(1,(duration-t)/.055)*(.46+.54*sin(pi*u)**.55)
            env*=1-texture*.5*(1-cos(2*pi*flutter*t))
            breath+=.19*(rand.uniform(-1,1)-breath)
            vocal=sum(a*sin(phase*(k+1)+.21*k) for k,a in enumerate(weights))
            vocal+=breath*air_level*(.3+1.55*exp(-t*29))
            if species=="Frost":vocal+=.16*sin(phase*.5)+.08*breath
            if species=="Ember":vocal+=.19*sin(phase*.51)+.11*sin(phase*1.51)+.1*breath
            if species=="Miso":vocal+=.13*sin(phase*2+.27*sin(2*pi*27*t))
            if species=="Boo":vocal+=.39*sin(phase*1.007)+.158*sin(phase*1.5)
            if species=="Pip":vocal+=.13*sin(phase*2.01)
            if species=="Sprout":vocal+=.095*sin(phase*(1+.004*cos(47*t)))
            buf[int(start*RATE)+j]+=level*env*open_amount*vocal
    for args in accent:note(buf,*args)
    if species=="Sprout":
        for start,duration,_,_,_ in parts:
            note(buf,start,duration,474,.41,146,"bubble")
            note(buf,start,.235,392 if start==parts[0][0] else 523,.34)
    if species=="Pip":
        note(buf,.011,.112,271,.22,485,"bubble")
        note(buf,.174,.202,587,.22,None,"bell")
    if species=="Ember":air(buf,.01,.34,.25)
    if species=="Frost":air(buf,.026,.155,.24)
    if species=="Boo":note(buf,.031,.41,494,.28,None,"bell")
    # A soft high-frequency roll-off and short diffuse room reflections.
    for _ in range(2):
        prev=0
        for i,v in enumerate(buf):
            prev+=.24*(v-prev)
            buf[i]=prev
    original=buf[:]
    for delay,gain in [(.023,.075),(.044,.054),(.072,.041)]:
        offset=int(delay*RATE)
        for i in range(len(buf)-offset):buf[i+offset]+=gain*ambience*original[i]
    peak=max(map(abs,buf))
    rms=(sum(x*x for x in buf)/len(buf))**.5
    gain=min(.68/peak,.144/rms)
    buf=[tanh(v*gain)*min(1,(len(buf)-i)/882) for i,v in enumerate(buf)]
    write(ROOT/("voice"+name+".wav"),buf)
    bank[name]=buf

# Pip: light little chuckles. Miso: a contented purr that opens into a meow.
voice("Pip",[(.01,.167,[285,429,376,293],"uee",.89),(.163,.218,[315,470,420,326],"eio",1)],
      1.03,.045,19,1,[(.01,.165,392,.11),(.18,.23,523,.096)])
voice("Pip2",[(.016,.258,[262,345,445,412,311],"moue",1),(.261,.123,[347,405,335],"eu",.80)],
      1.05,.06,23,1,[(.025,.19,330,.09),(.24,.16,440,.076)])
voice("Miso",[(0,.408,[189,233,365,377,301,186,169],"mmieeou",1)],
      1.02,.18,26,.8,[(0,.20,158,.11,135,"bubble")])
voice("Miso2",[(0,.373,[163,221,248,302,319,241],"mmmeeo",1)],
      .98,.24,23,.75,[(.095,.24,186,.1,195,"bubble")])
# Sprout: a mellow, rubbery two-step hop.
voice("Sprout",[(.01,.197,[187,301,221,159],"weoum",.54),(.213,.156,[207,283,175,143],"ouu",.47)],
      .91,.09,13,1,[(0,.153,327,.15,128,"bubble"),(.197,.157,379,.118,154,"bubble")])
voice("Sprout2",[(0,.141,[160,227,195],"wo",.46),(.155,.242,[159,244,318,231,179],"weao",.6)],
      .90,.07,14,1,[(0,.157,197,.122,121,"bubble"),(.15,.195,294,.131,149,"bubble")])
# Frost: a large creature's warm belly laugh with two low, breathy syllables.
voice("Frost",[(0,.214,[121,184,153,110],"oaom",1),(.202,.208,[123,161,135,103],"ooum",.85)],
      .8,.24,14,1.22,[(.02,.24,133,.105,80,"bubble")])
voice("Frost2",[(0,.127,[122,157,131],"uo",.7),(.131,.14,[121,169,140],"oa",1),(.26,.163,[128,146,96],"ou",.76)],
      .83,.16,15,1.15,[(.13,.252,137,.12,83,"bubble")])
# Ember: a rolling, playful growl with a soft hiccup.
voice("Ember",[(0,.315,[134,172,198,247,228,167],"urraao",1),(.294,.117,[161,236,188],"wu",.62)],
      .89,.50,31,.7,[(.015,.294,115,.12,92,"bubble")])
voice("Ember2",[(.014,.155,[140,206,166],"ru",.69),(.155,.24,[125,166,216,149],"rrao",1)],
      .94,.51,36,.85,[(.028,.25,90,.111,162,"bubble")])
# Boo: a lilting, airy glide with a quiet harmonic companion.
voice("Boo",[(.006,.421,[232,305,370,357,331,372,382],"wuoouw",1)],
      1,.06,12,2.5,[(.053,.32,392,.115,293,"bubble"),(.115,.23,587,.055,None,"bell")])
voice("Boo2",[(0,.414,[301,390,344,228,244,259],"uuoouw",1)],
      1,.03,9,2.5,[(.014,.314,440,.117,263,"bubble")])

def preview(which,path,fx):
    sample=[0.0]*int(RATE*(.75*len(which)+.14))
    for i,name in enumerate(which):
        tracks=[(name,.68),('pop'+str(i%3+1),.29)] if fx else [(name,.9)]
        for key,gain in tracks:
            for j,v in enumerate(bank[key]):sample[int((.07+i*.75)*RATE)+j]+=gain*v
    write(path,sample)

names=["Pip","Miso","Sprout","Frost","Ember","Boo"]
if len(sys.argv)>1:preview(names,sys.argv[1],True)
if len(sys.argv)>2:preview([v for name in names for v in (name,name+"2")],sys.argv[2],False)
