using UnityEngine;
using System;
using System.Collections.Generic;

namespace Pestilentia.Evolution
{
    [Serializable]
    public sealed class Progression
    {
        public int[] Stock=new int[7];
        public bool[] Found=new bool[7],Examined=new bool[7],Analyzed=new bool[7];
        public List<string> Observations=new();
        public List<Trait> Owned=new();
        public List<int> Contributions=new();
        public Power[] Slots=new Power[2];
        public float[] Cooldown=new float[7];
        public void RetireLegacyPower()
        {
            if(Owned.Count!=Contributions.Count)return;
            int index=Owned.IndexOf((Trait)10);
            if(index>=0)
            {
                Owned.RemoveAt(index);Contributions.RemoveAt(index);
                int total=0;
                foreach(int value in Contributions)total+=Mathf.Clamp(value,0,100);
                Assimilation=Mathf.Min(100,total);
                PreviousStage=Resources.Load<EvolutionProfile>("Evolution/FieldKit").Stage(Assimilation);
            }
            for(int i=0;i<Slots.Length;i++)if((int)Slots[i]==7)Slots[i]=Power.None;
            if(Cooldown.Length==8)System.Array.Resize(ref Cooldown,7);
        }
        public int Assimilation,PreviousStage;
        public float Energy=100;
        public bool Has(Trait t)=>Owned.Contains(t);
        public bool Add(BiologicalSample s,int count)
        {
            if(!s || (uint)s.Id>=Stock.Length || count<=0 || count>s.Limit-Stock[(int)s.Id]) return false;
            Stock[(int)s.Id]+=count;
            Found[(int)s.Id]=true;
            return true;
        }
        public bool Analyze(Tissue t)
        {
            int i=(int)t;
            if((uint)i>=Stock.Length || !Examined[i] || Stock[i]<1 || Analyzed[i]) return false;
            return Analyzed[i]=true;
        }
        public bool Known(MutationDefinition d)=>Array.TrueForAll(d.Research,x=>Examined[(int)x]);
        public string Missing(MutationDefinition d,EvolutionProfile p)
        {
            if(Has(d.Id)) return "Integrated";
            if(!Known(d)) return "Scan source";
            foreach(var x in d.Research) if(!Analyzed[(int)x]) return "Analyze "+p.Samples[(int)x].Title;
            if(Observations.Count<d.Observations) return "Record more behaviors";
            if(Assimilation<d.Threshold) return "Requires "+d.Threshold+" assimilation";
            foreach(var x in d.Requires) if(!Has(x)) return "Prerequisite missing";
            foreach(var x in d.Categories) if(!Array.Exists(p.Traits,y=>y.Category==x && Has(y.Id))) return "Requires "+x;
            foreach(var x in p.Traits)
                if(Has(x.Id) && (Array.IndexOf(d.Excludes,x.Id)>=0 || Array.IndexOf(x.Excludes,d.Id)>=0)) return "Conflict with "+x.Title;
            for(int i=0;i<d.Samples.Length;i++)
            {
                int need=1;
                for(int j=0;j<i;j++) if(d.Samples[i]==d.Samples[j]) need++;
                if(Stock[(int)d.Samples[i]]<need) return "Insufficient samples";
            }
            return null;
        }
        public void Set(EvolutionProfile p,int value)
        {
            PreviousStage=p.Stage(Assimilation);
            Assimilation=Mathf.Clamp(value,0,100);
        }
        public bool Integrate(MutationDefinition d,EvolutionProfile p,bool valid,bool confirmed)
        {
            if(!valid || !confirmed || !d || Array.IndexOf(p.Traits,d)<0 || Missing(d,p)!=null) return false;
            foreach(var t in d.Samples) Stock[(int)t]--;
            Owned.Add(d.Id);
            int delta=Mathf.Clamp(d.Points,0,100);
            Contributions.Add(delta);
            Set(p,Assimilation+delta);
            for(int i=0;i<Mathf.Min(Slots.Length,p.Slots);i++) if(Slots[i]==Power.None){ Slots[i]=d.Ability;break; }
            return true;
        }
        public Factors Evaluate(EvolutionProfile p)
        {
            var f=new Factors();
            foreach(var d in p.Traits) if(Has(d.Id))
            {
                f.Stack(d.Passive);
                if(d.Synergy.Length>0 && Array.TrueForAll(d.Synergy,Has)) f.Stack(d.Bonus);
            }
            f.Bound();
            return f;
        }
    }
}
