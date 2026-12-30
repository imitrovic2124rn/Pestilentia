using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Pestilentia.Campaign
{
    public sealed class Archive
    {
        public readonly string FileName;
        public bool Exists=>File.Exists(FileName) || File.Exists(FileName+".bak");
        private bool _writing;
        public Archive(string slot="expedition")
        {
            FileName=Path.Combine(Application.persistentDataPath,slot+".sav");
        }
        private static string Stamp(string data)
        {
            using var hash=System.Security.Cryptography.SHA256.Create();
            return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(data)));
        }
        public bool Read(out Checkpoint value,out string message,bool previous=false)
        {
            value=null;message="";
            try
            {
                var path=FileName+(previous?".bak":"");
                if(!File.Exists(path)){message="No checkpoint found.";return false;}
                if(new FileInfo(path).Length>16000000) throw new InvalidDataException("Checkpoint is too large.");
                var lines=File.ReadAllLines(path);
                if(lines.Length!=2 || Stamp(lines[1])!=lines[0]) throw new InvalidDataException("Damaged checkpoint.");
                var data=JsonUtility.FromJson<Checkpoint>(lines[1]);
                if(data==null)throw new InvalidDataException("Empty checkpoint.");
                data.Validate(Expedition.Load());
                value=data;return true;
            }
            catch(Exception ex){message="Cannot load. "+ex.Message;value=null;return false;}
        }
        private static void Preserve(string path)
        {
            string copy=path+".beta1";
            if(!File.Exists(copy))File.Copy(path,copy);
        }
        public bool Write(Checkpoint value,out string message)
        {
            message="Checkpoint already in progress.";
            if(_writing) return false;
            _writing=true;
            try
            {
                value.Validate(Expedition.Load());
                string data=JsonUtility.ToJson(value);
                string temp=FileName+".new";
                Directory.CreateDirectory(Path.GetDirectoryName(FileName));
                using(var f=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None))
                {
                    var bytes=Encoding.UTF8.GetBytes(Stamp(data)+"\n"+data);
                    if(bytes.Length>16000000) throw new InvalidDataException("Checkpoint too large.");
                    f.Write(bytes,0,bytes.Length);f.Flush(true);
                }
                if(File.Exists(FileName))
                {
                    bool valid=Read(out var old,out _);
                    if(valid && old.Format==3 && old.Generation==2)Preserve(FileName);
                    if(valid && Read(out var previous,out _,true) && previous.Format==3 && previous.Generation==2)
                        Preserve(FileName+".bak");
                    File.Replace(temp,FileName,valid?FileName+".bak":null);
                }
                else File.Move(temp,FileName);
                message="Checkpoint stored";return true;
            }
            catch(Exception ex){message="Save failed. "+ex.Message;return false;}
            finally{_writing=false;}
        }
    }

    public static class Departure
    {
        public static Journey Story;
        public static Checkpoint Restore;
        public static bool Preview,Test;
        public static Archive Slot=>new Archive(Test?"test-campaign":Preview?"preview":"expedition");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear(){Story=null;Restore=null;Preview=Test=false;}
        public static void Launch(int seed,Checkpoint checkpoint=null,bool preview=false)
        {
            Preview=preview;Restore=checkpoint;
            Story=checkpoint?.Story??new Journey{Seed=seed,Variant=RoutePlan.Variant(seed)};
            if(!Test && !preview){PlayerPrefs.SetInt("flight.previousSeed",Story.Seed);PlayerPrefs.Save();}
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Procedural_World");
        }
    }
}
