// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIWeaponDisplayComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class UIWeaponDisplayComponent : MonoBehaviour
{
  private int entityResID;
  private Transform parent;
  private CommonEntityData entityLoadData;
  private BaseObject entityObject;
  private bool isDispose;
  private Action<BaseObject> _loadCallBack;

  public void AddCraftClaimPrimeEffect(
    Transform weaponTrans,
    int weaponInscriptionID,
    Action<BaseObject> loadCallBack = null)
  {
    if ((UnityEngine.Object) weaponTrans == (UnityEngine.Object) null)
      LogManager.LogError("AddCraftClaimPrimeEffect weaponTrans is Null");
    else if (weaponInscriptionID <= 0)
    {
      LogManager.LogError("AddCraftClaimPrimeEffect weaponInscriptionID is Null");
    }
    else
    {
      this.parent = weaponTrans;
      this._loadCallBack = loadCallBack;
      this.entityResID = weaponInscriptionID;
      this.LoadEntity();
    }
  }

  private void LoadEntity()
  {
    this.entityLoadData = EntityExtension.Show3DUIEntity(this.entityResID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      if (!(bool) (UnityEngine.Object) entity)
      {
        LogManager.LogError($"加载制造台私法武器特效模型失败 id={this.entityResID}");
      }
      else
      {
        Transform childByName = this.parent.FindChildByName("WeaponFX");
        if ((UnityEngine.Object) childByName != (UnityEngine.Object) null)
        {
          entity.transform.SetParent(childByName);
          entity.transform.localScale = Vector3.one;
          entity.transform.localPosition = Vector3.zero;
          entity.transform.localRotation = Quaternion.identity;
        }
        else
          LogManager.LogError($"Transform name = {childByName.name},找不到武器挂点");
        Action<BaseObject> loadCallBack = this._loadCallBack;
        if (loadCallBack == null)
          return;
        loadCallBack((BaseObject) entity);
      }
    }));
  }

  private void OnDisable()
  {
    if (!(bool) (UnityEngine.Object) this.entityObject)
      return;
    this.entityObject.gameObject.CustomActive(false);
  }

  public void Dispose()
  {
    if ((UnityEngine.Object) this.entityObject != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity(this.entityObject);
    else if (this.entityLoadData != null)
      GameEntry.Entity.HideEntity(this.entityLoadData.Id);
    this.entityLoadData = (CommonEntityData) null;
    this.entityObject = (BaseObject) null;
  }
}
