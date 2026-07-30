// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBeUnitOnGround
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBeUnitOnGround : ConditionBase
{
  public override IConditionComponent Copy()
  {
    return (IConditionComponent) ReferencePool.Acquire<CondBeUnitOnGround>();
  }

  public override void EditorInit()
  {
  }

  public override void OnAwake(int uid)
  {
  }

  public override void Clear()
  {
  }

  public override bool OnCondition()
  {
    BeUnit ownerFromUnit = this.GetOwnerFromUnit();
    return ownerFromUnit != null && ownerFromUnit.beObject.GroundCheck();
  }
}
