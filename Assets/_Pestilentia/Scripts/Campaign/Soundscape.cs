using System.Collections.Generic;
using UnityEngine;
using Pestilentia.Ecology;
using Pestilentia.Player;
using Pestilentia.Weapons;
using Pestilentia.Procedural;

namespace Pestilentia.Campaign
{
    // Owned by the scene camera. Never publishes an AI stimulus or consumes Unity's random stream.
    public sealed class Soundscape : MonoBehaviour
    {
        private enum Bus { Player, Weapon, Creature, Environment, Interface, Cinema }
        private sealed class Voice
        {
            public AudioSource Source;
            public Bus Group;
            public float Gain;
            public Vector3? Origin;
        }

        private readonly Voice[] _pool=new Voice[18];
        private readonly AudioSource[] _music=new AudioSource[2];
        private readonly Dictionary<string,AudioClip> _bank=new();
        private readonly System.Random _random=new(174);
        private FlightOptions _mix;
        private Voyage _voyage;
        private PlayerController _pilot;
        private PlayerWeaponController _guns;
        private int _current;
        private float _rustle,_cry;
        private float _pressure,_research,_ambient,_evaluation,_nextHit;
        private string _final;
        private bool _scanning;
        private AudioSource Source(string label)
        {
            var node=new GameObject(label);
            node.transform.SetParent(transform,false);
            var source=node.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.dopplerLevel=0;
            source.rolloffMode=AudioRolloffMode.Linear;
            source.minDistance=1.8f;
            return source;
        }
        private AudioClip Clip(string id)
        {
            if(!_bank.TryGetValue(id,out var clip)) _bank[id]=clip=Resources.Load<AudioClip>("Audio/"+id);
            return clip;
        }
        internal void Init(FlightOptions options,Voyage voyage=null)
        {
            _mix=options;
            for(int i=0;i<_pool.Length;i++) _pool[i]=new Voice{Source=Source("Transient")};
            for(int i=0;i<2;i++)
            {
                var track=Source("Score");
                track.loop=true;track.priority=30;track.volume=0;
                _music[i]=track;
            }
            _voyage=voyage;
            if(voyage)
            {
                _pilot=voyage.World.Player;
                _guns=voyage.Body.Weapons;
                _pilot.Motor.Changed+=Motion;
                _pilot.Biology.AudioCue+=Biology;
                voyage.AudioCue+=Story;
                voyage.Body.Feedback+=Feedback;
                _guns.AudioCue+=Weapon;
                voyage.World.Audio=this;
            }
            Score(voyage?"Foreign":"Voyage");
        }
        private void OnDestroy()
        {
            if(_pilot)
            {
                if(_pilot.Motor)_pilot.Motor.Changed-=Motion;
                if(_pilot.Biology)_pilot.Biology.AudioCue-=Biology;
                if(_guns)_guns.AudioCue-=Weapon;
                if(_voyage && _voyage.Body)_voyage.Body.Feedback-=Feedback;
            }
            if(_voyage)_voyage.AudioCue-=Story;
        }
        private void Score(string name)
        {
            var clip=Clip(name);
            if(!clip || _music[_current].clip==clip)return;
            _current=1-_current;
            var track=_music[_current];
            if(track.clip!=clip){track.Stop();track.clip=clip;track.volume=0;}
            if(!track.isPlaying)track.Play();
        }
        private float Gain(Bus bus)=>bus switch
        {
            Bus.Player=>_mix.Player,Bus.Weapon=>_mix.Weapons,Bus.Creature=>_mix.Creatures,
            Bus.Environment=>_mix.Environment,Bus.Interface=>_mix.Interface,_=>_mix.Cinema
        };
        private void Play(string name,Bus bus,float level=1,Vector3? point=null,int priority=95,float pitch=1,AudioClip supplied=null)
        {
            if(point.HasValue && (point.Value-transform.position).sqrMagnitude>_mix.Range*_mix.Range)return;
            var clip=supplied?supplied:Clip(name);
            if(!clip || Gain(bus)<=0)return;
            Voice slot=null;
            int copies=0,weakest=priority;
            foreach(var v in _pool)
            {
                var s=v.Source;
                if(!s.isPlaying){slot=v;weakest=256;continue;}
                if(s.clip==clip && ++copies>=(bus==Bus.Creature?1:3))return;
                if(s.priority>weakest){weakest=s.priority;slot=v;}
            }
            if(slot==null)return;
            var src=slot.Source;
            src.Stop();src.clip=clip;src.priority=priority;src.maxDistance=_mix.Range;
            slot.Group=bus;slot.Gain=level;
            src.volume=level*Gain(bus);
            src.spatialBlend=point.HasValue?1:0;
            // Spatial transients stay in world coordinates while the listener moves.
            if(point.HasValue)src.transform.position=point.Value;
            slot.Origin=point;
            src.pitch=pitch*(bus==Bus.Cinema?1:.96f+.08f*(float)_random.NextDouble());
            src.Play();
        }
        internal void Suit(AudioClip clip)=>Play(null,Bus.Player,.57f,null,68,1,clip);
        internal void Click()=>Play("Click",Bus.Interface,.55f);
        internal void Cinema(string id)=>Play(id,Bus.Cinema,.87f,null,32);
        #if PESTILENTIA_PLAYER_TEST
        internal void CheckBudget(Creature a)
        {
            void Clear(){foreach(var v in _pool)if(v.Group==Bus.Creature)v.Source.Stop();}
            int Count(){int n=0;foreach(var v in _pool)if(v.Group==Bus.Creature && v.Source.isPlaying)n++;return n;}
            var start=a.At;
            float level=_mix.Creatures;
            try
            {
                Clear();
                a.transform.position=transform.position+Vector3.forward*(_mix.Range+1);
                Animal(a,"Attack",a.D.Bite);
                if(Count()!=0)throw new System.Exception("distance rejection");
                a.transform.position=transform.position+Vector3.forward*2;
                _mix.Creatures=0;
                Animal(a,"Attack",a.D.Bite);
                if(Count()!=0)throw new System.Exception("creature mute");
                _mix.Creatures=level;
                foreach(int n in new[]{1,12,64})
                {
                    Clear();
                    for(int i=0;i<n;i++)Animal(a,"Attack",a.D.Bite);
                    if(Count()!=1)throw new System.Exception("overlapping attack clips");
                    Debug.Log("PROBE duplicate check "+n+" calls");
                }
            }
            finally {Clear();a.transform.position=start;_mix.Creatures=level;}
        }
        #endif
        internal void Animal(Creature a,string cue,AudioClip clip)
        {
            if(!isActiveAndEnabled || Time.timeScale==0 || !_voyage || !_voyage.Live)return;
            float now=Time.time,dist=Vector3.Distance(transform.position,a.At);
            bool quiet=cue is "Step" or "Meal", attack=cue=="Attack" || cue=="Alert" && a.Strike.Stage==StrikeStage.Windup;
            float reach=_mix.Range*(quiet?.39f:attack?1:.78f);
            if(dist>=reach || _mix.Creatures<=0)return;
            if(quiet)
            {
                if(now<_rustle || now<a.NextRustle)return;
                _rustle=now+.32f;
                a.NextRustle=now+1.2f+2.8f*(float)_random.NextDouble();
            }
            else if(!attack)
            {
                if(now<_cry || now<a.NextCry)return;
                _cry=now+.23f;
                a.NextCry=now+(cue=="Alert"?3:1)+(float)_random.NextDouble();
            }
            int priority=(quiet?185:attack?40:cue=="Alert"?76:103)+(int)(30*dist/reach);
            int count=0;
            Voice weakest=null;
            foreach(var v in _pool)
            {
                if(v.Group!=Bus.Creature || !v.Source.isPlaying)continue;
                if(clip && v.Source.clip==clip)return;
                count++;
                if(v.Source.priority>priority && (weakest==null || v.Source.priority>weakest.Source.priority))weakest=v;
            }
            if(count>=(quiet?2:attack?4:3))
            {
                if(weakest==null)return;
                weakest.Source.Stop();
            }
            float gain=(quiet?.16f:attack?.83f:.49f)*Mathf.SmoothStep(1,0,dist/reach);
            var family=a.D.Kind switch
            {
                Species.CeilingLurker=>Species.Hollowstalker,Species.Bloodweaver=>Species.Skitter,
                Species.RiftHound=>Species.Hollowstalker,Species.MimicBloom=>Species.Carapace,
                Species.Spindlemaw=>Species.Skitter,Species.Ripperback=>Species.Hollowstalker,
                Species.SiphonWraith=>Species.VeilDrifter,Species.BroodSentinel=>Species.Carapace,
                Species.PaleWanderer=>Species.VeilDrifter,_=>a.D.Kind
            };
            Play(clip?null:family.ToString()+cue,Bus.Creature,gain,a.At,priority,
                family==a.D.Kind?1:a.D.Kind==Species.RiftHound?1.25f:.74f,clip);
        }
        private void Weapon(Cue cue,Vector3 at)
        {
            var custom=_guns.Current.Definition.Clip(cue);
            if(custom){Play(null,Bus.Weapon,.8f,cue==Cue.Impact?at:(Vector3?)null,48,1,custom);return;}
            if(cue==Cue.Impact)
            {
                if(Time.time<_nextHit)return;
                _nextHit=Time.time+.04f;
                Play(Material(_guns.LastHit.Surface),Bus.Weapon,.6f,at,110);return;
            }
            string id=cue==Cue.Fire?_guns.Current.Definition.Mode switch
            {FireMode.Semi=>"Warden",FireMode.Automatic=>"Breach",_=>"Rupture"}:cue.ToString();
            Play(id,Bus.Weapon,cue==Cue.Fire?.94f:.54f,null,48);
        }
        private static string Material(SurfaceKind kind)=>kind switch
        {SurfaceKind.Organic=>"Organic",SurfaceKind.Metal=>"Metal",_=>"Mineral"};
        private void Motion(MovementSample sample)
        {
            if(!_pilot.GameplayInput)return;
            switch(sample.Kind)
            {
                case MovementEvent.Footstep:
                    string surface=_voyage.World.Environment.Current switch
                    {
                        Archetype.CalcifiedChamber=>"Chalk",Archetype.MembraneGrotto=>"Organic",
                        Archetype.VeinPassage=>"Organic",_=>"Mineral"
                    };
                    if(sample.Surface && sample.Surface.TryGetComponent<ImpactSurface>(out var hit) && hit.Kind!=SurfaceKind.Default)
                        surface=Material(hit.Kind);
                    Play(surface,Bus.Player,sample.State==MovementState.Sprinting?.54f:_pilot.Motor.IsCrouching?.14f:.35f,
                         null,130,Mathf.Clamp(.86f+sample.Speed*.028f,.9f,1.2f));
                    break;
                case MovementEvent.JumpStarted: Play("Jump",Bus.Player,.4f);break;
                case MovementEvent.Landed: Play("Land",Bus.Player,Mathf.Clamp(sample.Impact*.07f,.14f,.85f),null,70,sample.Impact>8?.77f:1.14f);break;
                default: Play("Gear",Bus.Player,.21f);break;
            }
        }
        private void Feedback(string id)=>Play(id,Bus.Player,.67f,null,65);
        private void Biology(string id)
        {
            if(id=="Contact"){Play("Organic",Bus.Player,.75f);return;}
            if(id=="Acquired" || id=="Stage")return;
            Play(id is "Echo" or "Dash" or "Spores"?id:"Growth",Bus.Player,.65f);
            _research=Time.time+9;
        }
        private void Story(string id)
        {
            if(id is "EXODUS" or "SYMBIOSIS" or "LIMINAL")
            {
                _final=id;Score(id);Cinema("End");return;
            }
            if(id!="Chapter")Play("Record",Bus.Interface,.68f);
            _research=Time.time+7;
        }
        private void Update()
        {
            if(_mix==null)return;
            bool pause=_voyage && !_voyage.Cinematic && !_voyage.Live;
            for(int i=0;i<2;i++)
            {
                var track=_music[i];
                float target=i==_current?_mix.Music*(pause?.21f:.65f):0;
                track.volume=Mathf.MoveTowards(track.volume,target,Time.unscaledDeltaTime*.22f);
                if(i!=_current && track.volume==0 && track.isPlaying){track.Stop();track.clip=null;}
            }
            int voices=0;
            foreach(var animal in _pool)if(animal.Group==Bus.Creature && animal.Source.isPlaying)voices++;
            float trim=1/Mathf.Sqrt(Mathf.Max(1,voices));
            foreach(var v in _pool)
            {
                if(!v.Source.isPlaying)continue;
                if(v.Origin.HasValue)v.Source.transform.position=v.Origin.Value;
                v.Source.volume=v.Gain*Gain(v.Group)*(v.Group==Bus.Creature?trim:1);
            }
            if(!_voyage || !_voyage.Live || _final!=null)return;
            if(_pilot.Biology.Scanning && !_scanning)Play("Scan",Bus.Player,.46f);
            _scanning=_pilot.Biology.Scanning;
            if(Time.time<_evaluation)return;
            _evaluation=Time.time+.35f;
            var w=_voyage.World;
            foreach(var a in w.Residents.All)
                if(!a.Life.Dead && a.Mind.Visible==_voyage.Body.Vitals &&
                    a.Mind.Current is Act.Pursue or Act.Attack or Act.Charge or Act.Stalk)
                    _pressure=Time.time+6;
            Score(Time.time<_pressure?"Pressure":Time.time<_research?"Living":
                _pilot.Biology.State.Assimilation>=60?"Assimilation":"Foreign");
            var room=w.Regions.Current;
            if(room==null || Time.time<_ambient)return;
            _ambient=Time.time+5+10*(float)_random.NextDouble();
            if(room.Id==0)Play("Hull",Bus.Environment,.42f,room.Center,162);
            else foreach(var site in room.Sites)
                if(site.Kind is SiteKind.Hazard or SiteKind.Crown)
                {
                    Play(site.Kind==SiteKind.Hazard?"Pool":"Tissue",Bus.Environment,.48f,site.At,165);break;
                }
        }
    }
}
