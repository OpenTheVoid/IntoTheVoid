// Decompiled with JetBrains decompiler
// Type: CommonBreakWeakness
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonBreakWeakness : CommonComponentBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPInt PointID;

  public override void EditorInit()
  {
    this.TargetUnit = SharedPBeUnit.Acquire();
    this.PointID = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.PointID?.SafeSetReferenceID(uid);
    this.TargetUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonBreakWeakness commonBreakWeakness = ReferencePool.Acquire<CommonBreakWeakness>();
    commonBreakWeakness.PointID = this.PointID?.Copy();
    commonBreakWeakness.TargetUnit = this.TargetUnit?.Copy();
    return (IComponent) commonBreakWeakness;
  }

  public override void Clear()
  {
    SharedPInt pointId = this.PointID;
    if (pointId != null)
      ((IReference) pointId).Release();
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit == null)
      return;
    ((IReference) targetUnit).Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetUnit == null || this.PointID == null)
      return false;
    if (this.TargetUnit.Value is EnemyUnit enemyUnit)
    {
      BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
      if (attachPoints == null)
        return false;
      foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
      {
        if (beAttachPointUnit != null && beAttachPointUnit.ExcelID == this.PointID.Value)
        {
          beAttachPointUnit.Break();
          break;
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
