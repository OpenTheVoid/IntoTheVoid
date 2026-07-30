// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyGridViewCell`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class FancyGridViewCell<TItemData, TContext> : 
  FancyScrollRectCell<TItemData, TContext>
  where TContext : class, IFancyGridViewContext, new()
{
  protected override void UpdatePosition(float normalizedPosition, float localPosition)
  {
    double num1 = (double) this.Context.GetCellSize();
    float num2 = this.Context.GetStartAxisSpacing();
    int num3 = this.Context.GetGroupCount();
    int num4 = this.Index % num3;
    double num5 = (double) num2;
    float x = (float) ((num1 + num5) * ((double) num4 - (double) (num3 - 1) * 0.5));
    this.transform.localPosition = (Vector3) (this.Context.ScrollDirection == ScrollDirection.Horizontal ? new Vector2(-localPosition, -x) : new Vector2(x, localPosition));
  }
}
