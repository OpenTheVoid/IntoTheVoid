// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.HitCross
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class HitCross
{
  private WeaponSht m_WeaponSht;
  private Transform m_HitCross;
  private Dictionary<int, CommonEntityData> m_HitEntityDic;
  private Dictionary<int, Animation> m_MakerAnimDic;
  private CoroutineHandle hitAnimTimer;
  private int isRightRotate = 1;
  private int m_PendingExcelID;
  private int m_PendingPriority;
  private bool m_IsDirty;
  private int oldExcelID;

  public void Init(Transform transform)
  {
    this.m_HitCross = transform;
    this.m_HitEntityDic = new Dictionary<int, CommonEntityData>();
    this.m_MakerAnimDic = new Dictionary<int, Animation>();
    GameGlobalManager.s_OnApplicationLateUpdate += new Action<float>(this.OnLateUpdate);
  }

  public void UnInit()
  {
    GameGlobalManager.s_OnApplicationLateUpdate -= new Action<float>(this.OnLateUpdate);
    foreach (KeyValuePair<int, CommonEntityData> keyValuePair in this.m_HitEntityDic)
      EntityExtension.HideEntityWithLoading(keyValuePair.Value.Id);
    this.m_HitEntityDic?.Clear();
    this.m_HitEntityDic = (Dictionary<int, CommonEntityData>) null;
    this.m_MakerAnimDic?.Clear();
    this.m_MakerAnimDic = (Dictionary<int, Animation>) null;
    Timing.KillCoroutines(this.hitAnimTimer);
  }

  public void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>("OnEnemyHitByCharacter", new Action<DamageProcessInfo>(this.OnEnemyHitByCharacter));
  }

  public void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>("OnEnemyHitByCharacter", new Action<DamageProcessInfo>(this.OnEnemyHitByCharacter));
  }

  public void ReplaceData(CharacterUnit characterUnit)
  {
    this.m_WeaponSht = characterUnit.weaponSht;
  }

  private void OnEnemyHitByCharacter(DamageProcessInfo damageProcessInfo)
  {
    BeUnit receiver = damageProcessInfo.Receiver;
    if (receiver == null)
      return;
    bool flag = (double) receiver.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false) <= 0.0;
    int num1 = this.m_WeaponSht.HitMarker;
    int num2 = 1;
    if (damageProcessInfo.hitWeakness & flag)
    {
      num1 = this.m_WeaponSht.HitMarkerWeakKill;
      num2 = 4;
    }
    else if (damageProcessInfo.hitWeakness)
    {
      num1 = this.m_WeaponSht.HitMarkerWeak;
      num2 = 3;
    }
    else if (flag)
    {
      num1 = this.m_WeaponSht.HitMarkerKill;
      num2 = 2;
    }
    if (num2 < this.m_PendingPriority)
      return;
    this.m_PendingExcelID = num1;
    this.m_PendingPriority = num2;
    this.m_IsDirty = true;
  }

  private void OnLateUpdate(float deltaTime)
  {
    if (!this.m_IsDirty)
      return;
    this.ShowHitMarker(this.m_PendingExcelID);
    this.m_IsDirty = false;
    this.m_PendingPriority = 0;
  }

  private void ShowHitMarker(int excelID)
  {
    Timing.KillCoroutines(this.hitAnimTimer);
    CommonEntityData commonEntityData1;
    if (this.m_HitEntityDic.TryGetValue(this.oldExcelID, out commonEntityData1) && (UnityEngine.Object) commonEntityData1?.BeObject != (UnityEngine.Object) null)
      commonEntityData1.BeObject.gameObject.UICustomActive(false);
    this.oldExcelID = excelID;
    CommonEntityData commonEntityData2;
    if (this.m_HitEntityDic.TryGetValue(excelID, out commonEntityData2))
    {
      if (!((UnityEngine.Object) commonEntityData2?.BeObject != (UnityEngine.Object) null))
        return;
      this.SetHitObj(excelID, commonEntityData2.BeObject.gameObject);
    }
    else
    {
      string path = "";
      if (!ResourceSheetMananger.GetPath(excelID, ref path))
        return;
      CommonEntityData commonEntityData3 = EntityExtension.ShowCommonEntity(path, (TPSFramework.CreateBeObjectSuccessCallback) (hitObj =>
      {
        hitObj.transform.SetParent(this.m_HitCross, true);
        hitObj.transform.localPosition = Vector3.zero;
        hitObj.transform.localScale = Vector3.one;
        hitObj.gameObject.UICustomActive(false);
        this.SaveMakerTime(excelID, hitObj.gameObject);
        this.SetHitObj(excelID, hitObj.gameObject);
      }));
      this.m_HitEntityDic.Add(excelID, commonEntityData3);
    }
  }

  private void SaveMakerTime(int excelID, GameObject obj)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      return;
    Animation component = obj.GetComponent<Animation>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    this.m_MakerAnimDic[excelID] = component;
  }

  private void SetHitObj(int excelID, GameObject obj)
  {
    Animation animation;
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null || !this.m_MakerAnimDic.TryGetValue(excelID, out animation))
      return;
    obj.transform.localEulerAngles = new Vector3(0.0f, 0.0f, (float) this.isRightRotate * UnityEngine.Random.Range(4f, 7f));
    this.isRightRotate *= -1;
    obj.gameObject.UICustomActive(true);
    animation.Rewind();
    animation.Play();
    this.hitAnimTimer = Timing.CallDelayed(animation.clip.length, (Action) (() =>
    {
      if (!((UnityEngine.Object) obj != (UnityEngine.Object) null))
        return;
      obj.gameObject.UICustomActive(false);
    }));
  }
}
