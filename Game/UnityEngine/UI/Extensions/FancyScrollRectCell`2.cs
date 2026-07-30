// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyScrollRectCell`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class FancyScrollRectCell<TItemData, TContext> : FancyCell<TItemData, TContext> where TContext : class, IFancyScrollRectContext, new()
{
  public override void UpdatePosition(float position)
  {
    (float b1, float num) = this.Context.CalculateScrollSize();
    float normalizedPosition = (float) (((double) Mathf.Lerp(0.0f, b1, position) - (double) num) / ((double) b1 - (double) num * 2.0));
    float a = 0.5f * b1;
    float b2 = -a;
    this.UpdatePosition(normalizedPosition, Mathf.Lerp(a, b2, position));
  }

  protected virtual void UpdatePosition(float normalizedPosition, float localPosition)
  {
    this.transform.localPosition = (Vector3) (this.Context.ScrollDirection == ScrollDirection.Horizontal ? new Vector2(-localPosition, 0.0f) : new Vector2(0.0f, localPosition));
  }
}
