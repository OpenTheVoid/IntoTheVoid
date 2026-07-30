// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyCell`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class FancyCell<TItemData> : FancyCell<TItemData, NullContext>
{
  public sealed override void SetContext(NullContext context) => base.SetContext(context);
}
