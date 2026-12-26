"""Original procedural score and Foley for PESTILENTIA. Python 3 standard library."""
from array import array
from math import sin, exp, tau, pi, tanh
from pathlib import Path
from random import Random
import wave
import sys

root = Path(__file__).resolve().parents[1] / "Assets/_Pestilentia/Resources/Audio"
root.mkdir(exist_ok=True)
rate = 22050

def write(name, samples, gain):
    maximum = max(map(abs, samples))
    pcm = array("h", (round(32760 * x * gain / maximum) for x in samples))
    if sys.byteorder != "little":
        pcm.byteswap()
    with wave.open(str(root / (name + ".wav")), "wb") as file:
        file.setparams((1, 2, rate, len(pcm), "NONE", ""))
        file.writeframes(pcm.tobytes())

# frequency, duration, noise fraction, pitch drop, second excitation delay
voices = {
    "Warden":(167,.39,.57,280,.066), "Breach":(116,.21,.72,225,.043),
    "Rupture":(65,.78,.68,186,.092), "Dry":(1040,.064,.76,60,0),
    "Cycle":(490,.22,.83,180,.106), "Equip":(229,.27,.85,-110,.143),
    "RemoveMagazine":(323,.18,.72,170,.06), "InsertMagazine":(176,.21,.66,-99,.041),
    "InsertShell":(665,.19,.68,-231,.072), "Metal":(1013,.18,.46,18,.02),
    "Mineral":(199,.14,.85,86,.035), "Organic":(92,.18,.61,217,.056),
    "Chalk":(515,.14,.9,205,.023), "Gear":(301,.16,.91,70,.086),
    "Jump":(136,.27,.9,-113,.057), "Land":(78,.4,.64,142,.062),
    "Heal":(460,.47,.16,-180,.123), "Damage":(84,.33,.66,195,.031),
    "Terminal":(745,.13,.12,12,.062), "Collect":(531,.21,.23,-150,.071),
    "Scan":(884,.3,.15,-235,.14), "Echo":(715,.86,.1,242,.227),
    "Dash":(145,.39,.92,-293,.083), "Spores":(136,.74,.88,87,.19),
    "Growth":(81,.82,.38,-101,.33), "Warning":(430,.38,.21,30,.17),
    "Click":(825,.055,.21,89,0), "Record":(399,.31,.09,-204,.15),
    "Survey":(214,.65,.23,61,.27), "Alarm":(351,1.45,.09,-67,.68),
    "Evacuation":(120,1.37,.84,95,.77), "Launch":(65,2.9,.68,134,.19),
    "Entry":(88,3.6,.91,-114,.95), "Impact":(53,1.6,.59,210,.14),
    "Pool":(331,.75,.84,174,.28), "Tissue":(88,1.3,.48,59,.39),
    "Hull":(121,.96,.37,18,.12), "End":(225,1.8,.15,-77,.6)
}
for species, base, length, noise in [("Skitter",910,.12,.49), ("Hollowstalker",83,.75,.34),
                                     ("Carapace",125,.52,.73), ("VeilDrifter",342,.87,.39)]:
    for action, ratio, span, sweep in [("Step",.65,.42,.34), ("Alert",1,1.25,-.77),
                                      ("Attack",.82,1,.91), ("Hurt",1.35,.77,.87),
                                      ("Death",.69,1.7,.93), ("Meal",.54,.74,.18)]:
        voices[species+action] = (base*ratio, length*span, noise, base*sweep, length*span*.33)

for name,(hz,duration,noise,sweep,repeat) in voices.items():
    rng = Random(name)
    data = [0.] * round(rate*duration)
    for start,amp,mult in [(0,1,1),(repeat,.62,1.47)]:
        if amp != 1 and not start:
            continue
        low = phase = 0.
        for i in range(round(start*rate), len(data)):
            t = max(0,i/rate-start)
            u = t/(duration-start)
            phase += tau*mult*(hz+sweep*exp(-8*u))/rate
            low += min(.88,.12+hz/2000)*(rng.uniform(-1,1)-low)
            sound = (1-noise)*(sin(phase)+.36*sin(phase*2.06)) + noise*low*2.3
            data[i] += amp*min(1,t*520)*exp(-5*u)*min(1,40*(1-u))*tanh(sound*1.6)
    write(name,data,.83 if name in ("Rupture","Breach","Warden","Impact") else .63)

# A 24-second phrase, with circular decays and a different pedal and interval set per state.
def phrase(name, notes, period, pulse, air=False):
    rng = Random(name)
    n = rate*period
    data = [0.] * n
    for j, hz in enumerate(notes):
        start = round((j*.193 % 1)*n)
        phase = 0.
        for i in range(n):
            t = i/rate
            phase += tau/rate*hz*(1+.004*sin(tau*t/period*(j+1)))
            data[(start+i)%n] += sin(pi*i/n)**2 * (sin(phase)+.17*sin(phase*2.013))/(1+j*.45)
    for j in range(pulse):
        start = int(n*j/pulse)
        hz = rng.choice(notes)*rng.choice((2,3,4))
        low = 0
        for i in range(rate*3):
            t=i/rate
            low += .09*(rng.uniform(-1,1)-low)
            x = low if air else .26*sin(tau*hz*t)+.08*sin(tau*hz*1.501*t)
            data[(start+i)%n] += min(1,t*12)*exp(-2.6*t)*x
    write(name,data,.32 if not air else .24)

for name,notes,pulse in [
    ("Voyage",[73,110,147,221,310],4), ("Foreign",[55,83,113,161],3),
    ("Living",[69,103,139,207,289],9), ("Pressure",[49,52,98,149],32),
    ("Assimilation",[65,99,137,205,277],13), ("EXODUS",[82,123,164,196,246],7),
    ("SYMBIOSIS",[59,89,121,180,241],11), ("LIMINAL",[73,110,152,219,246],6)]:
    phrase(name,notes,24,pulse)
for i,hz in enumerate([96,64,75,105,58,49,87]):
    phrase("Cave"+str(i),[hz,hz*1.51,hz*3.03],9,6+i,True)
print(len(voices), "effects, 8 score loops, 7 atmospheric loops")
