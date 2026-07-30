// Decompiled with JetBrains decompiler
// Type: UIObject3DPetObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class UIObject3DPetObject : UIObject3DObjectBase
{
  private DissolveScript _dissolve;
  private FixedUpdateFollow[] _fixedUpdateFollows;

  protected override void OnInitSpecific(object userData)
  {
    this._dissolve = this.gameObject.GetComponentInChildren<DissolveScript>();
  }

  public void ResetDissollve()
  {
    if (!((Object) this._dissolve != (Object) null))
      return;
    this._dissolve.ResetDissollve();
  }

  protected override bool IsValidUserData(object userData) => userData is UIObject3DPetData;

  protected override UIObject3DDataBase GetLoadData(object userData)
  {
    return (UIObject3DDataBase) (userData as UIObject3DPetData);
  }

  protected override void OnLoadEntityEnd(UIObject3DDataBase data)
  {
    this.LoadShowModelEnd(data as UIObject3DPetData);
  }

  private void LoadShowModelEnd(UIObject3DPetData data)
  {
    this.gameObject.transform.localScale = Vector3.zero;
    this.SetAnimatorParamBase((UIObject3DDataBase) data);
  }

  protected override void CheckCommonDirtyFlags(UIObject3DDataBase newData)
  {
    if (newData == null)
      return;
    UIObject3DPetData entityData = this.entityData as UIObject3DPetData;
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
    UniRx.Async.UniTaskExtensions.Forget(this.SetPetAppearance((UIObject3DPetData) this.entityData));
  }

  public async UniTask SetPetAppearance(UIObject3DPetData data)
  {
    UIObject3DPetObject object3DpetObject = this;
    PetHelpData petData = data.PetData;
    List<int> petAppearanceIds = petData.petAppearanceIDs;
    // ISSUE: explicit non-virtual call
    if ((petAppearanceIds != null ? ((petAppearanceIds.Count) > 0 ? 1 : 0) : 0) != 0 && object3DpetObject.HasInstanceDirtyFlag(DirtyFlags.WeaponFrame))
    {
      object3DpetObject.ClearInstanceDirtyFlag(DirtyFlags.WeaponFrame);
      await UIObjectAsyncLoad.StartUIObjectTask(object3DpetObject.gameObject, petData);
    }
    if (!((Object) data.object3DScript != (Object) null))
      return;
    data.object3DScript.LoadAssetEnd((IObject3DLoad) data);
    object3DpetObject.SetPetScale();
    data.IsLoadingComplete = true;
  }

  public void SetPetScale()
  {
    UIObject3DPetData entityData = (UIObject3DPetData) this.entityData;
    this.gameObject.transform.localScale = Vector3.one * (entityData != null ? entityData.PetData.petScale : 1f);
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
