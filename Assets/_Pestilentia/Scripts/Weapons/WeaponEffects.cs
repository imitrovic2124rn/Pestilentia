using UnityEngine;

namespace Pestilentia.Weapons
{
    // One bounded, world-space particle buffer serves all weapons and surfaces.
    public sealed class WeaponEffects
    {
        private readonly ParticleSystem _particles;
        public WeaponEffects(Transform parent,Material material)
        {
            var go=new GameObject("Shot feedback");
            go.transform.SetParent(parent,false);
            _particles=go.AddComponent<ParticleSystem>();
            _particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=_particles.main;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.maxParticles=384;
            main.loop=true;
            main.startSpeed=0;
            var emission=_particles.emission;
            emission.enabled=false;
            var shape=_particles.shape;
            shape.enabled=false;
            var fade=_particles.colorOverLifetime;
            fade.enabled=true;
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});
            fade.color=gradient;
            _particles.GetComponent<ParticleSystemRenderer>().sharedMaterial=material;
            _particles.Play();
        }

        private void Emit(Vector3 point,Vector3 velocity,Color color,float size,float life)
        {
            var p=new ParticleSystem.EmitParams
            {
                position=point, velocity=velocity, startColor=color, startSize=size, startLifetime=life,
                rotation=Random.Range(0,360)
            };
            _particles.Emit(p,1);
        }

        public void Muzzle(Transform muzzle,float power,bool reduced)
        {
            Vector3 pos=muzzle.position;
            float flash=power*(reduced?.2f:1);
            Emit(pos,muzzle.forward*.25f,new Color(1,.82f,.31f),.067f*flash,.046f);
            for(int i=0;i<7;i++)
                Emit(pos,(muzzle.forward+Random.insideUnitSphere)*1.3f,new Color(1,.49f,.07f),.022f*flash,.065f);
            for(int i=0;i<3;i++)
                Emit(pos,Vector3.up*.34f+Random.insideUnitSphere*.2f,new Color(.67f,.64f,.56f,.25f),.05f*power,.26f);
        }

        public void Impact(in HitInfo hit,float strength)
        {
            var color=hit.Surface switch
            {
                SurfaceKind.Metal=>new Color(1,.69f,.18f),
                SurfaceKind.Concrete=>new Color(.71f,.67f,.55f),
                SurfaceKind.Organic=>new Color(.65f,.19f,.11f),
                _=>new Color(.78f,.76f,.66f)
            };
            bool sparks=hit.Surface==SurfaceKind.Metal;
            bool dust=hit.Surface==SurfaceKind.Concrete;
            for(int i=0;i<(hit.Surface==SurfaceKind.Default?4:10);i++)
            {
                var velocity=(hit.Normal+Random.insideUnitSphere)*(sparks?3.4f:1.55f);
                Emit(hit.Position+hit.Normal*.02f,velocity,color,(dust?.13f:.058f)*strength,dust?.48f:.24f);
            }
        }
    }
}
