// Decompiled with JetBrains decompiler
// Type: TPSFramework.DotIconData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPSFramework;

public class DotIconData : CommonEntityData
{
  public int curLayer;

  public static DotIconData Acquire() => ReferencePool.Acquire<DotIconData>();

  public override void Clear()
  {
    EntityExtension.HideEntityWithLoading(this.Id);
    this.BeObject = (CommonEntityObject) null;
  }

  public void Update(int buffLayer)
  {
    if (this.curLayer == buffLayer)
      return;
    this.curLayer = buffLayer;
    if (!(this.BeObject is DotIconObject beObject))
      return;
    beObject.UpdateBuffLayer(buffLayer);
  }
}
