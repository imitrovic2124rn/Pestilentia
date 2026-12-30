using System;
using System.Diagnostics;
using System.Linq;
using Pestilentia.Player;
using Pestilentia.Debugging;
using Pestilentia.Survival;
using UnityEngine;
using Debug=UnityEngine.Debug;

namespace Pestilentia.Procedural
{
    public enum GenerationState { Idle, Planning, Geometry, Content, Validating, Ready, Failed }

    [DisallowMultipleComponent]
    public sealed class WorldGenerationCoordinator : MonoBehaviour
    {
        public WorldGenerationProfile[] Profiles;
        public PlayerMovementProfile Human;
        public int ProfileIndex=1,Seed;
        public bool UseDefaultSeed=true;
        public GenerationState State { get; private set; }
        public LevelGraph Graph { get; private set; }
        public RegionTracker Regions { get; }=new();
        public GeneratedWorld Root { get; private set; }
        public PlayerController Player { get; private set; }
        public BiomePresentation Environment { get; private set; }
        [System.NonSerialized] public string EcologyPreset="BALANCED";
        [System.NonSerialized] public Ecology.Trial Experiment;
        [System.NonSerialized] public float Removal=1;
        internal Campaign.Soundscape Audio;
        public Ecology.Population Residents {get;private set;}
        private EnvironmentTier? _tier;
        public string Report { get; private set; }
        public string Validation { get; private set; }
        public Vector3? Failure { get; private set; }
        public double DurationMs { get; private set; }
        public float? TraversalSeconds { get; private set; }
        private Func<PlayerSpawnPoint[],PlayerController> _spawnPlayer;
        private PlayerSpawnPoint _start;
        private DevelopmentPanel _panel;
        private WorldDiagnostics _debug;
        private bool _busy;
        private float _began;
        private (int seed,int index)? _request;

        internal void Initialize(DevelopmentPanel panel,Func<PlayerSpawnPoint[],PlayerController> spawn)
        {
            _panel=panel;
            if(gameObject.scene.name=="Ecosystem_Lab") EcologyPreset="DEVELOPMENT_FAST";
            _spawnPlayer=spawn;
            _start=new GameObject("Landing point").AddComponent<PlayerSpawnPoint>();
            _start.transform.SetParent(transform);
            _start.RecoveryY=-24;
            if(panel)
            {
                _debug=new WorldDiagnostics(this);
                panel.DrawSections+=_debug.Controls;
            }
            if(UseDefaultSeed && Profiles!=null && ProfileIndex>=0 && ProfileIndex<Profiles.Length && Profiles[ProfileIndex])
                Seed=Profiles[ProfileIndex].DefaultSeed;
            if(gameObject.scene.name=="Evolution_Lab"){ Seed=7843;ProfileIndex=1; }
            Generate(Seed,ProfileIndex);
        }
        private void Clear()
        {
            Residents?.Dispose(); Residents=null;
            if(Environment!=null)
            {
                _tier=Environment.Tier;
                Environment.Dispose();
                Environment=null;
            }
            Regions.Reset();
            TraversalSeconds=null;
            if(Root)
            {
                Root.gameObject.SetActive(false);
                Destroy(Root.gameObject);
            }
            Root=null;
            Graph=null;
        }
        public void Queue(int seed,int profile)
        {
            if(!GetComponent<Campaign.Voyage>() && !_busy && !_request.HasValue) _request=(seed,profile);
        }
        public bool Generate(int seed,int index)
        {
            if(_busy || _spawnPlayer==null || GetComponent<Campaign.Voyage>()) return false;
            _busy=true;
            _request=null;
            var clock=Stopwatch.StartNew();
            var stage=new Stopwatch();
            var planner=new WorldPlanner();
            try
            {
                if(Player) Player.enabled=false;
                Clear();
                Seed=seed; ProfileIndex=index;
                Failure=null;
                State=GenerationState.Planning;
                if(Profiles==null || index<0 || index>=Profiles.Length) throw new InvalidOperationException("Missing generation profile");
                var p=Profiles[index];
                Graph=planner.Generate(p,seed,Campaign.Departure.Restore?.Generation==2);
                var b=p.Biome;
                State=GenerationState.Geometry;
                stage.Restart();
                Root=new GameObject("Generated | "+seed).AddComponent<GeneratedWorld>();
                var terrain=new StoneMesh(); var details=new StoneMesh(); var solids=new StoneMesh();
                var dressing=new HollowDressing();
                HollowGeometry.Build(Graph,terrain,details,dressing);
                Root.Surface(terrain.Bake(Root.transform,"Hollows",b,true,Root.Owned),Graph,b);
                double geometry=stage.Elapsed.TotalMilliseconds;
                stage.Restart();
                State=GenerationState.Content;
                new HollowContent(Root.transform,solids,details,this).Populate(Graph,b,p.Decoration);
                solids.Bake(Root.transform,"Formations",b,true,Root.Owned);
                var trim=details.Bake(Root.transform,"Fine detail",b,false,Root.Owned);
                // The static trim is render-only. No collider or CPU-driven deformation needs its copy.
                if(trim)trim.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
                double content=stage.Elapsed.TotalMilliseconds;
                State=GenerationState.Validating;
                stage.Restart();
                ValidateBuilt();
                float bottom=0;
                foreach(var node in Graph.Nodes)bottom=Mathf.Min(bottom,node.Center.y);
                _start.RecoveryY=bottom-12;
                _start.transform.position=Graph.Spawn;
                if(!Player) Player=_spawnPlayer(new[]{_start});
                else
                {
                    Player.enabled=true;
                    Player.GetComponent<PlayerSurvival>().RefreshWorld();
                    Player.Respawn();
                }
                Regions.Locate(Graph,Player.transform.position);
                double validation=stage.Elapsed.TotalMilliseconds;
                stage.Restart();
                Environment=new BiomePresentation(this,dressing,_tier??b.Quality);
                double dressingMs=stage.Elapsed.TotalMilliseconds;
                stage.Restart();
                Residents=new Ecology.Population(this);
                _began=Time.time;
                State=GenerationState.Ready;
                int triangles=Root.Owned.Sum(m=>m.vertexCount/3);
                DurationMs=clock.Elapsed.TotalMilliseconds;
                Report=$"Seed {seed}   v{Graph.Revision}   {p.name}\n{b.Title}   {State}   {DurationMs:F1} ms\n"+
                    $"Topology {planner.TopologyMs:F2}   Layout {planner.LayoutMs:F2} ms\nGeometry {geometry:F2}   Content {content+planner.PlacementMs:F2} ms\n"+
                    $"Validation and spawn {validation:F2}   Dressing {dressingMs:F2}   Ecology {stage.Elapsed.TotalMilliseconds:F2} ms\n"+
                    $"{Graph.Nodes.Count} regions  /  {Graph.Links.Count} links\nMain {Graph.Main}   Branches {Graph.Branches}\n"+
                    $"Supplies {Graph.Resources}   Hazards {Graph.Hazards}   Anchors {Graph.Anchors}\n"+
                    $"{Root.transform.childCount+1} objects   {triangles} generated triangles\nAttempts {planner.Attempts}   Fallback {Graph.Fallback}";
                if(planner.LastFailure!=null) Report+="\nPrevious failure "+planner.LastFailure;
                Debug.Log(Report.Replace("\n"," | "));
                _debug?.Refresh();
                return true;
            }
            catch(Exception error)
            {
                Report=$"Seed {seed}   v{LevelGraph.Version}   profile {index} failed at {State} after {planner.Attempts} attempts";
                Validation=error.Message;
                State=GenerationState.Failed;
                if(Player) Player.enabled=false;
                if(Root) Root.gameObject.SetActive(false);
                if(Player) Player.GetComponent<PlayerSurvival>().RefreshWorld();
                Debug.LogWarning(Report+" / "+error);
                _debug?.Refresh();
                return false;
            }
            finally { _busy=false; }
        }
        private void ValidateBuilt()
        {
            GenerationValidator.Plan(Graph,Profiles[ProfileIndex]);
            GenerationValidator.Physical(Graph,Player?Player.Settings:Human,point=>Failure=point);
            Failure=null;
            Validation="Plan and collision passed";
        }
        public void ValidateCurrent()
        {
            if(State!=GenerationState.Ready) return;
            try { ValidateBuilt(); }
            catch(Exception e) { Validation=e.Message; Debug.LogWarning(Validation); }
        }
        internal void Go(int id)
        {
            if(!Debug.isDebugBuild || State!=GenerationState.Ready || id<0 || id>=Graph.Nodes.Count) return;
            _start.transform.position=id==0?Graph.Spawn:Graph.Nodes[id].Center+Vector3.up*.055f;
            Player.Respawn();
            _start.transform.position=Graph.Spawn;
            Regions.Locate(Graph,Player.transform.position);
        }
        public string Complete()
        {
            TraversalSeconds??=Time.time-_began;
            if(Player.CampaignRun)return "LOWER FISSURE  /  The air moves below the ledge. A faint carrier pulses near the amber mast. The root cluster answers a moment later.";
            return $"LOWER FISSURE  /  Survey complete\n{TraversalSeconds:F1} seconds since landing.\nFurther descent lies beyond this test region.\nDismiss and open F1 to repeat or change seed.";
        }
        private void Update()
        {
            if(_request.HasValue) Generate(_request.Value.seed,_request.Value.index);
            if(State==GenerationState.Ready)
            {
                Regions.Locate(Graph,Player.transform.position);
                Environment.Tick();
                Residents?.Inspector?.PreviewStep(_panel && _panel.Visible);
                Residents?.Tick();
            }
        }
        private void OnGUI()
        {
            if(State==GenerationState.Failed && _panel && !_panel.Visible)
                GUI.Box(new Rect(15,15,610,100),Report+"\n"+Validation+"\nF1  /  Select profile and retry");
            if(_panel && _panel.Visible && Graph!=null) _debug.Map();
        }
        private void OnDrawGizmos()
        {
            if(Graph!=null && _debug!=null) { _debug.Gizmos(); Environment?.Inspect(); Residents?.Inspector?.Draw(); }
        }
        private void OnDestroy()
        {
            if(_panel && _debug!=null) _panel.DrawSections-=_debug.Controls;
            Residents?.Dispose();
            Environment?.Dispose();
            Regions.Reset();
        }
    }
}
