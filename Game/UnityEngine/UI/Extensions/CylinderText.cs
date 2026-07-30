// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CylinderText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (Text), typeof (RectTransform))]
[AddComponentMenu("UI/Effects/Extensions/Cylinder Text")]
public class CylinderText : BaseMeshEffect
{
  public float radius;

  protected override void Awake()
  {
    base.Awake();
    this.OnRectTransformDimensionsChange();
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.OnRectTransformDimensionsChange();
  }

  public override void ModifyMesh(VertexHelper vh)
  {
    if (!this.IsActive())
      return;
    int currentVertCount = vh.currentVertCount;
    if (!this.IsActive() || currentVertCount == 0)
      return;
    for (int i = 0; i < vh.currentVertCount; ++i)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, i);
      float x = vertex.position.x;
      vertex.position.z = -this.radius * Mathf.Cos(x / this.radius);
      vertex.position.x = this.radius * Mathf.Sin(x / this.radius);
      vh.SetUIVertex(vertex, i);
    }
  }
}
