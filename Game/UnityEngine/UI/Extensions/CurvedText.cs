// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CurvedText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Curved Text")]
public class CurvedText : BaseMeshEffect
{
  public AnimationCurve curveForText = AnimationCurve.Linear(0.0f, 0.0f, 1f, 10f);
  public float curveMultiplier = 1f;
  private RectTransform rectTrans;

  protected override void Awake()
  {
    base.Awake();
    this.rectTrans = this.GetComponent<RectTransform>();
    this.OnRectTransformDimensionsChange();
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.rectTrans = this.GetComponent<RectTransform>();
    this.OnRectTransformDimensionsChange();
  }

  public override void ModifyMesh(VertexHelper vh)
  {
    if (!this.IsActive())
      return;
    List<UIVertex> uiVertexList = new List<UIVertex>();
    vh.GetUIVertexStream(uiVertexList);
    for (int index = 0; index < uiVertexList.Count; ++index)
    {
      UIVertex uiVertex = uiVertexList[index];
      uiVertex.position.y += this.curveForText.Evaluate(this.rectTrans.rect.width * this.rectTrans.pivot.x + uiVertex.position.x) * this.curveMultiplier;
      uiVertexList[index] = uiVertex;
    }
    vh.AddUIVertexTriangleStream(uiVertexList);
  }

  protected override void OnRectTransformDimensionsChange()
  {
    Keyframe key = this.curveForText[this.curveForText.length - 1];
    if (!((Object) this.rectTrans != (Object) null))
      return;
    key.time = this.rectTrans.rect.width;
    this.curveForText.MoveKey(this.curveForText.length - 1, key);
  }
}
