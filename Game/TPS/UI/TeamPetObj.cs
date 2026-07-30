// Decompiled with JetBrains decompiler
// Type: TPS.UI.TeamPetObj
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class TeamPetObj : UIObject3DObjectBase
{
  private DissolveScript _dissolve;
  private FixedUpdateFollow[] _fixedUpdateFollows;
  private TeamPetData petItemData;

  protected override void OnInitSpecific(object userData)
  {
    this._dissolve = this.gameObject.GetComponentInChildren<DissolveScript>();
  }

  public void ResetDissollve()
  {
    if (!((UnityEngine.Object) this._dissolve != (UnityEngine.Object) null))
      return;
    this._dissolve.ResetDissollve();
  }

  protected override bool IsValidUserData(object userData) => userData is TeamPetData;

  protected override UIObject3DDataBase GetLoadData(object userData)
  {
    return (UIObject3DDataBase) (userData as TeamPetData);
  }

  protected override void OnLoadEntityEnd(UIObject3DDataBase data)
  {
    this.petItemData = data as TeamPetData;
    if (this.petItemData == null)
      return;
    if (this.petItemData.LoadToken.IsCancellationRequested)
      this.petItemData.Recycle();
    else
      this.LoadShowModelEnd(this.petItemData);
  }

  private void LoadShowModelEnd(TeamPetData data)
  {
    this.gameObject.CustomActive(false);
    this.SetAnimatorParamBase((UIObject3DDataBase) data);
  }

  protected override void CheckCommonDirtyFlags(UIObject3DDataBase newData)
  {
    if (newData == null)
      return;
    TeamPetData entityData = this.entityData as TeamPetData;
    if (entityData.ResID != newData.ResID || entityData.ResPath != newData.ResPath)
      this.SetInstanceDirtyFlag(DirtyFlags.ResourcePath);
    Vector3? rot1 = entityData.rot;
    Vector3? rot2 = newData.rot;
    if ((rot1.HasValue == rot2.HasValue ? (rot1.HasValue ? ((rot1 ?? default) != (rot2 ?? default) ? 1 : 0) : 0) : 1) != 0)
      this.SetInstanceDirtyFlag(DirtyFlags.Rotation);
    if (!this.IsAnimDataEqual(entityData.aniData, newData.aniData))
      this.SetInstanceDirtyFlag(DirtyFlags.Animation);
    this.SetInstanceDirtyFlag(DirtyFlags.WeaponFrame);
    base.CheckCommonDirtyFlags(newData);
  }

  protected override void OnAnimationLoadComplete()
  {
    UniRx.Async.UniTaskExtensions.Forget(this.SetPetAppearance((TeamPetData) this.entityData));
  }

  public async UniTask SetPetAppearance(TeamPetData data)
  {
    TeamPetObj teamPetObj = this;
    PetHelpData petData = data.PetData;
    List<int> petAppearanceIds = petData.petAppearanceIDs;
    // ISSUE: explicit non-virtual call
    if ((petAppearanceIds != null ? ((petAppearanceIds.Count) > 0 ? 1 : 0) : 0) != 0 && teamPetObj.HasInstanceDirtyFlag(DirtyFlags.WeaponFrame))
    {
      teamPetObj.ClearInstanceDirtyFlag(DirtyFlags.WeaponFrame);
      await UIObjectAsyncLoad.StartUIObjectTask(teamPetObj.gameObject, petData, new Action<List<Transform>>(teamPetObj.OnAppearanceLoadEnd), new Action<Transform>(teamPetObj.OnLightLoadEnd));
    }
    teamPetObj.SetPetScale();
    data.IsLoadingComplete = true;
    teamPetObj.InitCharacterPosition(data);
    Action<GameObject> cbFun = data.cbFun;
    if (cbFun == null)
      return;
    cbFun(teamPetObj.gameObject);
  }

  private void OnAppearanceLoadEnd(List<Transform> allEntity)
  {
    if (this.petItemData.LoadToken.IsCancellationRequested)
    {
      allEntity.ForEach((Action<Transform>) (t => Singleton<CharacterManager>.instance.RecycleSinglePetAppearance(t)));
      allEntity?.Clear();
    }
    else
      this.gameObject.CustomActive(true);
  }

  private void OnLightLoadEnd(Transform entity)
  {
    if (!this.petItemData.LoadToken.IsCancellationRequested)
      return;
    Singleton<CharacterManager>.instance.RecycleLightObj(entity);
  }

  private void InitCharacterPosition(TeamPetData teamData)
  {
    this.transform.position = teamData.TeamCharaPos;
    this.gameObject.SetLayer(LayerManager.TeamView);
  }

  public void SetPetScale()
  {
    TeamPetData entityData = (TeamPetData) this.entityData;
    this.gameObject.transform.localScale = Vector3.one * 1f;
  }

  protected internal override void OnRecycle() => this.OnObjectRecycle();
}
