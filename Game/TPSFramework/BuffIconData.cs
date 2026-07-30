// Decompiled with JetBrains decompiler
// Type: TPSFramework.BuffIconData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPSFramework;

public class BuffIconData : CommonEntityData
{
  public int curLayer;

  public static BuffIconData Acquire() => ReferencePool.Acquire<BuffIconData>();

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
    if (!(this.BeObject is BuffIconObject beObject))
      return;
    beObject.UpdateBuffLayer(buffLayer);
  }
}
