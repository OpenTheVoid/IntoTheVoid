// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnvironmentManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnvironmentManager : BeUnitManager<EnvironmentUnit, EnvironmentManager>
{
  private static readonly Vector3 EnvUnitPosition = new Vector3(99999f, 99999f, 99999f);
  public static int EnvironmentLevelID;
  public static int EnvironmentExcelID = 22199999;

  public EnemyUnit Environment { get; set; }

  public void CreatEnvironment()
  {
    EnvironmentManager.EnvironmentLevelID = 22499999;
    this.Environment = Singleton<EnemyManager>.instance.CreateEnemyAsync(EnvironmentManager.EnvironmentLevelID, EnvironmentManager.EnvUnitPosition);
  }

  public void AddBuff()
  {
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(16100039, true);
    if (unitByExcelId == null)
      return;
    Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) unitByExcelId, 13120420, originalCreator: (BeUnit) unitByExcelId);
  }

  public void AddNetworkEntityBuff(BeUnit beUnit)
  {
    if (beUnit == null || beUnit.ExcelID != 16100039 || !beUnit.IsNetworkedPlayer())
      return;
    Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) beUnit, 13120420, originalCreator: beUnit);
  }
}
