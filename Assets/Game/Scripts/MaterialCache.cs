using System.Collections.Generic;
using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 色ごとにマテリアルを1つだけ作って使い回す。
    /// 同じ色の足場が同じマテリアルを共有するので、描画がまとめられて軽くなる。
    /// </summary>
    public class MaterialCache
    {
        readonly Material _template;
        readonly Dictionary<Color, Material> _byColor = new Dictionary<Color, Material>();

        public MaterialCache(Material template) { _template = template; }

        public Material Get(Color color)
        {
            if (_byColor.TryGetValue(color, out var m)) return m;
            m = new Material(_template) { name = "Mat_" + ColorUtility.ToHtmlStringRGB(color) };
            m.SetColor("_BaseColor", color);
            _byColor[color] = m;
            return m;
        }

        /// <summary>箱を1つ作る（当たり判定は使わないので消す）。</summary>
        public GameObject Box(string name, Transform parent, Vector3 localPos, Vector3 size, Color color, bool castShadow = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = Get(color);
            r.shadowCastingMode = castShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }
    }
}
