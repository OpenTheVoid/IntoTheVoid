// Decompiled with JetBrains decompiler
// Type: OpenWindowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Decorate;
using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class OpenWindowComponent : EntityComponentBase
{
  public string m_WindowName;
  public SharedPBool withData;
  public IOpenWindowData[] dataDictionary;

  public override void OnAwake(int uid)
  {
    this.withData?.SafeSetReferenceID(uid);
    IOpenWindowData[] dataDictionary = this.dataDictionary;
    if (dataDictionary == null)
      return;
    dataDictionary.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    OpenWindowComponent openWindowComponent = ReferencePool.Acquire<OpenWindowComponent>();
    openWindowComponent.m_WindowName = this.m_WindowName;
    openWindowComponent.withData = this.withData?.Copy();
    IOpenWindowData[] dataDictionary = this.dataDictionary;
    openWindowComponent.dataDictionary = dataDictionary != null ? dataDictionary.Copy() : (IOpenWindowData[]) null;
    return (IComponent) openWindowComponent;
  }

  public override void Clear()
  {
    SharedPBool withData = this.withData;
    if (withData != null)
      ((IReference) withData).Release();
    IOpenWindowData[] dataDictionary = this.dataDictionary;
    if (dataDictionary == null)
      return;
    dataDictionary.Release();
  }

  public override bool OnEnter()
  {
    if (string.IsNullOrEmpty(this.m_WindowName))
      return false;
    int winID;
    if (!LuaWindowConfig.GetWindowIDByName(this.m_WindowName, out winID))
    {
      LogManager.LogError("dont find window id by name=" + this.m_WindowName);
      return false;
    }
    if (winID == LuaWindowConfig.GuildRepairWindow || winID == LuaWindowConfig.GuildUpgradeWindow)
    {
      InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
      if (linkInteractiveUnit == null)
        return false;
      Singleton<GuildSceneManager>.instance.SelGuildRoomID = linkInteractiveUnit.InteractionLevelSht.LinkGuildRoom;
    }
    else if (winID == LuaWindowConfig.ProductionListWindow)
    {
      InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
      if (linkInteractiveUnit == null)
        return false;
      Singleton<DecorateManager>.instance.SetSelectUnit(linkInteractiveUnit);
    }
    else if (winID == LuaWindowConfig.GuildFurBuildWindow)
    {
      InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
      if (linkInteractiveUnit == null)
        return false;
      Singleton<DecorateManager>.instance.SelGuildInteractive = linkInteractiveUnit;
    }
    if (this.withData != null && this.withData.Value)
    {
      Dictionary<string, int> dataDictionary = this.GetDataDictionary();
      GlobalEvent.DispatchEvent("OpenUIWithData", (object) winID, (object) dataDictionary);
    }
    else if (winID == LuaWindowConfig.RewardChestWindow)
    {
      BeUnit beUnit = this.GetBeUnit(20000105);
      if (beUnit != null && (bool) (UnityEngine.Object) beUnit.beObject)
        Singleton<AudioManager>.instance.PlayVoice("Stop_interactable", beUnit.beObject.gameObject, fromStop: true);
      ValueTuple<float> valueTuple = new ValueTuple<float>((1f));
      GlobalEvent.DispatchEvent("LuaOpenWindow", (object) winID, (object) valueTuple);
    }
    else
      GameEntry.Lua.OpenUIWindow(winID);
    return true;
  }

  public override bool OnExit() => true;

  private BeUnit GetBeUnit(int unitID)
  {
    return unitID == 0 ? (BeUnit) null : (BeUnit) Singleton<InteractiveManager>.instance.GetUnitByExcelID(unitID);
  }

  private Dictionary<string, int> GetDataDictionary()
  {
    Dictionary<string, int> dataDictionary = new Dictionary<string, int>();
    if (this.dataDictionary == null || this.dataDictionary.Length == 0)
      return dataDictionary;
    foreach (IOpenWindowData data in this.dataDictionary)
    {
      if (data is WindowData windowData)
        dataDictionary.TryAdd(windowData.dataKey.Value, windowData.dataValue.Value);
    }
    return dataDictionary;
  }
}
