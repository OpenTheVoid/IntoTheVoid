// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitCampUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using System;

#nullable disable
namespace TPS.RunTime;

public static class BeUnitCampUtility
{
  public static int GetLayerMask(this BeUnit beUnit, BeUnitCampRelation relation)
  {
    switch (beUnit.BeUnitCamp)
    {
      case BeUnitCamp.None:
        return 0;
      case BeUnitCamp.Character1:
      case BeUnitCamp.Character2:
      case BeUnitCamp.Character3:
      case BeUnitCamp.Character4:
      case BeUnitCamp.Character5:
        int layerMask1 = 0;
        if ((relation & BeUnitCampRelation.Enemy) != BeUnitCampRelation.None)
          layerMask1 = layerMask1 | 1 << LayerManager.Enemy | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Self) != BeUnitCampRelation.None)
          layerMask1 = layerMask1 | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Team) != BeUnitCampRelation.None)
          layerMask1 = layerMask1 | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Neutral) != BeUnitCampRelation.None)
          layerMask1 = layerMask1 | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        return layerMask1;
      case BeUnitCamp.Enemy1:
      case BeUnitCamp.Enemy2:
      case BeUnitCamp.Enemy3:
      case BeUnitCamp.Enemy4:
      case BeUnitCamp.Enemy5:
        int layerMask2 = 0;
        if ((relation & BeUnitCampRelation.Enemy) != BeUnitCampRelation.None)
          layerMask2 = layerMask2 | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Enemy | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Self) != BeUnitCampRelation.None)
          layerMask2 = layerMask2 | 1 << LayerManager.Enemy | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Team) != BeUnitCampRelation.None)
          layerMask2 = layerMask2 | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Enemy | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Neutral) != BeUnitCampRelation.None)
          layerMask2 = layerMask2 | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        return layerMask2;
      case BeUnitCamp.EnemyNeutrality:
        int layerMask3 = 0;
        if ((relation & BeUnitCampRelation.Enemy) != BeUnitCampRelation.None)
          layerMask3 = layerMask3 | 1 << LayerManager.Enemy | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Self) != BeUnitCampRelation.None)
          layerMask3 = layerMask3 | 1 << LayerManager.Enemy | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Team) != BeUnitCampRelation.None)
          layerMask3 = layerMask3 | 1 << LayerManager.Enemy | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Neutral) != BeUnitCampRelation.None)
          layerMask3 = layerMask3 | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        return layerMask3;
      case BeUnitCamp.Confusion:
        int layerMask4 = 0;
        if ((relation & BeUnitCampRelation.Enemy) != BeUnitCampRelation.None)
          layerMask4 = layerMask4 | 1 << LayerManager.Enemy | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Self) != BeUnitCampRelation.None)
          layerMask4 = layerMask4 | 1 << LayerManager.Enemy | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Team) != BeUnitCampRelation.None)
          layerMask4 = layerMask4 | 1 << LayerManager.Enemy | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        if ((relation & BeUnitCampRelation.Neutral) != BeUnitCampRelation.None)
          layerMask4 = layerMask4 | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility;
        return layerMask4;
      default:
        LogManager.LogError($"未实现阵营{beUnit.BeUnitCamp}");
        return 0;
    }
  }

  public static bool CheckSelf(BeUnitCampRelation relation)
  {
    return (relation & BeUnitCampRelation.Self) != 0;
  }

  public static bool CheckTeam(BeUnitCampRelation relation)
  {
    return (relation & BeUnitCampRelation.Team) != 0;
  }

  public static bool CheckCampRelation(BeUnit self, BeUnit other, BeUnitCampRelation Camp)
  {
    return self != null && other != null && (BeUnitCampUtility.CheckSelf(Camp) || !BeUnitCampUtility.CheckTeam(Camp) || self != other) && BeUnitCampUtility.CheckRelation(Camp, self.BeUnitCamp, other.BeUnitCamp);
  }

  public static bool CheckRelation(BeUnitCampRelation relation, BeUnitCamp self, BeUnitCamp other)
  {
    if (relation == BeUnitCampRelation.None)
      return BeUnitCampUtility.IsEnemy(self, other);
    bool flag = false;
    if ((relation & BeUnitCampRelation.Enemy) != BeUnitCampRelation.None)
      flag |= BeUnitCampUtility.IsEnemy(self, other);
    if ((relation & BeUnitCampRelation.Team) != BeUnitCampRelation.None)
      flag |= BeUnitCampUtility.IsTeam(self, other);
    return flag;
  }

  public static bool IsTeam(BeUnitCamp self, BeUnitCamp other)
  {
    switch (self)
    {
      case BeUnitCamp.None:
      case BeUnitCamp.Character1:
      case BeUnitCamp.Character2:
      case BeUnitCamp.Character3:
      case BeUnitCamp.Character4:
      case BeUnitCamp.Character5:
        return other == BeUnitCamp.Character1 || other == BeUnitCamp.Character2 || other == BeUnitCamp.Character3 || other == BeUnitCamp.Character4 || other == BeUnitCamp.Character5;
      case BeUnitCamp.Enemy1:
        return other == BeUnitCamp.Enemy1 || other == BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy2:
        return other == BeUnitCamp.Enemy2 || other == BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy3:
        return other == BeUnitCamp.Enemy3 || other == BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy4:
        return other == BeUnitCamp.Enemy4 || other == BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy5:
        return other == BeUnitCamp.Enemy5 || other == BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.EnemyNeutrality:
        return other == BeUnitCamp.Character1 || other == BeUnitCamp.Character2 || other == BeUnitCamp.Character3 || other == BeUnitCamp.Character4 || other == BeUnitCamp.Character5;
      case BeUnitCamp.Confusion:
        return other == BeUnitCamp.EnemyNeutrality;
      default:
        throw new ArgumentOutOfRangeException(nameof (self), (object) self, (string) null);
    }
  }

  public static bool IsEnemy(BeUnitCamp self, BeUnitCamp other)
  {
    switch (self)
    {
      case BeUnitCamp.None:
      case BeUnitCamp.Character1:
      case BeUnitCamp.Character2:
      case BeUnitCamp.Character3:
      case BeUnitCamp.Character4:
      case BeUnitCamp.Character5:
        return other == BeUnitCamp.Enemy1 || other == BeUnitCamp.Enemy2 || other == BeUnitCamp.Enemy3 || other == BeUnitCamp.Enemy4 || other == BeUnitCamp.Enemy5 || other == BeUnitCamp.EnemyNeutrality || other == BeUnitCamp.Confusion;
      case BeUnitCamp.Enemy1:
        return other != BeUnitCamp.Enemy1 && other != BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy2:
        return other != BeUnitCamp.Enemy2 && other != BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy3:
        return other != BeUnitCamp.Enemy3 && other != BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy4:
        return other != BeUnitCamp.Enemy4 && other != BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.Enemy5:
        return other != BeUnitCamp.Enemy5 && other != BeUnitCamp.EnemyNeutrality;
      case BeUnitCamp.EnemyNeutrality:
        return other != BeUnitCamp.Character1 && other != BeUnitCamp.EnemyNeutrality && other != BeUnitCamp.Character2 && other != BeUnitCamp.Character3 && other != BeUnitCamp.Character4 && other != BeUnitCamp.Character5;
      case BeUnitCamp.Confusion:
        return other != BeUnitCamp.EnemyNeutrality;
      default:
        throw new ArgumentOutOfRangeException(nameof (self), (object) self, (string) null);
    }
  }
}
