// Decompiled with JetBrains decompiler
// Type: CharacterAccessoryObjectCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class CharacterAccessoryObjectCtrl
{
  public CharacterObject characterObject;
  private CharacterUnit beUnit;
  private List<CommonEntityData> accessoryDataList;
  private List<int> accessoryBuffIdList;
  private CommonEntityObject cloakEntityObj;
  private CommonEntityObject helmetEntityObj;
  private CommonEntityObject tailEntityObj;
  private CommonEntityObject circletEntityObj;
  private CommonEntityObject afterimgaeEntityObj;
  private CommonEntityObject suspensionEntityObj;
  private CommonEntityObject wingEntityObj;
  private CommonEntityObject phantomEntityObj;
  private bool isDisposed;
  private bool isSettingAccessory;
  private int initHadLoadFlag;

  public Transform cloakObj { get; private set; }

  public bool initLoadEnd => (this.initHadLoadFlag & (int) byte.MaxValue) != 0;

  public CharacterAccessoryObjectCtrl(CharacterObject charaObject)
  {
    this.characterObject = charaObject;
    this.beUnit = this.characterObject.beUnit;
  }

  public async void SetAccessoryPrefab()
  {
    if (this.isDisposed || this.isSettingAccessory || !(bool) (UnityEngine.Object) this.characterObject)
      return;
    this.isSettingAccessory = true;
    this.CloseAccessoryBeforeLoad();
    try
    {
      Dictionary<int, FrameAccessorySht> accessoryDict = this.characterObject.beUnit.accessoryDict;
      if (accessoryDict == null || accessoryDict.Count <= 0)
        this.ResetFrameColor();
      else if (this.accessoryDataList == null)
      {
        await this.InitializeAccessories();
      }
      else
      {
        if (this.accessoryDataList.Count == this.beUnit.accessoryDict.Count)
          return;
        await this.UpdateAccessories();
      }
      this.SetAllCommonAccessory();
      this.ResetFrameColor();
      this.characterObject.SetPhysicsRootState(true);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"SetAccessoryPrefab failed: {ex.Message} + {ex.StackTrace}");
    }
    finally
    {
      this.isSettingAccessory = false;
    }
  }

  private void CloseAccessoryBeforeLoad()
  {
    if (!(bool) (UnityEngine.Object) this.characterObject)
      return;
    Transform transform = this.characterObject.transform.Find("ModelSlot");
    if (!(bool) (UnityEngine.Object) transform)
      return;
    this.cloakObj = transform.Find("Cloak");
    if (!(bool) (UnityEngine.Object) this.cloakObj)
      return;
    this.cloakObj.gameObject.CustomActive(false);
  }

  private async UniTask InitializeAccessories()
  {
    CharacterAccessoryObjectCtrl accessoryObjectCtrl = this;
    accessoryObjectCtrl.accessoryDataList = new List<CommonEntityData>(accessoryObjectCtrl.beUnit.accessoryDict.Count);
    accessoryObjectCtrl.accessoryBuffIdList = new List<int>();
    await Singleton<CharacterManager>.instance.ChangeCharacterAccessoryArray(accessoryObjectCtrl.characterObject.transform, accessoryObjectCtrl.beUnit.GetCharacterFrameSuitID(), AccessoryLoadGroupFlag.Battle, accessoryObjectCtrl.beUnit.accessoryDict, new Action<List<Transform>>(accessoryObjectCtrl.ChangeAccessoryCallBack), accessoryObjectCtrl.accessoryDataList);
    accessoryObjectCtrl.AddAccessoryBuffs();
  }

  private async UniTask UpdateAccessories()
  {
    CharacterAccessoryObjectCtrl accessoryObjectCtrl = this;
    accessoryObjectCtrl.CleanupAccessoryData();
    accessoryObjectCtrl.accessoryDataList = new List<CommonEntityData>(accessoryObjectCtrl.beUnit.accessoryDict.Count);
    await Singleton<CharacterManager>.instance.ChangeCharacterAccessoryArray(accessoryObjectCtrl.characterObject.transform, accessoryObjectCtrl.beUnit.GetCharacterFrameSuitID(), AccessoryLoadGroupFlag.Battle, accessoryObjectCtrl.beUnit.accessoryDict, new Action<List<Transform>>(accessoryObjectCtrl.ChangeAccessoryCallBack), accessoryObjectCtrl.accessoryDataList);
    accessoryObjectCtrl.AddAccessoryBuffs();
  }

  private void AddAccessoryBuffs()
  {
    if (this.beUnit?.accessoryDict == null)
      return;
    foreach (KeyValuePair<int, FrameAccessorySht> keyValuePair in this.beUnit.accessoryDict)
    {
      FrameAccessorySht frameAccessorySht = keyValuePair.Value;
      if ((frameAccessorySht != null ? (frameAccessorySht.AccessoryBUFF > 0 ? 1 : 0) : 0) != 0)
      {
        this.accessoryBuffIdList.Add(keyValuePair.Value.AccessoryBUFF);
        Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this.beUnit, keyValuePair.Value.AccessoryBUFF);
      }
    }
  }

  private void CleanupAccessoryData()
  {
    this.accessoryDataList?.ForEach((Action<CommonEntityData>) (x => x?.OnRecycle()));
    if (this.accessoryBuffIdList == null)
      return;
    foreach (int accessoryBuffId in this.accessoryBuffIdList)
      Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) this.beUnit, accessoryBuffId);
    this.accessoryBuffIdList.Clear();
  }

  private void SetAllCommonAccessory()
  {
    this.SetCloakPrefab();
    this.SetTailPrefab();
    this.SetHelmetPrefab();
    this.SetCircletPrefab();
    this.SetAfterimagePrefab();
    this.SetSuspensionPrefab();
    this.SetWingPrefab();
    this.SetPhantomPrefab();
  }

  private void SetCloakPrefab()
  {
    try
    {
      if (this.beUnit?.cloakFrameCommonAccessorySht != null)
      {
        UniRx.Async.UniTaskExtensions.Forget(Singleton<CharacterManager>.instance.SetCloakCommonAcc(this.characterObject.transform, this.beUnit.cloakFrameCommonAccessorySht.ID, this.beUnit.GetCharacterFrameSuitID(), AccessoryLoadGroupFlag.Battle, new Action<ResourceType, UnityEngine.Object>(this.ChangeCloakCallBack)));
      }
      else
      {
        this.initHadLoadFlag &= 4;
        if (!(bool) (UnityEngine.Object) this.cloakObj)
          return;
        this.characterObject.skinRenderGroup?.InitCommonAccSkinnedMeshRender(AccessoryType.Cloak, this.cloakObj);
        this.cloakObj.gameObject.CustomActive(false);
      }
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 4;
      Debug.LogError((object) ("SetCloakPrefab failed: " + ex.Message));
    }
  }

  private void SetHelmetPrefab()
  {
    try
    {
      if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
        return;
      if (this.beUnit.helmetFrameCommonAccessorySht == null)
        this.initHadLoadFlag &= 2;
      else if (this.NotNeedLoadCommonAccEntity(this.beUnit.helmetFrameCommonAccessorySht, AccessoryType.Helmet))
        this.initHadLoadFlag &= 2;
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByShtID(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), this.beUnit.helmetFrameCommonAccessorySht.ID, 10, AccessoryLoadGroupFlag.Battle, new Action<Transform>(this.ChangeHelmetCallback));
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 2;
      Debug.LogError((object) ("SetCloakPrefab failed: " + ex.Message));
    }
  }

  private void SetTailPrefab()
  {
    try
    {
      if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
        return;
      if (this.beUnit.tailFrameCommonAccessorySht == null)
        this.initHadLoadFlag &= 1;
      else if (this.NotNeedLoadCommonAccEntity(this.beUnit.tailFrameCommonAccessorySht, AccessoryType.Tail))
        this.initHadLoadFlag &= 1;
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByShtID(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), this.beUnit.tailFrameCommonAccessorySht.ID, 9, AccessoryLoadGroupFlag.Battle, new Action<Transform>(this.ChangeTailCallback));
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 1;
      Debug.LogError((object) ("SetTailPrefab failed: " + ex.Message));
    }
  }

  private void SetWingPrefab()
  {
    try
    {
      if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
        return;
      if (this.beUnit.wingFrameCommonAccessorySht == null)
        this.initHadLoadFlag &= 128 /*0x80*/;
      else if (this.NotNeedLoadCommonAccEntity(this.beUnit.wingFrameCommonAccessorySht, AccessoryType.Wing))
        this.initHadLoadFlag &= 128 /*0x80*/;
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByShtID(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), this.beUnit.wingFrameCommonAccessorySht.ID, 15, AccessoryLoadGroupFlag.Battle, new Action<Transform>(this.ChangeWingCallback));
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 128 /*0x80*/;
      Debug.LogError((object) ("SetWingPrefab failed: " + ex.Message));
    }
  }

  private void SetPhantomPrefab()
  {
    try
    {
      if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
        return;
      if (this.beUnit.phantomFrameCommonAccessorySht == null)
        this.initHadLoadFlag &= 64 /*0x40*/;
      else if (this.NotNeedLoadCommonAccEntity(this.beUnit.phantomFrameCommonAccessorySht, AccessoryType.Phantom))
        this.initHadLoadFlag &= 64 /*0x40*/;
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByShtID(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), this.beUnit.phantomFrameCommonAccessorySht.ID, 14, AccessoryLoadGroupFlag.Battle, new Action<Transform>(this.ChangePhantomCallback));
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 64 /*0x40*/;
      Debug.LogError((object) ("SetPhantomPrefab failed: " + ex.Message));
    }
  }

  private bool NotNeedLoadCommonAccEntity(FrameCommonAccessorySht accSht, AccessoryType accType)
  {
    if (accSht == null)
      return true;
    if (accSht.ResID > 0)
      return false;
    this.AfterChangeCommonAcc(accSht, accType, false);
    return true;
  }

  private void SetCircletPrefab()
  {
    try
    {
      if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
        return;
      if (this.beUnit.circletFrameCommonAccessorySht == null)
        this.initHadLoadFlag &= 8;
      else if (this.NotNeedLoadCommonAccEntity(this.beUnit.circletFrameCommonAccessorySht, AccessoryType.Circlet))
        this.initHadLoadFlag &= 8;
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByShtID(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), this.beUnit.circletFrameCommonAccessorySht.ID, 11, AccessoryLoadGroupFlag.Battle, new Action<Transform>(this.ChangeCircletCallback));
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 8;
      Debug.LogError((object) ("SetCircletPrefab failed: " + ex.Message));
    }
  }

  private void SetAfterimagePrefab()
  {
    try
    {
      if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
        return;
      if (this.beUnit.afterimageFrameCommonAccessorySht == null)
        this.initHadLoadFlag &= 16 /*0x10*/;
      else if (this.NotNeedLoadCommonAccEntity(this.beUnit.afterimageFrameCommonAccessorySht, AccessoryType.Afterimage))
        this.initHadLoadFlag &= 16 /*0x10*/;
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByShtID(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), this.beUnit.afterimageFrameCommonAccessorySht.ID, 12, AccessoryLoadGroupFlag.Battle, new Action<Transform>(this.ChangeAfterimageCallback));
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 16 /*0x10*/;
      Debug.LogError((object) ("SetAfterimagePrefab failed: " + ex.Message));
    }
  }

  private void SetSuspensionPrefab()
  {
    try
    {
      if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
        return;
      if (this.beUnit.suspensionFrameCommonAccessorySht == null)
        this.initHadLoadFlag &= 32 /*0x20*/;
      else if (this.NotNeedLoadCommonAccEntity(this.beUnit.suspensionFrameCommonAccessorySht, AccessoryType.Suspension))
        this.initHadLoadFlag &= 32 /*0x20*/;
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessoryByShtID(this.characterObject.transform, this.beUnit.GetCharacterFrameSuitID(), this.beUnit.suspensionFrameCommonAccessorySht.ID, 13, AccessoryLoadGroupFlag.Battle, new Action<Transform>(this.ChangeSuspensionCallback));
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 32 /*0x20*/;
      Debug.LogError((object) ("SetAfterimagePrefab failed: " + ex.Message));
    }
  }

  private void ChangeHelmetCallback(Transform helmet)
  {
    this.initHadLoadFlag &= 2;
    if ((UnityEngine.Object) helmet == (UnityEngine.Object) null || this.isDisposed)
      return;
    if ((UnityEngine.Object) this.helmetEntityObj != (UnityEngine.Object) null)
    {
      this.helmetEntityObj.OnRecycle();
      this.helmetEntityObj = (CommonEntityObject) null;
    }
    try
    {
      this.helmetEntityObj = helmet.GetComponent<CommonEntityObject>();
      this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Helmet, this.helmetEntityObj.transform);
      this.AfterChangeCommonAcc(this.beUnit.helmetFrameCommonAccessorySht, AccessoryType.Helmet, true);
    }
    catch (Exception ex)
    {
      this.initHadLoadFlag &= 2;
      Debug.LogError((object) ("ChangeHelmetCallback failed: " + ex.Message));
    }
  }

  private void ChangeCircletCallback(Transform circlet)
  {
    this.initHadLoadFlag &= 8;
    if ((UnityEngine.Object) circlet == (UnityEngine.Object) null || this.isDisposed || this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
      return;
    if ((UnityEngine.Object) this.circletEntityObj != (UnityEngine.Object) null)
    {
      this.circletEntityObj.OnRecycle();
      this.circletEntityObj = (CommonEntityObject) null;
    }
    try
    {
      this.circletEntityObj = circlet.GetComponent<CommonEntityObject>();
      this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Circlet, this.circletEntityObj.transform);
      this.AfterChangeCommonAcc(this.beUnit.circletFrameCommonAccessorySht, AccessoryType.Circlet, true);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangeCircletCallback failed: " + ex.Message));
    }
  }

  private void ChangeAfterimageCallback(Transform afterimgae)
  {
    this.initHadLoadFlag &= 16 /*0x10*/;
    if ((UnityEngine.Object) afterimgae == (UnityEngine.Object) null || this.isDisposed)
      return;
    if ((UnityEngine.Object) this.afterimgaeEntityObj != (UnityEngine.Object) null)
    {
      this.afterimgaeEntityObj.OnRecycle();
      this.afterimgaeEntityObj = (CommonEntityObject) null;
    }
    try
    {
      this.afterimgaeEntityObj = afterimgae.GetComponent<CommonEntityObject>();
      this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Afterimage, this.afterimgaeEntityObj.transform);
      this.AfterChangeCommonAcc(this.beUnit.afterimageFrameCommonAccessorySht, AccessoryType.Afterimage, true);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangeAfterimageCallback failed: " + ex.Message));
    }
  }

  private void ChangeCloakCallBack(ResourceType resType, UnityEngine.Object cloak)
  {
    this.initHadLoadFlag &= 4;
    if (this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject || this.isDisposed || this.characterObject.skinRenderGroup == null)
      return;
    if ((UnityEngine.Object) this.cloakEntityObj != (UnityEngine.Object) null)
    {
      this.cloakEntityObj.OnRecycle();
      this.cloakEntityObj = (CommonEntityObject) null;
    }
    try
    {
      if (resType != ResourceType.Material)
      {
        Transform transform = cloak as Transform;
        if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
        {
          this.cloakEntityObj = transform.GetComponent<CommonEntityObject>();
          this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Cloak, transform.transform);
        }
        this.AfterChangeCommonAcc(this.beUnit.cloakFrameCommonAccessorySht, AccessoryType.Cloak, true);
        this.cloakObj.gameObject.CustomActive(false);
      }
      else
      {
        this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Cloak, this.cloakObj);
        this.AfterChangeCommonAcc(this.beUnit.cloakFrameCommonAccessorySht, AccessoryType.Cloak, true);
        this.cloakObj.gameObject.CustomActive(true);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"ChangeCloakCallBack failed: {ex.Message},resType={resType}");
    }
  }

  private void ChangeTailCallback(Transform tail)
  {
    this.initHadLoadFlag &= 1;
    if ((UnityEngine.Object) tail == (UnityEngine.Object) null || this.isDisposed || this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
      return;
    if ((UnityEngine.Object) this.tailEntityObj != (UnityEngine.Object) null)
    {
      this.tailEntityObj.OnRecycle();
      this.tailEntityObj = (CommonEntityObject) null;
    }
    try
    {
      this.tailEntityObj = tail.GetComponent<CommonEntityObject>();
      this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Tail, this.tailEntityObj.transform);
      this.AfterChangeCommonAcc(this.beUnit.tailFrameCommonAccessorySht, AccessoryType.Tail, true);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangeHelmetCallback failed: " + ex.Message));
    }
  }

  private void ChangeWingCallback(Transform wing)
  {
    this.initHadLoadFlag &= 128 /*0x80*/;
    if ((UnityEngine.Object) wing == (UnityEngine.Object) null || this.isDisposed || this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
      return;
    if ((UnityEngine.Object) this.wingEntityObj != (UnityEngine.Object) null)
    {
      this.wingEntityObj.OnRecycle();
      this.wingEntityObj = (CommonEntityObject) null;
    }
    try
    {
      this.wingEntityObj = wing.GetComponent<CommonEntityObject>();
      this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Wing, this.wingEntityObj.transform);
      this.AfterChangeCommonAcc(this.beUnit.wingFrameCommonAccessorySht, AccessoryType.Wing, true);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangeWingCallback failed: " + ex.Message));
    }
  }

  private void ChangePhantomCallback(Transform phantom)
  {
    this.initHadLoadFlag &= 64 /*0x40*/;
    if ((UnityEngine.Object) phantom == (UnityEngine.Object) null || this.isDisposed || this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
      return;
    if ((UnityEngine.Object) this.phantomEntityObj != (UnityEngine.Object) null)
    {
      this.phantomEntityObj.OnRecycle();
      this.phantomEntityObj = (CommonEntityObject) null;
    }
    try
    {
      this.phantomEntityObj = phantom.GetComponent<CommonEntityObject>();
      this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Phantom, this.phantomEntityObj.transform);
      this.AfterChangeCommonAcc(this.beUnit.phantomFrameCommonAccessorySht, AccessoryType.Phantom, true);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangePhantomCallback failed: " + ex.Message));
    }
  }

  private void ChangeSuspensionCallback(Transform suspension)
  {
    this.initHadLoadFlag &= 32 /*0x20*/;
    if ((UnityEngine.Object) suspension == (UnityEngine.Object) null || this.isDisposed || this.beUnit == null || !(bool) (UnityEngine.Object) this.characterObject)
      return;
    if ((UnityEngine.Object) this.suspensionEntityObj != (UnityEngine.Object) null)
    {
      this.suspensionEntityObj.OnRecycle();
      this.suspensionEntityObj = (CommonEntityObject) null;
    }
    try
    {
      this.suspensionEntityObj = suspension.GetComponent<CommonEntityObject>();
      FixedUpdateFollow componentInChildren = this.suspensionEntityObj.GetComponentInChildren<FixedUpdateFollow>();
      if ((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null)
        componentInChildren.isMirror = true;
      this.characterObject.skinRenderGroup.InitCommonAccSkinnedMeshRender(AccessoryType.Suspension, this.suspensionEntityObj.transform);
      this.AfterChangeCommonAcc(this.beUnit.suspensionFrameCommonAccessorySht, AccessoryType.Suspension, true);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangeSuspensionCallback failed: " + ex.Message));
    }
  }

  private void ChangeAccessoryCallBack(List<Transform> accessories)
  {
    if (LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) accessories))
      return;
    if (this.isDisposed)
      return;
    try
    {
      foreach (Transform accessory in accessories)
      {
        if ((bool) (UnityEngine.Object) accessory)
        {
          foreach (FixedUpdateFollow componentsInChild in accessory.GetComponentsInChildren<FixedUpdateFollow>())
          {
            if ((UnityEngine.Object) componentsInChild != (UnityEngine.Object) null && (bool) (UnityEngine.Object) this.characterObject.gameObject)
              componentsInChild.SetFollowData(this.characterObject.gameObject, FixedUpdateFollow.UpdateType.BodyIKUpdate, false);
          }
        }
      }
      this.characterObject.skinRenderGroup.InitAccessorySkinnedMeshRenderer(accessories);
      if (!((UnityEngine.Object) this.characterObject.compGetCapsulePos != (UnityEngine.Object) null) || this.characterObject.skinRenderGroup == null)
        return;
      this.characterObject.compGetCapsulePos.RefreshRenderers();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangeAccessoryCallBack failed: " + ex.Message));
    }
  }

  public void ResetFrameColor()
  {
    if (this.isDisposed)
      return;
    if (this.beUnit == null)
      return;
    try
    {
      if (this.beUnit.IsNetworkedPlayer())
      {
        this.ResetNetworkedFrameColor();
      }
      else
      {
        if (this.beUnit is TempCharacterUnit)
          return;
        int excelId = this.beUnit.ExcelID;
        int? mechaId = Singleton<TeamManager>.instance?.MechaID;
        int valueOrDefault = mechaId ?? default;
        if (excelId == valueOrDefault & mechaId.HasValue || !(bool) (UnityEngine.Object) this.GetModelSlot())
          return;
        (int frameSeqID, int suitID) frameColorData = this.GetFrameColorData();
        int frameSeqId = frameColorData.frameSeqID;
        FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameColorData.suitID);
        Singleton<CharacterManager>.instance.ChangeCharacterFrameColor(this.characterObject, this.beUnit.frameID, frameSeqId, shtByItemLinkId != null ? shtByItemLinkId.ID : 0);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"ResetFrameColor failed: {ex.Message} {ex.StackTrace}");
    }
  }

  public void ChangeCloak() => this.SetCloakPrefab();

  public void ChangeHelmet() => this.SetHelmetPrefab();

  public void ChangeTail() => this.SetTailPrefab();

  public void ChangeWing() => this.SetWingPrefab();

  public void ChangePhantom() => this.SetPhantomPrefab();

  public void ChangeCirclet() => this.SetCircletPrefab();

  public void ChangeAfterimage() => this.SetAfterimagePrefab();

  public void ChangeSuspension() => this.SetSuspensionPrefab();

  public void RmvHelmet()
  {
    if (!(bool) (UnityEngine.Object) this.helmetEntityObj)
      return;
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(this.beUnit.beObject.transform, 10, AccessoryType.Helmet);
    this.helmetEntityObj = (CommonEntityObject) null;
  }

  public void RmvTail()
  {
    if (!(bool) (UnityEngine.Object) this.tailEntityObj)
      return;
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(this.beUnit.beObject.transform, 9, AccessoryType.Tail);
    this.tailEntityObj = (CommonEntityObject) null;
  }

  public void RmvPhantom()
  {
    if (!(bool) (UnityEngine.Object) this.phantomEntityObj)
      return;
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(this.beUnit.beObject.transform, 14, AccessoryType.Phantom);
    this.phantomEntityObj = (CommonEntityObject) null;
  }

  public void RmvWing()
  {
    if (!(bool) (UnityEngine.Object) this.wingEntityObj)
      return;
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(this.beUnit.beObject.transform, 15, AccessoryType.Wing);
    this.wingEntityObj = (CommonEntityObject) null;
  }

  public void RmvCirclet()
  {
    if (!(bool) (UnityEngine.Object) this.circletEntityObj)
      return;
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(this.beUnit.beObject.transform, 11, AccessoryType.Circlet);
    this.circletEntityObj = (CommonEntityObject) null;
  }

  public void RmvAfterimage()
  {
    if (!(bool) (UnityEngine.Object) this.afterimgaeEntityObj)
      return;
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(this.beUnit.beObject.transform, 12, AccessoryType.Afterimage);
    this.afterimgaeEntityObj = (CommonEntityObject) null;
  }

  public void RmvSuspension()
  {
    if (!(bool) (UnityEngine.Object) this.suspensionEntityObj)
      return;
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(this.beUnit.beObject.transform, 13, AccessoryType.Suspension);
    this.suspensionEntityObj = (CommonEntityObject) null;
  }

  public void RmvCloak()
  {
    if ((bool) (UnityEngine.Object) this.cloakEntityObj)
    {
      Singleton<CharacterManager>.instance.RemoveCloak(this.beUnit.beObject.transform);
      this.cloakEntityObj = (CommonEntityObject) null;
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this.cloakObj)
        return;
      Singleton<CharacterManager>.instance.ReleaseCloakMat(this.cloakObj);
      this.cloakObj.gameObject.CustomActive(false);
    }
  }

  private void ChangeMatCallback(Material mat)
  {
    if (this.isDisposed)
      return;
    if (this.characterObject.skinRenderGroup == null)
      return;
    try
    {
      this.characterObject.skinRenderGroup.DynamicAddCommonAccMat(AccessoryType.Cloak, mat);
      this.ResetCloakColor();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ChangeCloakCallBack failed: " + ex.Message));
    }
  }

  public void BeforeChangeCommonAcc(
    FrameCommonAccessorySht oldAccSht,
    FrameCommonAccessorySht newAccSht = null)
  {
    if (oldAccSht == null || oldAccSht.CommonAccessoryBUFF <= 0)
      return;
    Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) this.beUnit, oldAccSht.CommonAccessoryBUFF);
  }

  private void AfterChangeCommonAcc(
    FrameCommonAccessorySht newAccSht,
    AccessoryType accType,
    bool resetColor)
  {
    if (newAccSht != null && newAccSht.CommonAccessoryBUFF > 0)
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this.beUnit, newAccSht.CommonAccessoryBUFF);
    if (resetColor)
      this.ResetCommonAccColor(accType);
    if (!(bool) (UnityEngine.Object) this.characterObject.compGetCapsulePos || this.characterObject.skinRenderGroup == null)
      return;
    this.characterObject.compGetCapsulePos.RefreshRenderers();
  }

  public void ResetCommonAccColor(AccessoryType accType)
  {
    if (this.isDisposed)
      return;
    if (this.beUnit == null)
      return;
    try
    {
      if (this.beUnit is TempCharacterUnit)
        return;
      int excelId = this.beUnit.ExcelID;
      int? mechaId = Singleton<TeamManager>.instance?.MechaID;
      int valueOrDefault = mechaId ?? default;
      if (excelId == valueOrDefault & mechaId.HasValue || !(bool) (UnityEngine.Object) this.GetModelSlot())
        return;
      (int frameSeqID, int suitID) frameColorData = this.GetFrameColorData();
      int frameSeqId = frameColorData.frameSeqID;
      FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameColorData.suitID);
      if (this.beUnit.IsNetworkedPlayer())
      {
        NetworkAccessoryData netWorkAccessory = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.beUnit).GetNetWorkAccessory(Singleton<CharacterManager>.instance.AccessoryType2CommonAccessoryType(accType));
        if (netWorkAccessory.AccessoryID == 0)
          return;
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccAreaColor(this.characterObject, accType, this.beUnit.frameID, 0, shtByItemLinkId != null ? shtByItemLinkId.ID : 0, netWorkAccessory.Colors, netWorkAccessory.ServantColors, netWorkAccessory.AccessoryID);
      }
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccAreaColor(this.characterObject, accType, this.beUnit.frameID, frameSeqId, shtByItemLinkId != null ? shtByItemLinkId.ID : 0);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ResetCloakColor failed: " + ex.Message));
    }
  }

  public void ResetCloakColor()
  {
    if (this.isDisposed)
      return;
    if (this.beUnit == null)
      return;
    try
    {
      if (this.beUnit is TempCharacterUnit)
        return;
      int excelId = this.beUnit.ExcelID;
      int? mechaId = Singleton<TeamManager>.instance?.MechaID;
      int valueOrDefault = mechaId ?? default;
      if (excelId == valueOrDefault & mechaId.HasValue || !(bool) (UnityEngine.Object) this.GetModelSlot())
        return;
      (int frameSeqID, int suitID) frameColorData = this.GetFrameColorData();
      int frameSeqId = frameColorData.frameSeqID;
      FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameColorData.suitID);
      if (this.beUnit.IsNetworkedPlayer())
      {
        NetworkAccessoryData netWorkAccessory = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.beUnit).GetNetWorkAccessory(CommonAccessoryType.Cloak);
        if (netWorkAccessory.AccessoryID == 0)
          return;
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccAreaColor(this.characterObject, AccessoryType.Cloak, this.beUnit.frameID, 0, shtByItemLinkId != null ? shtByItemLinkId.ID : 0, netWorkAccessory.Colors, netWorkAccessory.ServantColors, netWorkAccessory.AccessoryID);
      }
      else
        Singleton<CharacterManager>.instance.ChangeCharacterCommonAccAreaColor(this.characterObject, AccessoryType.Cloak, this.beUnit.frameID, frameSeqId, shtByItemLinkId != null ? shtByItemLinkId.ID : 0);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ResetCloakColor failed: " + ex.Message));
    }
  }

  private void ResetNetworkedFrameColor()
  {
    try
    {
      if (!(bool) (UnityEngine.Object) this.GetModelSlot())
        return;
      (int frameSeqID, int suitID) frameColorData = this.GetFrameColorData();
      int frameSeqId = frameColorData.frameSeqID;
      FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameColorData.suitID);
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance?.GetCharaItemDataByCharacter((BeUnit) this.beUnit);
      Dictionary<int, string> dictionary1;
      if (itemDataByCharacter == null)
      {
        dictionary1 = (Dictionary<int, string>) null;
      }
      else
      {
        Dictionary<int, string> networkedColors = itemDataByCharacter.NetworkedColors;
        dictionary1 = networkedColors != null ? networkedColors.CreateDeepCopy<Dictionary<int, string>>() : (Dictionary<int, string>) null;
      }
      Dictionary<int, string> netColorData = dictionary1;
      Dictionary<int, int> dictionary2;
      if (itemDataByCharacter == null)
      {
        dictionary2 = (Dictionary<int, int>) null;
      }
      else
      {
        Dictionary<int, int> networkedServantColors = itemDataByCharacter.NetworkedServantColors;
        dictionary2 = networkedServantColors != null ? networkedServantColors.CreateDeepCopy<Dictionary<int, int>>() : (Dictionary<int, int>) null;
      }
      Dictionary<int, int> netAdvanceColorData = dictionary2;
      Singleton<CharacterManager>.instance.ChangeCharacterFrameColor(this.characterObject, this.beUnit.frameID, frameSeqId, shtByItemLinkId != null ? shtByItemLinkId.ID : 0, netColorData, netAdvanceColorData);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ResetNetworkedFrameColor failed: " + ex.Message));
    }
  }

  private Transform GetModelSlot() => this.characterObject.transform.FindChildByName("ModelSlot");

  private (int frameSeqID, int suitID) GetFrameColorData()
  {
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance?.GetCharaItemDataByCharacter((BeUnit) this.beUnit);
    return (itemDataByCharacter != null ? itemDataByCharacter.SeqID : 0, itemDataByCharacter != null ? itemDataByCharacter.CurrentSkin : this.beUnit?.frameSht?.DefaultSuit ?? default);
  }

  public void Dispose()
  {
    if (this.isDisposed)
      return;
    this.isDisposed = true;
    try
    {
      this.RmvCloak();
      this.RmvHelmet();
      this.RmvTail();
      this.RmvCirclet();
      this.RmvAfterimage();
      this.RmvSuspension();
      this.RmvWing();
      this.RmvPhantom();
      this.CleanupAccessoryData();
      this.accessoryDataList = (List<CommonEntityData>) null;
      this.accessoryBuffIdList = (List<int>) null;
      this.characterObject = (CharacterObject) null;
      this.beUnit = (CharacterUnit) null;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("Dispose failed: " + ex.Message));
    }
  }
}
