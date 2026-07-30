// Decompiled with JetBrains decompiler
// Type: SkillUIBuffConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
[Serializable]
public class SkillUIBuffConfig
{
  [SerializeField]
  private BuffBtnData[] btnAniConfig;
  private static Dictionary<int, BtnBuffUIType> typeDict = new Dictionary<int, BtnBuffUIType>();

  public bool Valid
  {
    get
    {
      BuffBtnData[] btnAniConfig = this.btnAniConfig;
      return btnAniConfig != null && btnAniConfig.Length != 0;
    }
  }

  static SkillUIBuffConfig()
  {
    int[] uiEnergyFx = GameConfigUtilities.UiEnergyFx;
    int[] uiShootFx = GameConfigUtilities.UiShootFx;
    int[] uiDashFx = GameConfigUtilities.UiDashFx;
    if (uiEnergyFx.Length != 0)
      LinqExtensions.ForEach<int>((IEnumerable<int>) uiEnergyFx, (Action<int>) (x => SkillUIBuffConfig.typeDict[x] = BtnBuffUIType.EnergyBuff));
    if (uiShootFx.Length != 0)
      LinqExtensions.ForEach<int>((IEnumerable<int>) uiShootFx, (Action<int>) (x => SkillUIBuffConfig.typeDict[x] = BtnBuffUIType.ShootBuff));
    if (uiDashFx.Length == 0)
      return;
    LinqExtensions.ForEach<int>((IEnumerable<int>) uiDashFx, (Action<int>) (x => SkillUIBuffConfig.typeDict[x] = BtnBuffUIType.DashBuff));
  }

  public void Play(BtnBuffUIType btnState)
  {
    if (LinqExtensions.IsNullOrEmpty<BuffBtnData>((IList<BuffBtnData>) this.btnAniConfig) || Array.Find<BuffBtnData>(this.btnAniConfig, (Predicate<BuffBtnData>) (x => x.btnState == btnState)) == null)
      return;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
    {
      BuffBtnData buffBtnData = this.btnAniConfig[index];
      if ((buffBtnData != null ? (buffBtnData.btnState == btnState ? 1 : 0) : 0) != 0)
        this.btnAniConfig[index].Play();
      else
        this.btnAniConfig[index].Stop();
    }
  }

  public void StopAll()
  {
    if (LinqExtensions.IsNullOrEmpty<BuffBtnData>((IList<BuffBtnData>) this.btnAniConfig))
      return;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
      this.btnAniConfig[index]?.Stop();
  }

  public void StartListenerBuffEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>("AfterAddBuff", new Action<BuffUnit>(this.AddBuffEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>("OnRemoveBuff", new Action<BuffUnit>(this.RmvBuffEvent));
  }

  private void AddBuffEvent(BuffUnit buffUnit)
  {
    BtnBuffUIType btnBuffUiType;
    if (LinqExtensions.IsNullOrEmpty<BuffBtnData>((IList<BuffBtnData>) this.btnAniConfig) || Singleton<CharacterManager>.instance.Character != buffUnit.Target || !SkillUIBuffConfig.typeDict.TryGetValue(buffUnit.ExcelID, out btnBuffUiType))
      return;
    bool flag = false;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
    {
      if (this.btnAniConfig[index].btnState == btnBuffUiType)
      {
        flag = true;
        break;
      }
    }
    if (!flag)
      return;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
    {
      BuffBtnData buffBtnData = this.btnAniConfig[index];
      if ((buffBtnData != null ? (buffBtnData.btnState == btnBuffUiType ? 1 : 0) : 0) != 0)
        this.btnAniConfig[index].Play();
      else
        this.btnAniConfig[index].Stop();
    }
  }

  private void RmvBuffEvent(BuffUnit buffUnit)
  {
    BtnBuffUIType btnBuffUiType;
    if (LinqExtensions.IsNullOrEmpty<BuffBtnData>((IList<BuffBtnData>) this.btnAniConfig) || Singleton<CharacterManager>.instance.Character != buffUnit.Target || !SkillUIBuffConfig.typeDict.TryGetValue(buffUnit.ExcelID, out btnBuffUiType))
      return;
    bool flag = false;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
    {
      if (this.btnAniConfig[index].btnState == btnBuffUiType)
      {
        flag = true;
        break;
      }
    }
    if (!flag)
      return;
    for (int index = 0; index < this.btnAniConfig.Length; ++index)
    {
      BuffBtnData buffBtnData = this.btnAniConfig[index];
      if ((buffBtnData != null ? (buffBtnData.btnState == btnBuffUiType ? 1 : 0) : 0) != 0)
        this.btnAniConfig[index].Stop();
    }
  }

  public void OnDestroyComponent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>("AfterAddBuff", new Action<BuffUnit>(this.AddBuffEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>("OnRemoveBuff", new Action<BuffUnit>(this.RmvBuffEvent));
  }
}
