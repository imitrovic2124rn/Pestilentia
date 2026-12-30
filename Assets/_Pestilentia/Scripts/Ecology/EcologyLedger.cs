using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    [Serializable]
    public class HabitatState
    {
        public int Room,Capacity,Corpses,Territories,Population,Visits;
        public int[] Count=new int[(int)Species.Human],Initial=new int[(int)Species.Human],Born=new int[(int)Species.Human],Dead=new int[(int)Species.Human],In=new int[(int)Species.Human],Out=new int[(int)Species.Human],Added=new int[(int)Species.Human],Removed=new int[(int)Species.Human];
        public float Food,Max,Nutrients,Hazard,Pressure,Predators,Shock,Quality,Load,Production=1;
        public bool Balanced(int k)=>Count[k]==Initial[k]+Born[k]-Dead[k]+In[k]-Out[k]+Added[k]-Removed[k];
    }
    [Serializable]
    public class EcoEvent
    {
        public float Time,Amount;
        public int Room,Id;
        public string Kind,Species,Detail;
        public Vector3 Point;
    }
    [Serializable]
    public class Census
    {
        public float Seconds,Food,Carrion,Consumed,Regrown,Scavenged;
        public int[] Counts=new int[(int)Species.Human];
        public int Births,Deaths,Moves,Hunts;
        public float[] Disturbance;
    }
    [Serializable]
    public class EcologyLedger
    {
        public int Seed,Version=LevelGraph.Version,Births,Deaths,Moves,Hunts,Samples,Depleted,Steps;
        public string Profile,Layout,Experiment,Configuration;
        public string[] Relationships;
        public int[] Kills=new int[(int)Species.Human];
        public float Seconds,Consumed,Regrown,Scavenged,Footprint,Removal;
        public HabitatState[] Regions;
        public List<EcoEvent> Events=new();
        public List<Census> History=new();
        public void Log(string kind,int room,Creature a=null,string detail="",float amount=0,Vector3? point=null)
        {
            if(Events.Count>=768) Events.RemoveAt(0);
            Events.Add(new EcoEvent{Time=Seconds,Room=room,Kind=kind,Id=a?a.Id:0,Species=a?a.D.Kind.ToString():"",
                Detail=detail,Amount=amount,Point=point??(a?a.At:default)});
        }
        public Census Sample(IEnumerable<Meal> foods)
        {
            var c=new Census{Seconds=Seconds,Births=Births,Deaths=Deaths,Moves=Moves,Hunts=Hunts,
                Consumed=Consumed,Regrown=Regrown,Scavenged=Scavenged,Disturbance=new float[Regions.Length]};
            foreach(var r in Regions)
            {
                for(int k=0;k<c.Counts.Length;k++) c.Counts[k]+=r.Count[k];
                c.Disturbance[r.Room]=r.Shock;
            }
            foreach(var f in foods) if(f.Remains) c.Carrion+=f.Amount;else c.Food+=f.Amount;
            return c;
        }
        internal void UpgradeCounts()
        {
            void Extend(ref int[] counts)
            {
                if(counts.Length==9)Array.Resize(ref counts,(int)Species.Human);
            }
            Extend(ref Kills);
            foreach(var r in Regions)
            {
                Extend(ref r.Count);Extend(ref r.Initial);Extend(ref r.Born);Extend(ref r.Dead);
                Extend(ref r.In);Extend(ref r.Out);Extend(ref r.Added);Extend(ref r.Removed);
            }
            foreach(var census in History)Extend(ref census.Counts);
        }
        public void Record(IEnumerable<Meal> foods)
        {
            if(History.Count>=360) History.RemoveAt(0);
            History.Add(Sample(foods));
        }
        public string Export()
        {
            if(!Debug.isDebugBuild) return null;
            var dir=Path.Combine(Application.persistentDataPath,"Ecosystem");
            Directory.CreateDirectory(dir);
            var file=Path.Combine(dir,$"Hollows-{Seed}-{Experiment}-{Guid.NewGuid():N}.json");
            File.WriteAllText(file,JsonUtility.ToJson(this,true));
            return file;
        }
    }
}
