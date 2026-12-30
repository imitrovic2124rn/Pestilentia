using System;
using System.Linq;
using System.Collections.Generic;

namespace Pestilentia.Campaign
{
    // Order is a hint priority. Each dependency row is a choice of sufficient sets.
    public sealed class RoutePlan
    {
        public readonly int Code;
        public readonly Dictionary<string,string[][]> Needs=new();
        public readonly Dictionary<string,int> Sites=new();
        public bool VaneLock=>(Code&8)!=0;
        public bool TissueLock=>(Code&16)!=0;
        public bool Cache=>(Code&32)!=0;
        public int EventRoom=>2+((Code>>6)&3);
        public string LinkRequirement=>TissueLock?"Analyze five tissue types":"Record a living organism";
        public static int Variant(int seed)
        {
            unchecked
            {
                uint v=(uint)seed+0x9e3779b9u;
                v=(v^(v>>16))*0x85ebca6bu;
                v=(v^(v>>13))*0xc2b2ae35u;
                return 256+(int)((v^(v>>16))&255);
            }
        }
        public RoutePlan(int seed)
        {
            Code=Variant(seed);
            void Add(string key,int room,params string[] options)
            {
                Needs.Add(key,options.Select(s=>s.Split(' ')).ToArray());
                Sites.Add(key,room);
            }
            Add("blackbox",0);
            Add("kit",0,"blackbox");
            Add("leave",1,"kit");
            Add("survey",1,"leave");
            Add("sample",1,"leave");
            Add("study",1,"survey sample");
            Add("cell",(Code&1)==0?1:2,"leave");
            Add("vent",2,"cell","study");
            Add("bearing",3,"vent");
            Add("trace",4,"vent");
            Add("assay",4,"trace study","trace bearing survey");
            Add("listen",5,"assay");
            Add("coil",(Code&2)==0?3:5,"vent");
            Add("bus",(Code&4)==0?4:6,"cell vent");
            Add("relay",6,VaneLock?"assay bus bearing coil":"assay bus listen coil");
            Add("arrive",7,"relay");
            Add("convergence",7,"arrive");
            Add("decision",7,"convergence");
            Validate();
        }
        public bool Ready(string id,List<string> done)
        {
            if(done.Contains(id) || !Needs.TryGetValue(id,out var options))return false;
            int room=Sites[id];
            if(room>=3 && !done.Contains("vent") || room>=5 && !done.Contains("assay") ||
                room>=7 && !done.Contains("relay"))return false;
            if(options.Length==0)return true;
            foreach(var path in options)
            {
                bool ok=true;
                foreach(var dep in path)if(!done.Contains(dep)){ok=false;break;}
                if(ok)return true;
            }
            return false;
        }
        public bool Optional(string id)=>id=="listen" && VaneLock || id=="bearing" && !VaneLock ||
            id=="sample" || id=="study";
        public bool Replay(List<string> history)
        {
            var done=new List<string>();
            foreach(var id in history)
            {
                if(id==null || id=="decision" || !Ready(id,done))return false;
                done.Add(id);
            }
            return true;
        }
        public List<string> Solve(bool science)
        {
            var done=new List<string>();
            string[] priority=science?
                new[]{"blackbox","kit","leave","survey","sample","study","vent","cell","trace","assay","bearing","listen","bus","coil","relay","arrive","convergence","decision"}:
                new[]{"blackbox","kit","leave","cell","vent","bearing","coil","bus","survey","trace","assay","listen","relay","arrive","convergence","decision"};
            while(done.Count<Needs.Count)
            {
                string next=priority.FirstOrDefault(id=>Ready(id,done) &&
                    (science || id!="sample" && id!="study") &&
                    (id!="listen" || !VaneLock) && (id!="bearing" || !science || VaneLock));
                if(next==null)break;
                done.Add(next);
                if(next=="decision")break;
            }
            return done;
        }
        public void Validate()
        {
            var seen=new HashSet<string>();
            var stack=new HashSet<string>();
            void Walk(string key)
            {
                if(seen.Contains(key))return;
                if(!stack.Add(key) || !Needs.ContainsKey(key) || (uint)Sites[key]>7)
                    throw new InvalidOperationException("Invalid dependency "+key);
                foreach(var row in Needs[key])foreach(var dep in row)Walk(dep);
                stack.Remove(key);seen.Add(key);
            }
            foreach(var key in Needs.Keys)Walk(key);
            var proof=new List<string>();
            while(proof.Count<Needs.Count)
            {
                string available=Needs.Keys.FirstOrDefault(id=>Ready(id,proof));
                if(available==null)throw new InvalidOperationException("Inaccessible site or seal");
                proof.Add(available);
            }
            if(!Solve(false).Contains("decision") || !Solve(true).Contains("decision"))
                throw new InvalidOperationException("Route blocked "+Code);
        }
        public string Describe()=>string.Join("\n",Needs.Select(p=>p.Key+" R"+Sites[p.Key]+"  "+
            string.Join(" OR ",p.Value.Select(row=>string.Join(" + ",row)))));
    }
}
