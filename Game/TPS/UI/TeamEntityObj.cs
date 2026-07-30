// Decompiled with JetBrains decompiler
// Type: TPS.UI.TeamEntityObj
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using System;
using TPS.RunTime;
using TPSFramework;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class TeamEntityObj : UIObject3DObjectBase
{
  private TeamCharacterData _teamData;
  private readonly int _enterTeamStats = Animator.StringToHash("EnterTeamStats");

  protected override void OnInitSpecific(object userData)
  {
    this._teamData = userData as TeamCharacterData;
  }

  protected override bool IsValidUserData(object userData) => userData is TeamCharacterData;

  protected override UIObject3DDataBase GetLoadData(object userData)
  {
    return (UIObject3DDataBase) (userData as TeamCharacterData);
  }

  protected override void OnLoadEntityEnd(UIObject3DDataBase data)
  {
    this._teamData = data as TeamCharacterData;
    if (this._teamData == null)
      return;
    if (this._teamData.LoadToken.IsCancellationRequested)
    {
      this._teamData.Recycle();
    }
    else
    {
      this.gameObject.CustomActive(false);
      this._teamData.TeamEntityObject = this;
      this.transform.localScale = Vector3.one;
      this.transform.eulerAngles = Vector3.zero;
      this.transform.position = new Vector3(0.0f, 9999f, 0.0f);
      this.InitSpecialEffects();
      this.SetAnimatorParamBase((UIObject3DDataBase) this._teamData);
      this.InitCharacterModSlot();
      this.InitCharacterWeapon().Forget();
      this.gameObject.CustomActive(true);
      Action<GameObject> cbFun = this._teamData.cbFun;
      if (cbFun == null)
        return;
      cbFun(this.gameObject);
    }
  }

  private void InitSpecialEffects()
  {
    if (this._teamData.EffectID > 0)
      EntityExtension.Show3DUIEntity(this._teamData.EffectID, (TPSFramework.CreateBeObjectSuccessCallback) (effectObject =>
      {
        if (this._teamData == null || this._teamData.LoadToken.IsCancellationRequested)
        {
          this._teamData.RecycleEffect();
        }
        else
        {
          this._teamData.EffectEntityObject = effectObject;
          effectObject.Visible = true;
          effectObject.gameObject.SetLayer(this.gameObject.layer);
          effectObject.transform.position = this.transform.position;
          effectObject.transform.rotation = this.transform.rotation;
          effectObject.transform.localScale = Vector3.one;
        }
      }));
    else
      this._teamData.RecycleEffect();
  }

  protected override void OnAnimationLoadComplete()
  {
    if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
      this.Animator.SetInteger(this._enterTeamStats, this._teamData.PosIndex);
    TeamCharacterData teamData = this._teamData;
    if ((teamData != null ? (teamData.OtherLoadInfo.weaponShtID <= 0 ? 1 : 0) : 0) == 0)
      return;
    this.InitCharacterPosition();
  }

  private void InitCharacterPosition()
  {
    if (this._teamData == null)
      return;
    this.transform.position = this._teamData.TeamCharaPos;
    this.gameObject.SetLayer(LayerManager.TeamView);
    if (!((UnityEngine.Object) this._teamData.EffectEntityObject != (UnityEngine.Object) null))
      return;
    this._teamData.EffectEntityObject.gameObject.SetLayer(LayerManager.TeamView);
    this._teamData.EffectEntityObject.transform.position = this.transform.position;
  }

  private void InitCharacterModSlot()
  {
    TeamCharacterData teamData = this._teamData;
    if ((teamData != null ? (teamData.OtherLoadInfo.weaponShtID > 0 ? 1 : 0) : 0) == 0)
      return;
    Singleton<CharacterFrameColorMgr>.instance.AddDynamicFraneComponent(this._teamData.ResPath, this.gameObject, this._teamData.OtherLoadInfo.frameShtID, this._teamData.OtherLoadInfo.frameSeqID, this._teamData.OtherLoadInfo.frameSuitShtID, false).ResetFrameColor();
  }

  private async UniTaskVoid InitCharacterWeapon()
  {
    TeamEntityObj teamEntityObj = this;
    if (teamEntityObj._teamData.OtherLoadInfo.weaponShtID > 0 && teamEntityObj.HasInstanceDirtyFlag(DirtyFlags.WeaponFrame))
    {
      teamEntityObj.ClearInstanceDirtyFlag(DirtyFlags.WeaponFrame);
      await UIObjectAsyncLoad.StartUIObjectTask(teamEntityObj.gameObject, teamEntityObj._teamData.OtherLoadInfo, true);
      teamEntityObj.InitCharacterPosition();
    }
    foreach (FixedUpdateFollow componentsInChild in teamEntityObj.gameObject.transform.GetComponentsInChildren<FixedUpdateFollow>())
    {
      if (!componentsInChild.hadSetFollowData)
      {
        FixedUpdateFollow.UpdateType upType = componentsInChild.hadSetFollowData ? componentsInChild.updateType : FixedUpdateFollow.UpdateType.LateUpdate;
        componentsInChild.SetFollowData(teamEntityObj.gameObject, upType);
      }
    }
    teamEntityObj._teamData.IsLoadingComplete = true;
  }

  protected override void CheckCommonDirtyFlags(UIObject3DDataBase newData)
  {
    if (!(newData is TeamCharacterData teamCharacterData))
      return;
    if (this._teamData.OtherLoadInfo != teamCharacterData.OtherLoadInfo)
      this.SetInstanceDirtyFlag(DirtyFlags.WeaponFrame);
    this.SetInstanceDirtyFlag(DirtyFlags.Animation);
    base.CheckCommonDirtyFlags(newData);
  }

  protected internal override void OnRecycle()
  {
    this.OnObjectRecycle();
    CommonEntityData entityData = this.entityData;
    if (entityData != null)
      ((IReference) entityData).Release();
    this.entityData = (CommonEntityData) null;
  }
}
