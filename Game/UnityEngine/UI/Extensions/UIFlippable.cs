// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIFlippable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform), typeof (Graphic))]
[DisallowMultipleComponent]
[AddComponentMenu("UI/Effects/Extensions/Flippable")]
public class UIFlippable : BaseMeshEffect
{
  [SerializeField]
  private bool m_Horizontal;
  [SerializeField]
  private bool m_Veritical;

  public bool horizontal
  {
    get => this.m_Horizontal;
    set => this.m_Horizontal = value;
  }

  public bool vertical
  {
    get => this.m_Veritical;
    set => this.m_Veritical = value;
  }

  public override void ModifyMesh(VertexHelper verts)
  {
    RectTransform transform = this.transform as RectTransform;
    for (int i = 0; i < verts.currentVertCount; ++i)
    {
      UIVertex vertex = new UIVertex();
      verts.PopulateUIVertex(ref vertex, i);
      ref UIVertex local = ref vertex;
      Rect rect;
      double x1;
      if (!this.m_Horizontal)
      {
        x1 = (double) vertex.position.x;
      }
      else
      {
        double x2 = (double) vertex.position.x;
        rect = transform.rect;
        double num = ((double) rect.center.x - (double) vertex.position.x) * 2.0;
        x1 = x2 + num;
      }
      double y1;
      if (!this.m_Veritical)
      {
        y1 = (double) vertex.position.y;
      }
      else
      {
        double y2 = (double) vertex.position.y;
        rect = transform.rect;
        double num = ((double) rect.center.y - (double) vertex.position.y) * 2.0;
        y1 = y2 + num;
      }
      double z = (double) vertex.position.z;
      Vector3 vector3 = new Vector3((float) x1, (float) y1, (float) z);
      local.position = vector3;
      verts.SetUIVertex(vertex, i);
    }
  }
}
