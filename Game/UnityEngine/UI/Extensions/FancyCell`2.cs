// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyCell`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class FancyCell<TItemData, TContext> : MonoBehaviour where TContext : class, new()
{
  public int Index { get; set; } = -1;

  public virtual bool IsVisible => this.gameObject.activeSelf;

  protected TContext Context { get; private set; }

  public virtual void SetContext(TContext context) => this.Context = context;

  public virtual void Initialize()
  {
  }

  public virtual void SetVisible(bool visible) => this.gameObject.SetActive(visible);

  public abstract void UpdateContent(TItemData itemData);

  public abstract void UpdatePosition(float position);
}
