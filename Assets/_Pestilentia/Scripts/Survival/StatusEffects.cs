using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pestilentia.Survival
{
    public enum Condition { None, Poisoned, Corroding, Exposed }
    public sealed class StatusEffects
    {
        public sealed class Entry
        {
            public readonly Condition Kind;
            public readonly string Source;
            public float Remaining { get; internal set; }
            public float Intensity { get; internal set; }
            internal float Interval,Next;
            internal Entry(Condition kind,string source,float interval)
            {
                Kind=kind; Source=source; Next=interval;
            }
        }
        private readonly List<Entry> _entries=new();
        public IReadOnlyList<Entry> Active=>_entries;
        public event Action<Entry> Added,Pulse;
        public void Refresh(Condition kind,string source,float duration,float interval,float intensity)
        {
            if(kind==Condition.None || !(duration>0 && interval>=.02f && intensity>0) ||
                !float.IsFinite(duration+interval+intensity)) return;
            Entry item=null;
            foreach(var e in _entries) if(e.Source==source && e.Kind==kind) { item=e; break; }
            bool fresh=item==null;
            if(fresh) { item=new Entry(kind,source,interval); _entries.Add(item); }
            item.Remaining=duration;
            item.Intensity=intensity;
            item.Interval=interval;
            if(fresh) Added?.Invoke(item);
        }
        public void Remove(string source)
        {
            for(int i=_entries.Count-1;i>=0;i--) if(_entries[i].Source==source) _entries.RemoveAt(i);
        }
        public void Clear()=>_entries.Clear();
        internal void Advance(float seconds)
        {
            for(int i=_entries.Count-1;i>=0;i--)
            {
                if(i>=_entries.Count) continue;
                var e=_entries[i];
                e.Next-=Mathf.Min(seconds,e.Remaining);
                e.Remaining-=seconds;
                if(e.Remaining<=0) _entries.RemoveAt(i);
                while(e.Next<=.00001f) { e.Next+=e.Interval; Pulse?.Invoke(e); }
            }
        }
    }
}
