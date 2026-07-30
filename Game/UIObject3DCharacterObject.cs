// Decompiled with JetBrains decompiler
// Type: UIObject3DCharacterObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class UIObject3DCharacterObject : UIObject3DObjectBase
{
  private DissolveScript _dissolve;
  private FixedUpdateFollow[] _fixedUpdateFollows;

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

  protected override bool IsValidUserData(object userData) => userData is UIObject3DCharacterData;

  protected override UIObject3DDataBase GetLoadData(object userData)
  {
    return (UIObject3DDataBase) (userData as UIObject3DCharacterData);
  }

  protected override void OnLoadEntityEnd(UIObject3DDataBase data)
  {
    this.LoadShowModelEnd(data as UIObject3DCharacterData);
  }

  private void LoadShowModelEnd(UIObject3DCharacterData data)
  {
    this.gameObject.CustomActive(false);
    if (data.WeaponFrameData.weaponShtID > 0)
      Singleton<CharacterFrameColorMgr>.instance.AddDynamicFraneComponent(data.ResPath, this.gameObject, data.WeaponFrameData.frameShtID, data.WeaponFrameData.frameSeqID, data.WeaponFrameData.frameSuitShtID, data.WeaponFrameData.isSet2ExcelColor).ResetFrameColor();
    this.SetAnimatorParamBase((UIObject3DDataBase) data);
  }

  protected override void CheckCommonDirtyFlags(UIObject3DDataBase newData)
  {
    if (newData == null)
      return;
    UIObject3DCharacterData entityData1 = this.entityData as UIObject3DCharacterData;
    if (entityData1.ResID != newData.ResID || entityData1.ResPath != newData.ResPath)
      this.SetInstanceDirtyFlag(DirtyFlags.ResourcePath);
    Vector3? rot1 = entityData1.rot;
    Vector3? rot2 = newData.rot;
    if ((rot1.HasValue == rot2.HasValue ? (rot1.HasValue ? ((rot1 ?? default) != (rot2 ?? default) ? 1 : 0) : 0) : 1) != 0)
      this.SetInstanceDirtyFlag(DirtyFlags.Rotation);
    if (!this.IsAnimDataEqual(entityData1.aniData, newData.aniData))
      this.SetInstanceDirtyFlag(DirtyFlags.Animation);
    if (newData is UIObject3DCharacterData object3DcharacterData && this.entityData is UIObject3DCharacterData entityData2 && entityData2.WeaponFrameData != object3DcharacterData.WeaponFrameData)
      this.SetInstanceDirtyFlag(DirtyFlags.WeaponFrame);
    base.CheckCommonDirtyFlags(newData);
  }

  protected override void OnAnimationLoadComplete()
  {
    UniRx.Async.UniTaskExtensions.Forget(this.SetCharacterWeaponWithFrame((UIObject3DCharacterData) this.entityData));
  }

  public async UniTask SetCharacterWeaponWithFrame(UIObject3DCharacterData data)
  {
    UIObject3DCharacterObject dcharacterObject = this;
    CharaWFData weaponFrameData = data.WeaponFrameData;
    if (weaponFrameData.frameShtID > 0 && dcharacterObject.HasInstanceDirtyFlag(DirtyFlags.WeaponFrame))
    {
      dcharacterObject.ClearInstanceDirtyFlag(DirtyFlags.WeaponFrame);
      await UIObjectAsyncLoad.StartUIObjectTask(dcharacterObject.gameObject, weaponFrameData);
    }
    else
      Singleton<CharacterManager>.instance.ChangeCharacterWeapon(dcharacterObject.transform, weaponFrameData.weaponShtID, (Action<List<Transform>>) null);
    if (!((UnityEngine.Object) data.object3DScript != (UnityEngine.Object) null))
      return;
    data.object3DScript.LoadAssetEnd((IObject3DLoad) data);
    dcharacterObject.SetFrameSuitParams();
    data.IsLoadingComplete = true;
  }

  public void SetFrameSuitParams()
  {
    UIObject3DCharacterData entityData = (UIObject3DCharacterData) this.entityData;
    CharaWFData weaponFrameData = entityData.WeaponFrameData;
    UIObject3DBase object3Dscript = entityData.object3DScript;
    if (weaponFrameData.frameSuitShtID <= 0 || !weaponFrameData.isSet2SuitConfig)
      return;
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(weaponFrameData.frameSuitShtID);
    if (frameSuitSht == null)
      return;
    if (frameSuitSht.MinMaxZoom.Length >= 2)
    {
      object3Dscript.minCameraDistance = frameSuitSht.MinMaxZoom[0];
      object3Dscript.maxCameraDis = frameSuitSht.MinMaxZoom[1];
    }
    object3Dscript.CameraDistance = frameSuitSht.DefaultZoom;
    if (frameSuitSht.MinMaxY.Length >= 2)
    {
      object3Dscript.minYMove = frameSuitSht.MinMaxY[0];
      object3Dscript.maxYMove = frameSuitSht.MinMaxY[1];
    }
    object3Dscript.SetYOffset(frameSuitSht.DefaultY, true);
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
