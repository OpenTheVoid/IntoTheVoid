// Decompiled with JetBrains decompiler
// Type: TPSFramework.MapIconData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPSFramework;

public class MapIconData : CommonEntityData
{
  public int resID;

  public static MapIconData Acquire() => ReferencePool.Acquire<MapIconData>();

  public override void Clear()
  {
    EntityExtension.HideEntityWithLoading(this.Id);
    this.BeObject = (CommonEntityObject) null;
    this.resID = 0;
  }
}
