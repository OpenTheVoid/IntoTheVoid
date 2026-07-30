// Decompiled with JetBrains decompiler
// Type: BeUnitExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPSData;
using UnityEngine;

#nullable disable
public static class BeUnitExtension
{
  public static float BeUnitTimeScale(this BeUnit beUnit)
  {
    float globalTimeScale = GameGlobalManager.GlobalTimeScale;
    return beUnit == null || beUnit.Invalid() ? globalTimeScale : beUnit.LocalTimeScale * globalTimeScale;
  }

  public static FriendCampUnitType BeUnitToFriendCampType(this BeUnit beUnit)
  {
    switch (beUnit)
    {
      case CharacterUnit unit:
        if (unit.IsNetworkedMecha())
          return FriendCampUnitType.MechaCharacter;
        if (unit.IsNetworkedPlayer())
          return FriendCampUnitType.NetworkedPlayer;
        if (unit is TempMechaUnit)
          return FriendCampUnitType.TempMechaCharacter;
        return unit.ExcelID == Singleton<TeamManager>.instance.MechaID ? (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InTestBattle ? FriendCampUnitType.MechaCharacter : FriendCampUnitType.TestMechaCharacter) : (unit is TempCharacterUnit ? FriendCampUnitType.TempCharacter : FriendCampUnitType.NormalCharacter);
      case AlliedUnit alliedUnit:
        switch (alliedUnit.AlliedType)
        {
          case CampType.Tower:
            return FriendCampUnitType.Tower;
          case CampType.Pet:
            return FriendCampUnitType.Pet;
          default:
            return FriendCampUnitType.Allied;
        }
      default:
        return FriendCampUnitType.Null;
    }
  }

  public static int GetBeUnitFindID(this BeUnit beUnit)
  {
    if (beUnit == null)
      return -1;
    return beUnit is AlliedUnit alliedUnit ? alliedUnit.AlliedLevelID : beUnit.ExcelID;
  }

  public static FriendCampUnitType ItemDataToCharacterFriendCampType(this ItemData itemData)
  {
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      return FriendCampUnitType.TestCharacter;
    if (itemData.IsTestMultiplayerItemData())
      return FriendCampUnitType.NetworkedPlayer;
    return itemData.SeqID <= 0 ? FriendCampUnitType.TempCharacter : FriendCampUnitType.NormalCharacter;
  }

  public static bool AIObjectFindTargetByHatred(
    this BeAIObject aiObject,
    List<GameObject> allTarget,
    out GameObject target)
  {
    target = (GameObject) null;
    if (!(bool) (Object) aiObject)
      return false;
    target = (GameObject) null;
    if (allTarget == null || allTarget.Count == 0)
      return false;
    float num1 = 9999f;
    foreach (GameObject gameObject in allTarget)
    {
      if (!((Object) gameObject == (Object) null))
      {
        BeObject component = gameObject.GetComponent<BeObject>();
        if (!((Object) component == (Object) null))
        {
          BeUnit beUnit = component.beUnit;
          if (beUnit != null)
          {
            FormulaUtilities.EnemyThreat enemyThreat = FormulaCalculate.EnemyThreat;
            float num2 = Vector3.Distance(aiObject.GetPointPos(TPSData.PointType.chest), component.GetPointPos(TPSData.PointType.chest));
            float attrValue = beUnit.GetAttrValue(AttributeType.Threat, AttributeStateType.Final, false);
            enemyThreat.Distance = (double) num2;
            enemyThreat.Threat = (double) attrValue;
            if (enemyThreat.GetValue() < (double) num1)
            {
              num1 = (float) enemyThreat.GetValue();
              target = component.gameObject;
            }
          }
        }
      }
    }
    return (Object) target != (Object) null;
  }
}
