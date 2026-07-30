// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.TownMultiplayerLodManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class TownMultiplayerLodManager
{
  private int maxShowChar = 12;
  public List<TownOptUnit> townOptUnits = new List<TownOptUnit>(5);
  private UnityEngine.Plane[] frustumPlanes;
  private Camera cam;
  private bool inited;
  private bool _isEnabled = true;
  private bool _isPc;
  private DevicePerformanceLevel _level;
  private int _raySelectUID;
  private UnityEngine.ShadowResolution _ShadowResolution;
  private TownOptUnitSetQualityChan _chan = new TownOptUnitSetQualityChan();

  public bool ShouldKeepHighQuality => this.townOptUnits.Count < 4;

  public bool ShouldKeepMidQuality => !this.ShouldKeepHighQuality && this.townOptUnits.Count < 8;

  public TownMultiplayerLodManager()
  {
    switch (Application.platform)
    {
      case RuntimePlatform.OSXPlayer:
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
      case RuntimePlatform.LinuxPlayer:
        this._isPc = true;
        break;
      default:
        this._isPc = false;
        break;
    }
    this._level = DevicePerformanceUtil.GetDevicePerformanceLevel();
  }

  public void RegisterObj(PlayerUnit unit)
  {
    this.townOptUnits.Add(new TownOptUnit(unit, (BeObject) unit.beObject));
  }

  public void UnRegisterObj(PlayerUnit unit)
  {
    this.townOptUnits.RemoveAll((Predicate<TownOptUnit>) (x => x.unit.NetworkedId == unit.NetworkedId));
  }

  private List<List<TownOptUnit>> GroupInactiveUnits() => (List<List<TownOptUnit>>) null;

  private void KeepMedQuality()
  {
    foreach (TownOptUnit townOptUnit in this.townOptUnits)
      townOptUnit.SetQuality(QualityLevel.Mid, this._chan);
  }

  private void KeepHighQuality()
  {
    this.CharacterOutlineEnable(true);
    foreach (TownOptUnit townOptUnit in this.townOptUnits)
      townOptUnit.SetQuality(QualityLevel.High, this._chan);
  }

  private void CharacterOutlineEnable(bool enable)
  {
    if (this._isPc)
    {
      if (this._level != DevicePerformanceLevel.Low)
        return;
    }
    else if (this._level == DevicePerformanceLevel.High)
      return;
    if (this._isEnabled == enable)
      return;
    this._isEnabled = enable;
    Singleton<URPRenderManager>.GetInstance().CharacterOutlineEnable(this._isEnabled);
    if (this._ShadowResolution == UnityEngine.ShadowResolution.Low)
      this._ShadowResolution = QualitySettings.shadowResolution;
    if (this._ShadowResolution == UnityEngine.ShadowResolution.Low)
      return;
    ShadowQualityType shadowQualityType = ShadowQualityType.Low;
    if (this._isEnabled)
    {
      switch (this._ShadowResolution)
      {
        case UnityEngine.ShadowResolution.Medium:
          shadowQualityType = ShadowQualityType.Middle;
          break;
        case UnityEngine.ShadowResolution.High:
          shadowQualityType = ShadowQualityType.High;
          break;
        case UnityEngine.ShadowResolution.VeryHigh:
          shadowQualityType = ShadowQualityType.VeryHigh;
          break;
      }
    }
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.ShadowQuality, (object) shadowQualityType);
  }

  private void Foo()
  {
    if (this.ShouldKeepHighQuality)
    {
      this.KeepHighQuality();
    }
    else
    {
      this.CharacterOutlineEnable(false);
      if (this.ShouldKeepMidQuality)
      {
        this.KeepMedQuality();
      }
      else
      {
        SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
        if (characterObj.IsNull() || characterObj.transform.IsNull() || this.cam.IsNull())
          return;
        Vector3 position1 = characterObj.transform.position;
        List<TownOptUnit> townOptUnits = this.townOptUnits;
        for (int index = 0; index < townOptUnits.Count; ++index)
        {
          TownOptUnit townOptUnit = townOptUnits[index];
          townOptUnit.factor = 0;
          if (!townOptUnit.isInCamView)
            townOptUnit.factor -= 9999;
          if (!townOptUnit._beObject.IsNull() && !townOptUnit._beObject.transform.IsNull())
          {
            Vector3 position2 = townOptUnit._beObject.transform.position;
            townOptUnit.Distance = Vector3.Distance(position2, position1);
            if (townOptUnit.factor >= -1000)
            {
              if (!townOptUnit.isActive)
                townOptUnit.factor -= 5;
              if ((double) Vector3.Angle(this.cam.transform.forward, position2 - position1) < 60.0)
                townOptUnit.factor += 50;
            }
          }
        }
        townOptUnits.Sort((Comparison<TownOptUnit>) ((a, b) =>
        {
          if (a.factor != b.factor)
            return b.factor.CompareTo(a.factor);
          return Mathf.Approximately(a.Distance, b.Distance) ? a.unit.NetworkedId.CompareTo(b.unit.NetworkedId) : a.Distance.CompareTo(b.Distance);
        }));
        for (int index = 0; index < townOptUnits.Count; ++index)
        {
          if (index < this.maxShowChar && townOptUnits[index].factor > -1000)
            townOptUnits[index].SetQuality(QualityLevel.Mid, this._chan);
          else
            townOptUnits[index].SetQuality(QualityLevel.Low, this._chan);
        }
      }
    }
  }

  public void SetPlayerShouldDoLocoMove(PlayerUnit u)
  {
    if (this.ShouldKeepHighQuality || this.ShouldKeepMidQuality)
      return;
    TownOptUnit townOptUnit = this.townOptUnits.Find((Predicate<TownOptUnit>) (x => x.unit.NetworkedId == u.NetworkedId));
    if (townOptUnit == null)
      return;
    townOptUnit.SetQuality(QualityLevel.Mid, this._chan);
    townOptUnit.ShouldDoLocoMove();
  }

  public void Update()
  {
    if (!this.inited)
    {
      this.cam = Camera.main;
      if (!((UnityEngine.Object) this.cam != (UnityEngine.Object) null))
        return;
      this.inited = true;
    }
    else
    {
      foreach (TownOptUnit townOptUnit in this.townOptUnits)
        townOptUnit.Update();
      this.Foo();
      this._chan.Take()?.OnChangeQuality();
    }
  }

  private void SetRayPlayerInfo()
  {
  }

  public void OnDestroy()
  {
    this.townOptUnits?.Clear();
    this._raySelectUID = 0;
    if (this._isEnabled)
      return;
    this.CharacterOutlineEnable(true);
  }
}
