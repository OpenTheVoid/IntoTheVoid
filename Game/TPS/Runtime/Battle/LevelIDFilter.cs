// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LevelIDFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class LevelIDFilter : IBeUnitPredict
{
  public SharedPInt ID;

  public override void SafeSetReferenceID(int uid) => this.ID?.SafeSetReferenceID(uid);

  public override IBeUnitPredict Copy()
  {
    LevelIDFilter levelIdFilter = ReferencePool.Acquire<LevelIDFilter>();
    levelIdFilter.m_Reverse = this.m_Reverse;
    levelIdFilter.ID = this.ID?.Copy();
    return (IBeUnitPredict) levelIdFilter;
  }

  protected override bool _invoke(BeUnit unit)
  {
    SharedPInt id = this.ID;
    int num = id != null ? id.Value : 0;
    switch (unit)
    {
      case EnemyUnit enemyUnit:
        return enemyUnit.EnemyLevelID == num;
      case AlliedUnit alliedUnit:
        return alliedUnit.AlliedLevelID == num;
      case InteractiveUnit interactiveUnit:
        return interactiveUnit.LevelID == num;
      default:
        LogManager.LogError($"{unit.ExcelID} 单位不支持levelid {unit.GetType()}");
        return false;
    }
  }

  public override void Clear()
  {
    SharedPInt id = this.ID;
    if (id == null)
      return;
    ((IReference) id).Release();
  }
}
