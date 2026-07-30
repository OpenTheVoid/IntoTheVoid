// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EmyModifyTargetStateCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EmyModifyTargetStateCtrl : BeAIModifyTargetStateCtrl
{
  private static BuffFlag[] EfxBuffFlag = new BuffFlag[3]
  {
    BuffFlag.Burn,
    BuffFlag.Poison,
    BuffFlag.Shock
  };
  private EnemyUnit _enemyUnit;
  private Dictionary<BuffFlag, EffectData> flagEffectDict;

  public override void Init(BeUnit beUnit)
  {
    base.Init(beUnit);
    this._enemyUnit = beUnit as EnemyUnit;
    if (this._enemyUnit == null)
      return;
    if (this.flagEffectDict == null)
      this.flagEffectDict = new Dictionary<BuffFlag, EffectData>();
    else
      this.flagEffectDict.Clear();
    Modify_ThreatConfusion state1 = ReferencePool.Acquire<Modify_ThreatConfusion>();
    state1.Init(this._enemyUnit);
    this.AddModifyState((IModifyState) state1);
    Modify_EnemyInvincible state2 = ReferencePool.Acquire<Modify_EnemyInvincible>();
    state2.Init(this._enemyUnit);
    this.AddModifyState((IModifyState) state2);
    Modify_ThreatTTaunted state3 = ReferencePool.Acquire<Modify_ThreatTTaunted>();
    state3.Init(this._enemyUnit);
    this.AddModifyState((IModifyState) state3);
    EnemyLevelSht enemyLevelSht = this._enemyUnit.EnemyLevelSht;
    if ((enemyLevelSht != null ? (enemyLevelSht.EnmType == EnmType.Epic ? 1 : 0) : 0) == 0)
      return;
    Modify_EnemyShowHpBar state4 = ReferencePool.Acquire<Modify_EnemyShowHpBar>();
    state4.Init(this._enemyUnit);
    this.AddModifyState((IModifyState) state4);
  }

  private void AddModifyState(IModifyState state) => this.modifyList.Add(state);

  public override void ModifyState()
  {
    base.ModifyState();
    EnemyAsset objectConfig = this._enemyUnit?.beObject?.ObjectConfig;
    if ((Object) objectConfig == (Object) null)
      return;
    Dictionary<BuffFlag, int> buffFlagEfxDict = objectConfig.buffFlagEfxDict;
    if (buffFlagEfxDict == null || buffFlagEfxDict.Count <= 0)
      return;
    foreach (BuffFlag buffFlag in EmyModifyTargetStateCtrl.EfxBuffFlag)
    {
      int num;
      if (buffFlagEfxDict.TryGetValue(buffFlag, out num))
      {
        bool flag = Singleton<BuffManager>.instance.UnitExistBuffFlag((IBuffTarget) this._enemyUnit, buffFlag);
        EffectData effectData;
        if (this.flagEffectDict.TryGetValue(buffFlag, out effectData))
        {
          if (!flag)
          {
            EntityExtension.HideCommonEntity(effectData.Id);
            this.flagEffectDict.Remove(buffFlag);
          }
        }
        else if (flag)
        {
          GameObject pointGameObject = this._enemyUnit?.beObject?.GetPointGameObject(TPSData.PointType.origin);
          if (!((Object) pointGameObject == (Object) null))
          {
            EffectData effectByIdAsync = Singleton<EffectManager>.instance.CreateEffectByIDAsync(new EffectCompose()
            {
              ExcelID = num,
              Position = pointGameObject.transform.position,
              Rotation = Quaternion.identity,
              Scale = Vector3.one,
              Independent = false,
              ForceFollow = true,
              DurationTime = -1f,
              Parent = (GameObject) null,
              ForceFollowObject = pointGameObject,
              PosOffset = Vector3.zero,
              FollowRotation = true,
              OriginalCreator = (BeUnit) this._enemyUnit
            }, (LoadSuccessesNextFrameCallBack) (efxObj => EmyModifyTargetStateCtrl.CallBack(efxObj)));
            this.flagEffectDict[buffFlag] = effectByIdAsync;
          }
        }
      }
    }
  }

  private static void CallBack(EffectObject efxObj)
  {
    if (efxObj.OriginalCreator == null || (Object) efxObj.OriginalCreator.beObject == (Object) null)
    {
      EntityExtension.HideCommonEntity((BaseObject) efxObj);
    }
    else
    {
      if (!(efxObj.OriginalCreator is EnemyUnit originalCreator))
        return;
      originalCreator.SetEffectShape(efxObj.transform);
    }
  }

  public override void Clear()
  {
    base.Clear();
    if (this.flagEffectDict != null)
    {
      foreach (KeyValuePair<BuffFlag, EffectData> keyValuePair in this.flagEffectDict)
      {
        if (keyValuePair.Value != null)
          EntityExtension.HideCommonEntity(keyValuePair.Value.Id);
      }
      this.flagEffectDict.Clear();
    }
    this._enemyUnit = (EnemyUnit) null;
  }
}
