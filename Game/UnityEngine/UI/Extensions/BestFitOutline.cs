// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.BestFitOutline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/BestFit Outline")]
public class BestFitOutline : Shadow
{
  protected BestFitOutline()
  {
  }

  public override void ModifyMesh(Mesh mesh)
  {
    if (!this.IsActive())
      return;
    List<UIVertex> uiVertexList = new List<UIVertex>();
    using (VertexHelper vertexHelper = new VertexHelper(mesh))
      vertexHelper.GetUIVertexStream(uiVertexList);
    Text component = this.GetComponent<Text>();
    float num = 1f;
    if ((bool) (Object) component && component.resizeTextForBestFit)
      num = (float) component.cachedTextGenerator.fontSizeUsedForBestFit / (float) (component.resizeTextMaxSize - 1);
    int start1 = 0;
    int count1 = uiVertexList.Count;
    this.ApplyShadowZeroAlloc(uiVertexList, (Color32) this.effectColor, start1, uiVertexList.Count, this.effectDistance.x * num, this.effectDistance.y * num);
    int start2 = count1;
    int count2 = uiVertexList.Count;
    this.ApplyShadowZeroAlloc(uiVertexList, (Color32) this.effectColor, start2, uiVertexList.Count, this.effectDistance.x * num, -this.effectDistance.y * num);
    int start3 = count2;
    int count3 = uiVertexList.Count;
    this.ApplyShadowZeroAlloc(uiVertexList, (Color32) this.effectColor, start3, uiVertexList.Count, -this.effectDistance.x * num, this.effectDistance.y * num);
    int start4 = count3;
    int count4 = uiVertexList.Count;
    this.ApplyShadowZeroAlloc(uiVertexList, (Color32) this.effectColor, start4, uiVertexList.Count, -this.effectDistance.x * num, -this.effectDistance.y * num);
    using (VertexHelper vertexHelper = new VertexHelper())
    {
      vertexHelper.AddUIVertexTriangleStream(uiVertexList);
      vertexHelper.FillMesh(mesh);
    }
  }
}
