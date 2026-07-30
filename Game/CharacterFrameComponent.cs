// Decompiled with JetBrains decompiler
// Type: CharacterFrameComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using XLua;

#nullable disable
[Serializable]
public class CharacterFrameComponent : MonoBehaviour
{
  public int frameID;
  public int frameSeqID;
  public int frameSuitID;
  private Dictionary<AccessoryType, int> commonAccDict;
  private CharacterAccessoryMatCtrl characterAccessoryMatCtrl;
  private CharacterFrameCacheData frameCacheData;
  private bool isEventListenerActive;
  private Transform _cloakTransform;

  public bool init { get; set; }

  public bool useExcelColor { get; set; }

  private Transform cloakTransform
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this._cloakTransform && (bool) (UnityEngine.Object) this.transform.Find("ModelSlot"))
        this._cloakTransform = this.transform.Find("Cloak");
      return this._cloakTransform;
    }
  }

  public void Init()
  {
    this.init = true;
    this.frameCacheData = new CharacterFrameCacheData(this);
    Renderer[] componentsInChildren = this.GetComponentsInChildren<Renderer>(true);
    if (LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) componentsInChildren))
      return;
    for (int index = 0; index < componentsInChildren.Length; ++index)
      this.AddRenderer(componentsInChildren[index], CharacterFrameComponent.MatCacheType.Static);
  }

  private void OnEnable()
  {
    this.frameCacheData.CheckDataDirty();
    this.RegisterEventListeners();
    this.RefreshColorDataIfDirty();
    this.UpdateRenderingLayerMaskIfDirty();
  }

  private void OnDisable() => this.UnregisterEventListeners();

  private void RegisterEventListeners()
  {
    if (this.isEventListenerActive)
      return;
    this.RegisterFrameEvents();
    this.isEventListenerActive = true;
  }

  private void RegisterFrameEvents()
  {
    GlobalEvent.AddEvent("ChangeFrameColor", new EventHandle(this.ChangeCharacterFrameColor));
    Opsive.Shared.Events.EventHandler.RegisterEvent<AccessoryType, int, int, FrameColorData[]>((object) this.transform.parent.gameObject, "ChangeFrameColor", new Action<AccessoryType, int, int, FrameColorData[]>(this.ChangeCharacterFrameColor));
    Opsive.Shared.Events.EventHandler.RegisterEvent<AccessoryType, int, int, int>((object) this.transform.parent.gameObject, "RmvFrameAdvanceColor", new Action<AccessoryType, int, int, int>(this.RmvFrameAreaAdvance));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<AccessoryType, int, int, int, int>((object) this.transform.parent.gameObject, "ChangeFrameAdvanceColor", (ChangeAdvanceColorProperty));
  }

  private void UnregisterEventListeners()
  {
    if (!this.isEventListenerActive)
      return;
    this.UnregisterFrameEvents();
    this.isEventListenerActive = false;
  }

  private void UnregisterFrameEvents()
  {
    GlobalEvent.RemoveEvent("ChangeFrameColor", new EventHandle(this.ChangeCharacterFrameColor));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AccessoryType, int, int, FrameColorData[]>((object) this.transform.parent.gameObject, "ChangeFrameColor", new Action<AccessoryType, int, int, FrameColorData[]>(this.ChangeCharacterFrameColor));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AccessoryType, int, int, int, int>((object) this.transform.parent.gameObject, "ChangeFrameAdvanceColor", (ChangeAdvanceColorProperty));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AccessoryType, int, int, int>((object) this.transform.parent.gameObject, "RmvFrameAdvanceColor", new Action<AccessoryType, int, int, int>(this.RmvFrameAreaAdvance));
  }

  private void OnDestroy()
  {
    this.characterAccessoryMatCtrl?.Dispose();
    this.characterAccessoryMatCtrl = (CharacterAccessoryMatCtrl) null;
    if ((UnityEngine.Object) this.cloakTransform != (UnityEngine.Object) null)
      Singleton<CharacterManager>.instance.ReleaseCloakMat(this.cloakTransform);
    this.frameCacheData.ClearCache();
    this.UnregisterEventListeners();
  }

  private void ProcessColorData(
    AccessoryType accessoryType,
    int suitID,
    int seqID,
    FrameColorData[] colorDataList)
  {
    int frameItemID = 0;
    if (seqID > 0)
    {
      frameItemID = GameEntry.Lua.GetItemIDBySeqID(seqID, ItemType.Frame);
      if (frameItemID <= 0)
      {
        LogManager.LogError($"cant find item id seqID={seqID}");
        return;
      }
    }
    for (int index = 0; index < colorDataList.Length; ++index)
    {
      FrameColorData colorData = colorDataList[index];
      if (colorData.greatColor > 0)
      {
        this.ChangeAdvanceColorProperty(accessoryType, suitID, seqID, colorData.partIndex, colorData.greatColor);
      }
      else
      {
        this.RmvFrameAreaAdvance(accessoryType, suitID, seqID, colorData.partIndex);
        this.ChangeMatColorProperty(accessoryType, suitID, frameItemID, colorData.partIndex, colorData.color);
      }
    }
    if (accessoryType != AccessoryType.Frame)
      return;
    this.UpdateRenderingLayerMask();
  }

  private void ChangeCharacterFrameColor(
    AccessoryType accessoryType,
    int suitID,
    int seqID,
    FrameColorData[] colorDataList)
  {
    this.ProcessColorData(accessoryType, suitID, seqID, colorDataList);
  }

  private void RefreshColorDataIfDirty()
  {
    if (!this.frameCacheData.isColorDataDirty)
      return;
    if (this.useExcelColor)
    {
      this.ChangeFrame2ExcelDefault();
    }
    else
    {
      this.Change2OriginalFrameColor();
      this.Change2OriginalCloakColor();
      this.Change2OriginalHelmetColor();
      this.Change2OriginalTailColor();
      this.Change2OriginalSuspensionColor();
      this.Change2OriginalPhantomColor();
      this.Change2OriginalWingColor();
      this.Change2OriginalCircleColor();
    }
    this.frameCacheData.isColorDataDirty = false;
  }

  private void UpdateRenderingLayerMaskIfDirty()
  {
    if (!this.frameCacheData.isRenderingLayerDirty)
      return;
    this.UpdateRenderingLayerMask();
    this.frameCacheData.isRenderingLayerDirty = false;
  }

  public void UpdateRenderingLayerMask()
  {
    Renderer[] componentsInChildren = this.GetComponentsInChildren<Renderer>();
    if (componentsInChildren == null)
      return;
    foreach (Renderer renderer in componentsInChildren)
    {
      string name = renderer.name;
      if (!(name == "Weapon"))
      {
        if (name.Contains("Hair1") || name.Contains("liuhai"))
          renderer.renderingLayerMask = 2U;
        if (name.Contains("Head"))
          renderer.renderingLayerMask = 4U;
      }
    }
  }

  private void ProcessColorDataWithAdvance(
    AccessoryType accType,
    int seqID,
    int suitID,
    LuaTable tableData)
  {
    int itemID = GameEntry.Lua.GetItemIDBySeqID(seqID, ItemType.Frame);
    if (itemID <= 0)
      LogManager.LogError($"cant find item id seqID={seqID}");
    else if (tableData == null || tableData.Length <= 0)
    {
      LogManager.LogError("ChangeFrameColor colorData is null");
    }
    else
    {
      tableData.ForEach<int, FrameColorData>((Action<int, FrameColorData>) ((k, v) =>
      {
        if (v.greatColor > 0)
        {
          this.ChangeAdvanceColorProperty(accType, suitID, seqID, v.partIndex, v.greatColor);
        }
        else
        {
          this.RmvFrameAreaAdvance(accType, suitID, seqID, v.partIndex);
          this.ChangeMatColorProperty(accType, suitID, itemID, v.partIndex, v.color);
        }
      }));
      if (accType != AccessoryType.Frame)
        return;
      this.UpdateRenderingLayerMask();
    }
  }

  private void ChangeCharacterFrameColor(params object[] objs)
  {
    AccessoryType accType = (AccessoryType) objs[0];
    int int32_1 = Convert.ToInt32(objs[1]);
    int int32_2 = Convert.ToInt32(objs[2]);
    LuaTable tableData = objs[3] as LuaTable;
    this.ProcessColorDataWithAdvance(accType, int32_2, int32_1, tableData);
  }

  private bool ValidateFrameData(
    int frameItemID,
    int suitID,
    out FrameSht frameSht,
    out FrameSuitSht frameSuitSht)
  {
    frameSuitSht = (FrameSuitSht) null;
    frameSht = (FrameSht) null;
    if (frameItemID > 0)
    {
      frameSht = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameItemID);
      if (frameSht == null)
      {
        LogManager.LogError($"[角色颜色更换] cant find frameSht itemID={frameItemID}");
        frameSuitSht = (FrameSuitSht) null;
        return false;
      }
      if (frameSht.ID != this.frameID)
      {
        frameSuitSht = (FrameSuitSht) null;
        return false;
      }
    }
    if (this.frameSuitID != suitID)
    {
      frameSuitSht = (FrameSuitSht) null;
      return false;
    }
    frameSuitSht = Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(suitID);
    if (frameSuitSht != null)
      return true;
    LogManager.LogError($"cant find frameSuitSht itemID={frameItemID},frameID={frameSht?.ID},suitID = {suitID}");
    return false;
  }

  private void ChangeMatColorProperty(
    AccessoryType accessoryType,
    int suitID,
    int frameItemID,
    int areaID,
    Color targetColor)
  {
    string propertyName;
    if (!this.ValidateFrameData(frameItemID, suitID, out FrameSht _, out FrameSuitSht _) || !Singleton<CharacterFrameColorMgr>.instance.Area2Property(areaID, out propertyName))
      return;
    this.characterAccessoryMatCtrl?.ForEach(accessoryType, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x.ChangeMatColor(propertyName, targetColor)));
  }

  private void ChangeAdvanceColorProperty(
    AccessoryType accessoryType,
    int suitID,
    int seqID,
    int areaID,
    int itemID)
  {
    if (itemID <= 0)
      return;
    int frameItemID = 0;
    if (seqID > 0)
    {
      frameItemID = GameEntry.Lua.GetItemIDBySeqID(seqID, ItemType.Frame);
      if (frameItemID <= 0)
      {
        LogManager.LogError($"cant find item id seqID={seqID}");
        return;
      }
    }
    if (!this.ValidateFrameData(frameItemID, suitID, out FrameSht _, out FrameSuitSht _))
      return;
    ColorPartConfig config = CharacterFrameColorMgr.GetAdvanceColorPartConfig(itemID);
    if (config == null)
      return;
    this.characterAccessoryMatCtrl?.ForEach(accessoryType, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeAdvanceMatColor(areaID, config.channelIntensity, config.channelSubIntensity, config.channelBlend, config.colorNormal, config.midColorOffset, config.colorA, config.colorB, config.colorC)));
  }

  private void RmvFrameAreaAdvance(AccessoryType accessoryType, int suitID, int seqID, int areaID)
  {
    int frameItemID = 0;
    if (seqID > 0)
    {
      frameItemID = GameEntry.Lua.GetItemIDBySeqID(seqID, ItemType.Frame);
      if (frameItemID <= 0)
      {
        LogManager.LogError($"cant find item id seqID={seqID}");
        return;
      }
    }
    if (!this.ValidateFrameData(frameItemID, suitID, out FrameSht _, out FrameSuitSht _))
      return;
    this.characterAccessoryMatCtrl?.ForEach(accessoryType, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.SetAdvanceInvalid(areaID)));
  }

  private void ChangeCharacterCloakMatProperty(
    int frameItemID,
    int suitID,
    int areaID,
    Color targetColor)
  {
    string propertyName;
    if (!this.ValidateFrameData(frameItemID, suitID, out FrameSht _, out FrameSuitSht _) || !Singleton<CharacterFrameColorMgr>.instance.Area2Property(areaID, out propertyName))
      return;
    this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Cloak, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x.ChangeMatColor(propertyName, targetColor)));
  }

  private void RmvCloakAreaAdvance(int suitID, int seqID, int areaID)
  {
    int itemIdBySeqId = GameEntry.Lua.GetItemIDBySeqID(seqID, ItemType.Frame);
    if (itemIdBySeqId <= 0)
    {
      LogManager.LogError($"cant find item id seqID={seqID}");
    }
    else
    {
      if (!this.ValidateFrameData(itemIdBySeqId, suitID, out FrameSht _, out FrameSuitSht _))
        return;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Cloak, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.SetAdvanceInvalid(areaID)));
    }
  }

  private void Change2OriginalFrameColor()
  {
    Dictionary<int, (string, Color, int)> frameAreaColorDict = this.frameCacheData.GetCachedFrameAreaColorDict();
    if (frameAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in frameAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Frame, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Frame);
    }
  }

  private void Change2OriginalCloakColor()
  {
    Dictionary<int, (string, Color, int)> cloakAreaColorDict = this.frameCacheData.GetCachedCloakAreaColorDict();
    if (cloakAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in cloakAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Cloak, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Cloak);
    }
  }

  private void Change2OriginalHelmetColor()
  {
    Dictionary<int, (string, Color, int)> helmetAreaColorDict = this.frameCacheData.GetCachedHelmetAreaColorDict();
    if (helmetAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in helmetAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Helmet, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Helmet);
    }
  }

  private void Change2OriginalSuspensionColor()
  {
    Dictionary<int, (string, Color, int)> suspensionAreaColorDict = this.frameCacheData.GetCachedSuspensionAreaColorDict();
    if (suspensionAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in suspensionAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Suspension, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Suspension);
    }
  }

  private void Change2OriginalTailColor()
  {
    Dictionary<int, (string, Color, int)> tailAreaColorDict = this.frameCacheData.GetCachedTailAreaColorDict();
    if (tailAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in tailAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Tail, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Tail);
    }
  }

  private void Change2OriginalWingColor()
  {
    Dictionary<int, (string, Color, int)> wingAreaColorDict = this.frameCacheData.GetCachedWingAreaColorDict();
    if (wingAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in wingAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Wing, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Wing);
    }
  }

  private void Change2OriginalPhantomColor()
  {
    Dictionary<int, (string, Color, int)> phantomAreaColorDict = this.frameCacheData.GetCachedPhantomAreaColorDict();
    if (phantomAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in phantomAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Wing, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Phantom);
    }
  }

  private void Change2OriginalCircleColor()
  {
    Dictionary<int, (string, Color, int)> circleAreaColorDict = this.frameCacheData.GetCachedCircleAreaColorDict();
    if (circleAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in circleAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Circlet, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
      this.ResetAdvanceColor(keyValuePair.Key, keyValuePair.Value.Item3, AccessoryType.Circlet);
    }
  }

  private void ResetAdvanceColor(int areaID, int itemID, AccessoryType matType)
  {
    if (itemID > 0)
    {
      ColorPartConfig config = CharacterFrameColorMgr.GetAdvanceColorPartConfig(itemID);
      if (config == null)
        LogManager.LogError($" cant find ColorPartConfig itemID={itemID}");
      else
        this.characterAccessoryMatCtrl?.ForEach(matType, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeAdvanceMatColor(areaID, config.channelIntensity, config.channelSubIntensity, config.channelBlend, config.colorNormal, config.midColorOffset, config.colorA, config.colorB, config.colorC)));
    }
    else
      this.characterAccessoryMatCtrl?.ForEach(matType, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.SetAdvanceInvalid(areaID)));
  }

  private void ChangeFrame2ExcelDefault()
  {
    Dictionary<int, (string, Color)> excelAreaColorDict = this.frameCacheData.GetCachedFrameExcelAreaColorDict();
    if (excelAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color)> keyValuePair in excelAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Frame, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
    }
    for (int i = 1; i <= 7; i++)
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Frame, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.SetAdvanceInvalid(i)));
  }

  private void ChangeCloak2ExcelDefault()
  {
    Dictionary<int, (string, Color, int)> cloakAreaColorDict = this.frameCacheData.GetCachedCloakAreaColorDict();
    if (cloakAreaColorDict == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in cloakAreaColorDict)
    {
      string proName = keyValuePair.Value.Item1;
      Color targetColor = keyValuePair.Value.Item2;
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Cloak, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.ChangeMatColor(proName, targetColor)));
    }
    for (int i = 1; i <= 7; i++)
      this.characterAccessoryMatCtrl?.ForEach(AccessoryType.Cloak, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.SetAdvanceInvalid(i)));
  }

  public void ResetFrameColor()
  {
    if (this.useExcelColor)
      this.ChangeFrame2ExcelDefault();
    else if (this.frameID < 0 || this.frameSeqID < 0)
    {
      LogManager.LogError($"换色战甲数据不正确 frameID={this.frameID},frameSeqID={this.frameSeqID}");
    }
    else
    {
      this.Change2OriginalFrameColor();
      this.Change2OriginalCloakColor();
      this.Change2OriginalHelmetColor();
      this.Change2OriginalSuspensionColor();
      this.Change2OriginalPhantomColor();
      this.Change2OriginalWingColor();
      this.Change2OriginalTailColor();
      this.Change2OriginalCircleColor();
    }
  }

  public void ChangeCloakMat(int commonAccessoryID, Material material)
  {
    if (commonAccessoryID <= 0)
      LogManager.LogError("commonAccessoryID <= 0 ");
    if (this.commonAccDict == null)
      this.commonAccDict = new Dictionary<AccessoryType, int>();
    this.commonAccDict[AccessoryType.Cloak] = commonAccessoryID;
    this.characterAccessoryMatCtrl?.ChangeCloakMat(material);
    this.Change2OriginalCloakColor();
  }

  public int GetCacheCommonAccID(AccessoryType accessoryType)
  {
    int cacheCommonAccId = 0;
    this.commonAccDict?.TryGetValue(accessoryType, out cacheCommonAccId);
    return cacheCommonAccId;
  }

  public void RmvInvalidRendererData(AccessoryType accessoryType, GameObject obj)
  {
    Renderer[] componentsInChildren = obj.transform.GetComponentsInChildren<Renderer>(true);
    if (LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) componentsInChildren))
      return;
    this.characterAccessoryMatCtrl?.RmvRendererCache(accessoryType, componentsInChildren);
  }

  public void RmvInvalidAccTypeData(AccessoryType accessoryType)
  {
    this.characterAccessoryMatCtrl?.RmvAllAccTypeRendererCache(accessoryType);
  }

  public void RmvInvalidDynamicAccTypeData(AccessoryType accessoryType)
  {
    this.characterAccessoryMatCtrl?.RmvAllDynamicAccTypeRendererCache(accessoryType);
  }

  public void AddCommonAccTransform(
    AccessoryType accessoryType,
    int commonAccShtID,
    GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    Renderer[] componentsInChildren = obj.transform.GetComponentsInChildren<Renderer>(true);
    if (LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) componentsInChildren))
      return;
    if (this.characterAccessoryMatCtrl == null)
      this.characterAccessoryMatCtrl = new CharacterAccessoryMatCtrl(this.transform.parent);
    for (int index = 0; index < componentsInChildren.Length; ++index)
      this.characterAccessoryMatCtrl?.AddRenderer(accessoryType, componentsInChildren[index], CharacterFrameComponent.MatCacheType.Dynamic);
    if (this.commonAccDict == null)
      this.commonAccDict = new Dictionary<AccessoryType, int>();
    this.commonAccDict[accessoryType] = commonAccShtID;
    switch (accessoryType)
    {
      case AccessoryType.Tail:
        this.Change2OriginalTailColor();
        break;
      case AccessoryType.Helmet:
        this.Change2OriginalHelmetColor();
        break;
      case AccessoryType.Cloak:
        this.Change2OriginalCloakColor();
        break;
      case AccessoryType.Circlet:
        this.Change2OriginalCircleColor();
        break;
      case AccessoryType.Suspension:
        this.Change2OriginalSuspensionColor();
        break;
      case AccessoryType.Phantom:
        this.Change2OriginalPhantomColor();
        break;
      case AccessoryType.Wing:
        this.Change2OriginalWingColor();
        break;
    }
  }

  public void AddNewTransform(GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    Renderer[] componentsInChildren = obj.transform.GetComponentsInChildren<Renderer>(true);
    if (LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) componentsInChildren))
      return;
    for (int index = 0; index < componentsInChildren.Length; ++index)
      this.AddRenderer(componentsInChildren[index], CharacterFrameComponent.MatCacheType.Dynamic);
  }

  private void AddRenderer(Renderer render, CharacterFrameComponent.MatCacheType matCacheType)
  {
    if ((UnityEngine.Object) render == (UnityEngine.Object) null)
      return;
    render.SetPropertyBlock((MaterialPropertyBlock) null);
    AccessoryType type = render.gameObject.name.StartsWith("Cloak") ? AccessoryType.Cloak : AccessoryType.Frame;
    if (this.characterAccessoryMatCtrl == null)
      this.characterAccessoryMatCtrl = new CharacterAccessoryMatCtrl(this.transform.parent);
    this.characterAccessoryMatCtrl?.AddRenderer(type, render, matCacheType);
  }

  public bool FindMatByName(string matName, string startName, AccessoryType matType)
  {
    if (this.characterAccessoryMatCtrl == null)
      return false;
    bool isExist = false;
    this.characterAccessoryMatCtrl.ForEach(matType, (Action<CharacterFrameComponent.FrameColorMatData>) (x =>
    {
      if (!x.StartWithName(startName))
        return;
      isExist = true;
    }));
    return isExist;
  }

  public enum MatCacheType
  {
    Dynamic,
    Static,
  }

  public class FrameColorMatData
  {
    private string matName;
    private Material material;
    private Dictionary<int, bool> existPropertyDict;

    public Renderer renderer { get; private set; }

    public CharacterFrameComponent.MatCacheType matCacheType { get; private set; }

    public FrameColorMatData(
      Renderer render,
      Material mat,
      CharacterFrameComponent.MatCacheType addType)
    {
      this.material = mat;
      this.matName = this.material.name;
      this.renderer = render;
      this.matCacheType = addType;
    }

    public bool StartWithName(string name)
    {
      return this.matName.StartsWith(name, StringComparison.Ordinal);
    }

    private bool ExistProperty(int propertyID)
    {
      if (this.existPropertyDict == null)
        this.existPropertyDict = new Dictionary<int, bool>();
      bool flag1;
      if (this.existPropertyDict.TryGetValue(propertyID, out flag1))
        return flag1;
      bool flag2 = this.material.HasProperty(propertyID);
      this.existPropertyDict[propertyID] = flag2;
      return flag2;
    }

    public void ChangeMatColor(string proName, Color targetColor)
    {
      if (!(bool) (UnityEngine.Object) this.material || !this.ExistProperty(ShaderPropertyIDCache.GetID(proName)))
        return;
      this.material.SetColor(proName, targetColor);
    }

    public void ChangeAdvanceMatColor(
      int areaID,
      int channelVal,
      int channelSubVal,
      int channelBlendVal,
      float colorNormalVal,
      float colorOffsetVal,
      Color colorA,
      Color colorB,
      Color colorC)
    {
      string channelName;
      string channelSubName;
      string colorNormalName;
      string colorOffsetName;
      string colorAName;
      string colorBName;
      string colorCName;
      string blendName;
      if (!(bool) (UnityEngine.Object) this.material || !CharacterFrameColorMgr.GetAreaAdvancePropertyNames(areaID, out channelName, out channelSubName, out colorNormalName, out colorOffsetName, out colorAName, out colorBName, out colorCName, out blendName))
        return;
      int id1 = ShaderPropertyIDCache.GetID(channelName);
      if (this.ExistProperty(id1))
        this.material.SetInt(id1, channelVal);
      int id2 = ShaderPropertyIDCache.GetID(channelSubName);
      if (this.ExistProperty(id2))
        this.material.SetInt(id2, channelSubVal);
      int id3 = ShaderPropertyIDCache.GetID(colorNormalName);
      if (this.ExistProperty(id3))
        this.material.SetFloat(id3, colorNormalVal);
      int id4 = ShaderPropertyIDCache.GetID(colorOffsetName);
      if (this.ExistProperty(id4))
        this.material.SetFloat(id4, colorOffsetVal);
      int id5 = ShaderPropertyIDCache.GetID(colorAName);
      if (this.ExistProperty(id5))
        this.material.SetColor(id5, colorA);
      int id6 = ShaderPropertyIDCache.GetID(colorBName);
      if (this.ExistProperty(id6))
        this.material.SetColor(id6, colorB);
      int id7 = ShaderPropertyIDCache.GetID(colorCName);
      if (this.ExistProperty(id7))
        this.material.SetColor(id7, colorC);
      int id8 = ShaderPropertyIDCache.GetID(blendName);
      if (!this.ExistProperty(id8))
        return;
      this.material.SetInt(id8, channelBlendVal);
    }

    public bool GetAdvanceColor(
      int areaID,
      out int channelVal,
      out int channelSubVal,
      out int channelBlendVal,
      out float colorNormalVal,
      out float colorOffsetVal,
      out Color colorA,
      out Color colorB,
      out Color colorC)
    {
      channelVal = channelSubVal = channelBlendVal = 0;
      colorNormalVal = colorOffsetVal = 0.0f;
      colorA = colorB = colorC = Color.white;
      string channelName;
      string channelSubName;
      string colorNormalName;
      string colorOffsetName;
      string colorAName;
      string colorBName;
      string colorCName;
      string blendName;
      if (!(bool) (UnityEngine.Object) this.material || !CharacterFrameColorMgr.GetAreaAdvancePropertyNames(areaID, out channelName, out channelSubName, out colorNormalName, out colorOffsetName, out colorAName, out colorBName, out colorCName, out blendName))
        return false;
      int id1 = ShaderPropertyIDCache.GetID(channelName);
      if (!this.ExistProperty(id1))
        return false;
      channelVal = this.material.GetInt(id1);
      int id2 = ShaderPropertyIDCache.GetID(channelSubName);
      if (!this.ExistProperty(id2))
        return false;
      channelSubVal = this.material.GetInt(id2);
      int id3 = ShaderPropertyIDCache.GetID(colorNormalName);
      if (!this.ExistProperty(id3))
        return false;
      colorNormalVal = this.material.GetFloat(id3);
      int id4 = ShaderPropertyIDCache.GetID(blendName);
      if (!this.ExistProperty(id4))
        return false;
      channelBlendVal = this.material.GetInt(id4);
      int id5 = ShaderPropertyIDCache.GetID(colorOffsetName);
      if (!this.ExistProperty(id5))
        return false;
      colorOffsetVal = this.material.GetFloat(id5);
      int id6 = ShaderPropertyIDCache.GetID(colorAName);
      if (!this.ExistProperty(id6))
        return false;
      colorA = this.material.GetColor(id6);
      int id7 = ShaderPropertyIDCache.GetID(colorBName);
      if (!this.ExistProperty(id7))
        return false;
      colorB = this.material.GetColor(id7);
      int id8 = ShaderPropertyIDCache.GetID(colorCName);
      if (!this.ExistProperty(id8))
        return false;
      colorC = this.material.GetColor(id8);
      return true;
    }

    public void SetAdvanceInvalid(int areaID)
    {
      if (!(bool) (UnityEngine.Object) this.material)
        return;
      int id = Shader.PropertyToID(CharacterFrameColorMgr.GetAdvanceChannelNameByAreaID(areaID));
      if (!this.ExistProperty(id))
        return;
      this.material.SetInt(id, 0);
    }

    public bool GetCurrentColor(string proName, out Color color)
    {
      color = Color.white;
      if (!(bool) (UnityEngine.Object) this.material || !this.ExistProperty(ShaderPropertyIDCache.GetID(proName)))
        return false;
      color = this.material.GetColor(proName);
      return true;
    }

    public void ChangeMatFloat(int propertyID, float val)
    {
      if (!(bool) (UnityEngine.Object) this.material || !this.ExistProperty(propertyID))
        return;
      this.material.SetFloat(propertyID, val);
    }

    public void Dispose()
    {
      this.existPropertyDict?.Clear();
      this.material = (Material) null;
      this.matName = string.Empty;
      this.renderer = (Renderer) null;
    }
  }
}
