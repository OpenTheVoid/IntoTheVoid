// Decompiled with JetBrains decompiler
// Type: HoleImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

#nullable disable
public class HoleImage : Image
{
  public override Material GetModifiedMaterial(Material baseMaterial)
  {
    Material baseMat = baseMaterial;
    if (this.m_ShouldRecalculateStencil)
    {
      Transform sortOverrideCanvas = MaskUtilities.FindRootSortOverrideCanvas(this.transform);
      this.m_StencilValue = this.maskable ? MaskUtilities.GetStencilDepth(this.transform, sortOverrideCanvas) : 0;
      this.m_ShouldRecalculateStencil = false;
    }
    Mask component = this.GetComponent<Mask>();
    if (this.m_StencilValue > 0 && ((Object) component == (Object) null || !component.IsActive()))
    {
      Material material = StencilMaterial.Add(baseMat, (1 << this.m_StencilValue) - 1, StencilOp.Keep, CompareFunction.NotEqual, ColorWriteMask.All, (1 << this.m_StencilValue) - 1, 0);
      StencilMaterial.Remove(this.m_MaskMaterial);
      this.m_MaskMaterial = material;
      baseMat = this.m_MaskMaterial;
    }
    return baseMat;
  }
}
