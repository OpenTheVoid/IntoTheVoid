// Decompiled with JetBrains decompiler
// Type: MyInk.EffectData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSFramework;

#nullable disable
namespace MyInk;

public class EffectData
{
  public CommonEntityData entityData;

  public void Exit()
  {
    EntityExtension.HideEntityWithLoading(this.entityData.Id);
    this.entityData.BeObject = (CommonEntityObject) null;
  }
}
