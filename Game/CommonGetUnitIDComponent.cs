// Decompiled with JetBrains decompiler
// Type: CommonGetUnitIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetUnitIDComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBool IsLevelID;
  public SharedPInt R_BeUnitID;

  public override void EditorInit()
  {
    this.BeUnit = SharedPBeUnit.Acquire();
    this.R_BeUnitID = SharedPInt.Acquire();
    this.IsLevelID = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnit?.SafeSetReferenceID(uid);
    this.R_BeUnitID?.SafeSetReferenceID(uid);
    this.IsLevelID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetUnitIDComponent getUnitIdComponent = ReferencePool.Acquire<CommonGetUnitIDComponent>();
    getUnitIdComponent.BeUnit = this.BeUnit?.Copy();
    getUnitIdComponent.R_BeUnitID = this.R_BeUnitID?.Copy();
    getUnitIdComponent.IsLevelID = this.IsLevelID?.Copy();
    return (IComponent) getUnitIdComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPInt rBeUnitId = this.R_BeUnitID;
    if (rBeUnitId != null)
      ((IReference) rBeUnitId).Release();
    SharedPBool isLevelId = this.IsLevelID;
    if (isLevelId == null)
      return;
    ((IReference) isLevelId).Release();
  }

  public override bool OnEnter()
  {
    TPS.RunTime.BeUnit beUnit = this.BeUnit?.Value;
    if (beUnit == null)
    {
      LogManager.LogError("@策划 【获取指定单位ID】传入的BeUnit为null,请查看配置!");
      return false;
    }
    SharedPBool isLevelId = this.IsLevelID;
    int num1;
    if ((isLevelId != null ? (isLevelId.Value ? 1 : 0) : 0) != 0)
    {
      int num2;
      switch (beUnit)
      {
        case InteractiveUnit interactiveUnit:
          num2 = interactiveUnit.LevelID;
          break;
        case EnemyUnit enemyUnit:
          num2 = enemyUnit.EnemyLevelID;
          break;
        case AlliedUnit alliedUnit:
          num2 = alliedUnit.AlliedLevelID;
          break;
        default:
          num2 = beUnit.ExcelID;
          break;
      }
      num1 = num2;
    }
    else
      num1 = beUnit.ExcelID;
    this.R_BeUnitID.SetValue(num1);
    return base.OnEnter();
  }
}
