// Decompiled with JetBrains decompiler
// Type: CommonChangeMaterialTypeComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonChangeMaterialTypeComponent : CommonComponentBase
{
  public MaterialType MaterialType;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    CommonChangeMaterialTypeComponent materialTypeComponent = ReferencePool.Acquire<CommonChangeMaterialTypeComponent>();
    materialTypeComponent.MaterialType = this.MaterialType;
    return (IComponent) materialTypeComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.Owner is EnemyUnit owner)
      owner.HpMaterial = this.MaterialType;
    return true;
  }

  public override bool OnExit() => true;
}
