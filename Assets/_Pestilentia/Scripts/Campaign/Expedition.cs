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
        public static Expedition Load()
        {
            var data=JsonUtility.FromJson<Expedition>(Resources.Load<TextAsset>("Expedition").text);
            data.Validate();
            return data;
        }
        public void Validate()
        {
            string[] events={"blackbox","kit","leave","survey","sample","study","assay","coil","relay","arrive","decision"};
            if(Chapters.Length!=6 || !events.SequenceEqual(Steps.Select(o=>o.Id)) ||
                Steps.Any(o=>o.Room<0 || o.Room>7 || o.Chapter<0 || o.Chapter>=6 || string.IsNullOrWhiteSpace(o.Task)) ||
                !Steps.Select(o=>o.Chapter).Distinct().SequenceEqual(Enumerable.Range(0,6)))
                throw new InvalidOperationException("Invalid objective dependency order, chapter or site");
            if(!Endings.Select(x=>x.Id).SequenceEqual(new[]{"EXODUS","SYMBIOSIS","LIMINAL"}) ||
               Endings.Any(x=>x.Min<0 || x.Max>100 || x.Max<x.Min || x.Trait< -1 || x.Trait>6 ||
                   x.Site!=(x.Id=="SYMBIOSIS"?"nexus":"uplink")) || Endings[0].Min!=0 || Endings[0].Trait!=-1 || Endings[0].Max!=100)
                throw new InvalidOperationException("Invalid ending condition or missing human route");
            if(Beat.Length!=6 || Beat[0]<=0 || Beat.Where((x,i)=>i>0 && x<=Beat[i-1]).Any() || EndSeconds<20)
                throw new InvalidOperationException("Invalid sequence times");
        }
    }
    [Serializable] public class Journey
    {
        public int Seed;
        public float Seconds;
        public List<string> Completed=new(),Discoveries=new(),Dismissed=new();
        public List<int> Visited=new();
        public string Ending="";
        public Objective Current(Expedition d)=>d.Steps[Math.Min(Completed.Count,d.Steps.Length-1)];
        public bool Advance(Expedition d,string id)
        {
            if(id=="decision" || Current(d).Id!=id || Completed.Contains(id)) return false;
            Completed.Add(id);
            return true;
        }
        public bool Eligible(Expedition d,Conclusion c,Progression p)
        {
            return Array.IndexOf(d.Endings,c)>=0 && string.IsNullOrEmpty(Ending) && Current(d).Id=="decision" &&
                Completed.Contains("relay") && Completed.Contains("coil") && Discoveries.Contains(c.Site) &&
                p.Assimilation>=c.Min && p.Assimilation<=c.Max &&
                (c.Trait<0 || p.Has((Trait)c.Trait)) &&
                (c.Site!="nexus" || p.Analyzed.Count(x=>x)>=4 && p.Owned.Count>=4) &&
                (c.Id!="LIMINAL" || p.Owned.Count>0 && p.Observations.Count>0);
        }
        public bool Resolve(Expedition d,Conclusion c,Progression p)
        {
            if(!Eligible(d,c,p)) return false;
            Ending=c.Id;Completed.Add("decision");return true;
        }
    }
}