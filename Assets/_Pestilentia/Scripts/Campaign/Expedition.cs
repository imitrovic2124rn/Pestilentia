using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Pestilentia.Evolution;

namespace Pestilentia.Campaign
{
    [Serializable] public class Objective
    {
        public string Id,Task,Record;
        public int Room,Chapter;
    }
    [Serializable] public class Conclusion
    {
        public string Id,Site,Action,Final;
        public int Min,Max,Trait;
    }
    [Serializable] public class Expedition
    {
        public Objective[] Steps;
        public string[] Chapters;
        public Conclusion[] Endings;
        public float[] Beat;
        public float EndSeconds;
        public bool Legacy;
        [NonSerialized] public RoutePlan Route;
        [NonSerialized] public Objective Fieldwork;
        public void Configure(Journey story)
        {
            if(Legacy || story.Variant==0)return;
            Route=new RoutePlan(story.Seed);
            Fieldwork=new Objective{Id="fieldwork",Room=Route.EventRoom,Chapter=Route.EventRoom+1,
                Task=Route.Cache?"V   Scan a food fan for lost sealant":"V   Scan a fan to recover a vascular cast"};
            if(Route.Code!=story.Variant)throw new InvalidOperationException("Unknown route revision");
            foreach(var o in Steps)
            {
                o.Room=Route.Sites[o.Id];
                switch(o.Id)
                {
                    case "cell":o.Task="Recover the amber cells in R"+o.Room;break;
                    case "vent":
                        o.Task="Release manifold with cells or tissue data";
                        o.Record="The seal has withdrawn. I can hear running water below.";
                        break;
                    case "relay":o.Task="Restore the aerial using the "+(Route.VaneLock?"vane":"receiver")+" lock";break;
                    case "bus":o.Task="Connect the cells in R"+o.Room;break;
                    case "coil":o.Task="Recover the oscillator in R"+o.Room;break;
                }
            }
        }
        public static Expedition Load(bool legacy=false)
        {
            var data=JsonUtility.FromJson<Expedition>(Resources.Load<TextAsset>("Expedition").text);
            data.Legacy=legacy;
            if(!legacy)data.Expand();
            data.Validate();
            return data;
        }
        private void Expand()
        {
            Chapters=new[]{"I    THE FALL","II    FOREIGN GROUND","III    FIRST CONTACT","IV    LOST EQUIPMENT",
                "V    THE DESCENT","VI    ADAPTATION","VII    THE SIGNAL","VIII    RESTORATION","IX    THE NEXUS","X    THE CHOICE"};
            Objective Old(string id,int chapter)
            {
                var o=Steps.First(x=>x.Id==id);o.Chapter=chapter;return o;
            }
            Objective Add(string id,int chapter,int room,string task,string record)=>
                new(){Id=id,Chapter=chapter,Room=room,Task=task,Record=record};
            Steps=new[]{
                Old("blackbox",0),Old("kit",1),Old("leave",1),Old("survey",2),Old("sample",2),Old("study",2),
                Add("cell",3,2,"Salvage the paired amber cells in the cleft","The broken pack has our flight stamp. One circuit will hold a load."),
                Add("vent",4,2,"Fit the cell to the blue pressure manifold","The pump pulled the swollen seal off the shaft. I can hear running water below."),
                Add("bearing",4,3,"Read the fallen navigation vane below the shaft","The vane logged a pulse uphill. Something in the rock repeats it."),
                Add("trace",5,4,"V   Scan the branching vascular contact","The fibres contract together. A copy of their rhythm may open the fold."),
                Old("assay",5),
                Add("listen",6,5,"Align the receiver with the repeating carrier","Two faint returns. One is consistent with the emergency band."),
                Old("coil",6),
                Add("bus",7,6,"Route cell power through the junction","The regulator is stable. The oscillator can drive the aerial now."),
                Old("relay",7),Old("arrive",8),
                Add("convergence",8,7,"V   Read the tall vascular fan at the Nexus","The branches answer in sequence. I cannot tell which one starts it."),
                Old("decision",9)
            };
            var study=Steps.First(x=>x.Id=="study");
            study.Task="Compare a living signal and a sample, or two tissues. B   Analyze";
            study.Record="Different tissue types share a branching pattern. Are they exchanging nutrients?";
            Steps.First(x=>x.Id=="assay").Task="E   Play the rhythm back into the column";
        }
        public void Validate()
        {
            string[] events={"blackbox","kit","leave","survey","sample","study","assay","coil","relay","arrive","decision"};
            if(!Legacy)events=new[]{"blackbox","kit","leave","survey","sample","study","cell","vent","bearing","trace","assay","listen","coil","bus","relay","arrive","convergence","decision"};
            if(Chapters.Length!=(Legacy?6:10) || !events.SequenceEqual(Steps.Select(o=>o.Id)) ||
                Steps.Any(o=>o.Room<0 || o.Room>7 || o.Chapter<0 || o.Chapter>=Chapters.Length || string.IsNullOrWhiteSpace(o.Task)) ||
                !Steps.Select(o=>o.Chapter).Distinct().SequenceEqual(Enumerable.Range(0,Chapters.Length)))
                throw new InvalidOperationException("Invalid objective dependency order, chapter or site");
            if(!Endings.Select(x=>x.Id).SequenceEqual(new[]{"EXODUS","SYMBIOSIS","LIMINAL"}) ||
               Endings.Any(x=>x.Min<0 || x.Max>100 || x.Max<x.Min || x.Trait< -1 || x.Trait>6 ||
                   x.Site!=(x.Id=="SYMBIOSIS"?"nexus":"uplink")) || Endings[0].Min!=0 || Endings[0].Trait!=-1 || Endings[0].Max!=100)
                throw new InvalidOperationException("Invalid ending condition or missing human route");
            if(!Legacy)
            {
                foreach(var gate in new[]{("vent",3),("assay",5),("relay",7)})
                {
                    int index=Array.FindIndex(Steps,x=>x.Id==gate.Item1);
                    if(index<0 || Steps.Take(index+1).Any(x=>x.Room>=gate.Item2))
                        throw new InvalidOperationException("Unreachable prerequisite for "+gate.Item1);
                }
            }
            if(Beat.Length!=6 || Beat[0]<=0 || Beat.Where((x,i)=>i>0 && x<=Beat[i-1]).Any() || EndSeconds<20)
                throw new InvalidOperationException("Invalid sequence times");
        }
    }
    [Serializable] public class Journey
    {
        public int Seed,Variant;
        public string Tracked="";
        public bool EventDiscovered,EventResolved;
        public float Seconds;
        public List<string> Completed=new(),Discoveries=new(),Dismissed=new();
        public List<int> Visited=new();
        public List<string> Milestones=new(),Chart=new(),Side=new();
        public List<int> Routes=new();
        public int Carrier;
        public string Ending="";
        public bool Available(Expedition d,string id)=>d.Route==null ?
            d.Steps[Math.Min(Completed.Count,d.Steps.Length-1)].Id==id : id=="fieldwork" ? EventDiscovered && !EventResolved : d.Route.Ready(id,Completed);
        public Objective Current(Expedition d)
        {
            if(d.Route==null)return d.Steps[Math.Min(Completed.Count,d.Steps.Length-1)];
            if(Tracked=="fieldwork" && Available(d,Tracked))return d.Fieldwork;
            Objective primary=null,other=null;
            foreach(var step in d.Steps)
            {
                if(!Available(d,step.Id))continue;
                if(step.Id==Tracked)return step;
                other??=step;
                if(!d.Route.Optional(step.Id) && !(step.Id=="survey" && Completed.Contains("assay")))primary??=step;
            }
            return primary??other??d.Steps[^1];
        }
        public bool Advance(Expedition d,string id)
        {
            if(id is "decision" or "fieldwork" || !Available(d,id) || Completed.Contains(id)) return false;
            Completed.Add(id);
            if(Tracked==id)Tracked="";
            return true;
        }
        public bool Eligible(Expedition d,Conclusion c,Progression p)
        {
            return Array.IndexOf(d.Endings,c)>=0 && string.IsNullOrEmpty(Ending) && Available(d,"decision") &&
                Completed.Contains("relay") && Completed.Contains("coil") && Discoveries.Contains(c.Site) &&
                p.Assimilation>=c.Min && p.Assimilation<=c.Max &&
                (c.Trait<0 || p.Has((Trait)c.Trait)) &&
                (c.Site!="nexus" || p.Analyzed.Count(x=>x)>=4 && p.Owned.Count>=4 && (d.Route==null || (d.Route.TissueLock?p.Analyzed.Count(x=>x)>=5:p.Observations.Count>0))) &&
                (c.Id!="LIMINAL" || p.Owned.Count>0 && p.Observations.Count>0);
        }
        public bool Resolve(Expedition d,Conclusion c,Progression p)
        {
            if(!Eligible(d,c,p)) return false;
            Ending=c.Id;Completed.Add("decision");return true;
        }
    }
}
