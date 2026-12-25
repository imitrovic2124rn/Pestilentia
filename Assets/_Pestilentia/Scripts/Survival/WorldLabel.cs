using UnityEngine;

namespace Pestilentia.Survival
{
    [RequireComponent(typeof(TextMesh))]
    public sealed class WorldLabel : MonoBehaviour
    {
        public Material Lettering;
        private Font _font;
        private Renderer _renderer;
        private MaterialPropertyBlock _block;
        private void OnEnable()
        {
            _font=GetComponent<TextMesh>().font;
            _renderer=GetComponent<Renderer>();
            _block??=new MaterialPropertyBlock();
            Font.textureRebuilt+=Bind;
            Bind(_font);
        }
        private void OnDisable()=>Font.textureRebuilt-=Bind;
        private void Bind(Font font)
        {
            if(font!=_font || !Lettering) return;
            _renderer.sharedMaterial=Lettering;
            _block.SetTexture("_MainTex",font.material.mainTexture);
            _renderer.SetPropertyBlock(_block);
        }
    }
}
