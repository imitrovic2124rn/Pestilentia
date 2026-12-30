using System.Collections.Generic;
using UnityEngine;
using Pestilentia.Rendering;
using Pestilentia.Survival;

namespace Pestilentia.Procedural
{
    public sealed class BiomePresentation
    {
        private readonly WorldGenerationCoordinator _world;
        private readonly BiomeDefinition _biome;
        private readonly GeneratedWorld _root;
        private readonly LevelGraph _graph;
        private readonly HollowDressing _dressing;
        private readonly RetroView _view;
        private readonly Camera _eye;
        private readonly float[] _originalCull,_cull;
        private readonly Color _sky,_ambient;
        private readonly MaterialPropertyBlock _block=new();
        private readonly Light[] _lights=new Light[3];
        private readonly AudioSource[] _beds=new AudioSource[2];
        private readonly ParticleSystem _dust;
        private readonly List<MeshRenderer> _batches=new();
        private MeshRenderer _optional;
        private int _bed;
        private RegionNode _current;
        private RegionAtmosphere _zone;
        private readonly float _density;
        private bool _particles=true,_motion=true,_glow=true,_visible=true;
        private bool _rules,_anchors,_expanded;
        private float _fog=1;
        private float _localVariation=1;
        private int _landmarks;
        private Material _haze;
        private Transform _dome;
        private Color _air=Color.white;
        private bool _variation=true,_grade;
        private float _spores;
        private int _materialSlots,_animated;
        private MeshRenderer _terrain;
        private Color Air(Archetype type)=>type switch
        {
            Archetype.VeinPassage=>new Color(1.38f,.53f,.53f),
            Archetype.CalcifiedChamber=>new Color(1.17f,1.07f,.85f),
            Archetype.SporeBasin=>new Color(1.38f,1.09f,.46f),
            Archetype.QuietShelter or Archetype.MembraneGrotto=>new Color(.47f,.86f,1.34f),
            _=>new Color(.66f,1.12f,1.01f)
        };
        private readonly string[] _tiers={"Performance","Balanced","Atmospheric"};
        public float Ambience=.8f;
        public EnvironmentTier Tier { get; private set; }
        public Archetype Current=>_zone.Type;
        public int Signature=>_dressing.Signature;
        public int DecorativeCount=>_dressing.Clusters;
        public int LightCount { get; private set; }
        public int ParticleCount=>_dust.particleCount;
        public int Triangles { get; private set; }
        public float AppliedFog=>_view.Settings.Density*_view.RegionalDensity;
        public string HabitatName(RegionNode n)=>RegionAtmosphere.For(n) switch
        {
            Archetype.CalcifiedChamber=>"Calcified shelf",Archetype.VeinPassage=>"Vascular deep",
            Archetype.SporeBasin=>"Spore basin",Archetype.MembraneGrotto or Archetype.QuietShelter=>"Quiet grotto",
            _=>"Humid colony"
        };
        public RegionAtmosphere Zone(RegionNode node)=>_biome.Zones[(int)RegionAtmosphere.For(node)];

        internal BiomePresentation(WorldGenerationCoordinator world,HollowDressing dressing,EnvironmentTier tier)
        {
            _world=world;
            _root=world.Root;
            _graph=world.Graph;
            _dressing=dressing;
            var profile=world.Profiles[world.ProfileIndex];
            _density=profile.Decoration;
            _biome=profile.Biome;
            _eye=world.Player.View;
            _originalCull=_eye.layerCullDistances;
            _cull=(float[])_originalCull.Clone();
            _view=_eye.GetComponent<RetroView>();
            _sky=_eye.backgroundColor;
            _ambient=RenderSettings.ambientLight;
            RenderSettings.ambientLight=_biome.Ambient;
            foreach(Transform child in _root.transform)
                if(child.TryGetComponent<MeshRenderer>(out var renderer)) _batches.Add(renderer);
            foreach(var n in _graph.Nodes) foreach(var s in n.Sites)
                if(s.Kind is SiteKind.Crown or SiteKind.Ribs or SiteKind.Spire or SiteKind.Gate or SiteKind.Capsule) _landmarks++;
            foreach(var batch in _batches)
            {
                if(batch.name=="Hollows")_terrain=batch;
                foreach(var mat in batch.sharedMaterials){_materialSlots++;if(mat && mat.HasProperty("_Motion"))_animated++;}
            }
            var sky=Resources.Load<Shader>("SporeSky");
            if(sky && sky.isSupported)
            {
                _haze=new Material(sky);
                _haze.SetFloat("_Offset",_graph.Random(526).Range(0,6.28f));
                var skyMesh=new StoneMesh();skyMesh.Box(Vector3.zero,Vector3.one*60,StoneMesh.Dark);
                var canopy=skyMesh.Bake(_root.transform,"High atmosphere",_biome,false,_root.Owned);
                canopy.sharedMaterial=_haze;
                _dome=canopy.transform;_dome.position=_eye.transform.position;
            }
            for(int i=0;i<_lights.Length;i++)
            {
                var lamp=Child("Hollow light "+i).AddComponent<Light>();
                lamp.type=LightType.Point;
                lamp.shadows=LightShadows.None;
                lamp.range=i==0?10:7;
                _lights[i]=lamp;
            }
            for(int i=0;i<2;i++)
            {
                var src=Child("Atmosphere "+i).AddComponent<AudioSource>();
                src.loop=true; src.volume=0; src.playOnAwake=false;
                _beds[i]=src;
            }
            var cloud=Child("Suspended spores");
            cloud.transform.position=_eye.transform.position;
            _dust=cloud.AddComponent<ParticleSystem>();
            _dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            _dust.useAutoRandomSeed=false;
            _dust.randomSeed=unchecked((uint)_graph.Seed)|1u;
            var main=_dust.main;
            main.loop=true;
            main.playOnAwake=false;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.startLifetime=new ParticleSystem.MinMaxCurve(4,8);
            main.startSpeed=new ParticleSystem.MinMaxCurve(.045f,.21f);
            main.startSize=new ParticleSystem.MinMaxCurve(.015f,.052f);
            main.gravityModifier=-.002f;
            var shape=_dust.shape;
            shape.shapeType=ParticleSystemShapeType.Box;
            shape.scale=new Vector3(14,5,14);
            var noise=_dust.noise;
            noise.enabled=true; noise.strength=.17f; noise.frequency=.44f;
            noise.quality=ParticleSystemNoiseQuality.Low;
            var particles=cloud.GetComponent<ParticleSystemRenderer>();
            particles.sharedMaterial=_biome.Mote;
            particles.maxParticleSize=.008f;
            particles.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            _current=world.Regions.Current;
            Enter(_current);
            _air=Air(_zone.Type);_spores=_zone.Spores;
            Apply(tier);
            _dust.Simulate(4,true,true,false);
            _dust.Play();
            _world.Regions.Entered+=Enter;
        }

        private GameObject Child(string label)
        {
            var go=new GameObject(label);
            go.transform.SetParent(_root.transform,false);
            return go;
        }
        private void Enter(RegionNode node)
        {
            _current=node;
            _zone=Zone(node);
            var rng=_graph.Random(88,node.Id);
            _localVariation=rng.Range(.94f,1.06f)*DepthBands.At(node).Fog;
            var clip=_zone.Type switch {
                Archetype.Landing=>_biome.Machinery,Archetype.VeinPassage=>_biome.Weave,
                Archetype.SporeBasin=>node.Sites.Exists(s=>s.Kind==SiteKind.Hazard && s.Variant==(int)HazardKind.Pool)?
                    _biome.Pool:_biome.Release,
                Archetype.MembraneGrotto=>_biome.Membrane,Archetype.CrownspireClearing=>_biome.Organic,
                _=>_biome.Resonance
            };
            if(!clip) clip=_biome.Resonance;
            if(!clip) clip=Resources.Load<AudioClip>("Audio/Cave"+(int)_zone.Type);
            if(_beds[_bed].clip!=clip)
            {
                _bed=1-_bed;
                var src=_beds[_bed];
                src.Stop(); src.clip=clip; src.volume=0;
                if(clip) src.Play();
            }
            Relight();
        }
        private void Relight()
        {
            int limit=_glow?(int)Tier+1:0;
            LightCount=0;
            void Place(Vector3 at,Color tint,float intensity)
            {
                if(LightCount>=limit) return;
                var lamp=_lights[LightCount++];
                lamp.transform.position=at;
                lamp.color=Color.Lerp(tint,Air(_zone.Type),.24f);
                lamp.intensity=intensity*1.26f;
                lamp.enabled=true;
            }
            foreach(var lamp in _lights) lamp.enabled=false;
            foreach(var s in _current.Sites)
            {
                if(s.Kind==SiteKind.Hazard)
                    Place(s.At+Vector3.up*1.3f,s.Variant==(int)HazardKind.Contact?new Color(1,.15f,.08f):new Color(1,.64f,.16f),3.8f);
                if(s.Kind is SiteKind.Crown or SiteKind.Spire or SiteKind.Ribs or SiteKind.Gate)
                    Place(Vector3.MoveTowards(s.At,_current.Center,1.7f)+Vector3.up*2.7f,
                        s.Kind==SiteKind.Crown?new Color(.22f,1,.78f):_zone.Light,7.8f);
            }
            foreach(var l in _graph.Links)
                if(l.A==_current.Id || l.B==_current.Id)
                    Place((l.A==_current.Id?l.From:l.To)+Vector3.up*2.5f,_zone.Light,4.5f);
        }
        public void Apply(EnvironmentTier tier)
        {
            Tier=tier;
            if(_optional)
            {
                var old=_optional.GetComponent<MeshFilter>().sharedMesh;
                _root.Owned.Remove(old);
                _optional.gameObject.SetActive(false);
                Object.Destroy(old);
                Object.Destroy(_optional.gameObject);
            }
            _optional=_dressing.Create(_graph,_biome,tier,_density).Bake(_root.transform,"Surface colonies",_biome,false,_root.Owned);
            if(_optional) _optional.enabled=_visible;
            Triangles=0;
            foreach(var mesh in _root.Owned) Triangles+=mesh.vertexCount/3;
            var main=_dust.main;
            int cap=tier==EnvironmentTier.Performance?42:tier==EnvironmentTier.Balanced?116:210;
            if(_dust.particleCount>cap) _dust.Clear();
            main.maxParticles=cap;
            Relight();
            Effects();
        }
        private void Effects()
        {
            _block.SetFloat("_Motion",_motion && !_world.Player.Settings.ReducedMotion?
                Tier==EnvironmentTier.Performance?.2f:Tier==EnvironmentTier.Balanced?.75f:1:0);
            _block.SetFloat("_Emit",_glow?1:0);
            _block.SetFloat("_Variation",_variation?1:0);
            _block.SetColor("_Climate",_air);
            if(_haze)_haze.SetFloat("_Drift",_motion && !_world.Player.Settings.ReducedMotion && Tier!=EnvironmentTier.Performance?1:0);
            foreach(var r in _batches) r.SetPropertyBlock(_block);
            if(_optional) _optional.SetPropertyBlock(_block);
            if(_particles && !_dust.isPlaying) _dust.Play();
            if(!_particles && !_dust.isStopped) _dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        private bool _reduced;
        internal void Tick(float dt=-1)
        {
            if(dt<0)dt=Time.deltaTime;
            float blend=1-Mathf.Exp(-dt*1.8f);
            var target=Air(_zone.Type);
            _air=Color.Lerp(_air,target,blend);
            _spores=Mathf.Lerp(_spores,_zone.Spores*DepthBands.At(_current).Spores,blend);
            if(_terrain){_block.SetColor("_Climate",_air);_terrain.SetPropertyBlock(_block);}
            if(_dome){_dome.position=_eye.transform.position;_haze.SetColor("_Air",_air);}
            RenderSettings.ambientLight=_biome.Ambient*Color.Lerp(Color.white,_air,.52f);
            _view.RegionalDensity=Mathf.Lerp(_view.RegionalDensity,_fog*_zone.Fog*_localVariation,blend);
            _view.RegionalTint=Color.Lerp(_view.RegionalTint,Color.Lerp(_zone.Tint,_air,.49f),blend);
            _eye.backgroundColor=_view.Settings.Mist*_view.RegionalTint;
            // Cull only the creature rendering layer beyond the exponential fog.
            float cutoff=_view.Settings.Fog && _view.Settings.Processing && AppliedFog>.001f?
                Mathf.Min(_eye.farClipPlane,Mathf.Max(64,Mathf.Ceil(3f/AppliedFog/8)*8)):_originalCull[10];
            if(_cull[10]!=cutoff){_cull[10]=cutoff;_eye.layerCullDistances=_cull;}
            if(_reduced!=_world.Player.Settings.ReducedMotion) { _reduced=!_reduced; Effects(); }
            if(_particles)
            {
                _dust.transform.position=_eye.transform.position;
                var emission=_dust.emission;
                emission.rateOverTime=_spores*_dust.main.maxParticles/7f;
            }
            for(int i=0;i<2;i++)
                if(_beds[i].clip) _beds[i].volume=Mathf.MoveTowards(_beds[i].volume,i==_bed?.65f*Ambience:0,dt*.45f);
        }
        internal void Dispose()
        {
            _world.Regions.Entered-=Enter;
            if(_view) { _view.RegionalDensity=1; _view.RegionalTint=Color.white; }
            if(_eye){_eye.backgroundColor=_sky;_eye.layerCullDistances=_originalCull;}
            if(_haze)Object.Destroy(_haze);
            RenderSettings.ambientLight=_ambient;
        }
        #if UNITY_EDITOR
        internal void GalleryLight(RegionNode room,Vector3 eye)
        {
            Enter(room);
            for(int i=0;i<35;i++)Tick(.1f);
            if(_dome)_dome.position=eye;
        }
        #endif
        private int _shot;
        private bool _gallery;
        internal void Controls()
        {
            _expanded=GUILayout.Toggle(_expanded,"BIOME AND ENVIRONMENT");
            if(!_expanded) return;
            GUILayout.Label($"{_biome.Title}   /   {Current}\n{Tier}   {_view.ProfileName}\n{_root.transform.childCount} objects   {Triangles} triangles\n{DecorativeCount} clusters   {_landmarks} landmarks\nDust systems {(_dust.isPlaying?1:0)}   Motes {ParticleCount}\nLocal lights {LightCount+1} incl. capsule\nFog {RenderSettings.fog}   {RenderSettings.fogDensity:F3}\nAnchors {_graph.Anchors}   {_zone.Cover}");
            int next=GUILayout.SelectionGrid((int)Tier,_tiers,1);
            if(next!=(int)Tier) Apply((EnvironmentTier)next);
            bool before=GUI.changed;
            GUI.changed=false;
            _particles=GUILayout.Toggle(_particles,"Ambient motes");
            GUILayout.Label($"D{_current.Band} {DepthBands.At(_current).Title}   {HabitatName(_current)}   Elevation {_current.Center.y:F1} m\n{_root.Owned.Count} meshes   {_materialSlots} fixed material slots   {_animated} pulse slots\n{_world.Validation}");
            _grade=GUILayout.Toggle(_grade,"Grades and bridge decks (Scene)");
            _variation=GUILayout.Toggle(_variation,"Strata variation");
            _motion=GUILayout.Toggle(_motion,"Biological motion");
            _glow=GUILayout.Toggle(_glow,"Biological emission");
            _visible=GUILayout.Toggle(_visible,"Additional surface clusters");
            if(GUI.changed) { Effects(); Relight(); if(_optional) _optional.enabled=_visible; }
            GUI.changed|=before;
            GUILayout.Label($"Regional fog   x{_fog:F2}");
            _fog=Pestilentia.Campaign.FieldUI.Row("Fog scale",_fog,.35f,1.6f);
            _rules=GUILayout.Toggle(_rules,"Scene view placement sites");
            _anchors=GUILayout.Toggle(_anchors,"Scene view habitat clearance");
            _gallery=GUILayout.Toggle(_gallery,"Field gallery   /   inspect in place");
            if(_gallery)
            {
                if(GUILayout.Button("Next crossing"))
                {
                    var link=_graph.Links[_shot++%_graph.Links.Count];
                    _world.Go(link.A);
                    _world.Player.Observe(link.From+Vector3.up*1.7f,link.To+Vector3.up*2);
                }
                foreach(var site in _current.Sites)
                    if(GUILayout.Button("Inspect   /   "+site.Kind))
                        _world.Player.Observe(Vector3.MoveTowards(site.At,_current.Center,site.Radius+5)+Vector3.up*1.65f,
                            site.At+Vector3.up*2.4f);
            }
            if(GUILayout.Button("Rebuild optional dressing")) Apply(Tier);
            foreach(var n in _graph.Nodes)
                if(GUILayout.Button(n.Id+"   "+Zone(n).Type+"   /   "+Zone(n).Cover)) _world.Go(n.Id);
        }
        internal void Inspect()
        {
            if(_grade)foreach(var l in _graph.Links)
            {
                Gizmos.color=l.Bridge?Color.yellow:Color.green;
                for(int i=1;i<l.Path.Length;i++)Gizmos.DrawLine(l.Path[i-1]+Vector3.up*.2f,l.Path[i]+Vector3.up*.2f);
            }
            if(_rules) _dressing.DrawSupports();
            foreach(var n in _graph.Nodes)
            {
                if(_rules) foreach(var s in n.Sites)
                {
                    Gizmos.color=s.Kind==SiteKind.Hazard?Color.red:Color.yellow;
                    Gizmos.DrawWireSphere(s.At,s.Radius);
                }
                if(_anchors) foreach(var a in n.Anchors)
                {
                    Gizmos.color=Color.cyan;
                    Gizmos.DrawWireCube(a.At+Vector3.up*1.3f,new Vector3(a.Radius*2,2.6f,a.Radius*2));
                }
            }
        }
    }
}
