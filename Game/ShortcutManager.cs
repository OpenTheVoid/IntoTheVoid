// Decompiled with JetBrains decompiler
// Type: ShortcutManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine;
using UnityGameFramework.Runtime;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class ShortcutManager : MonoSingleton<ShortcutManager>
{
  private List<ShortcutInfo> _allShortcuts = new List<ShortcutInfo>();
  private readonly Dictionary<(SkillConfig.CustomKeyboardType type, bool isKeyUp), List<ShortcutInfo>> _configurableShortcuts = new Dictionary<(SkillConfig.CustomKeyboardType, bool), List<ShortcutInfo>>();
  private readonly Dictionary<int, HashSet<ShortcutInfo>> _ownerShortcutMap = new Dictionary<int, HashSet<ShortcutInfo>>();
  private Dictionary<KeyCode, List<ShortcutInfo>> _fixedShortcuts = new Dictionary<KeyCode, List<ShortcutInfo>>();
  private HashSet<int> _activeSystemLocks = new HashSet<int>();
  private bool _isInGuide;
  private HashSet<ShortcutInfo> _guideAllowedShortcuts = new HashSet<ShortcutInfo>();
  private bool _inputEnabled = true;

  protected override void OnStart()
  {
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    this.LoadConfigurableShortcuts();
    this.Register();
  }

  protected override void OnDestroy()
  {
    this.Unregister();
    base.OnDestroy();
  }

  private void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnShortcutSettingChanged));
    Opsive.Shared.Events.EventHandler.RegisterEvent("EnterGuideMask", new Action(this.SetGuideEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent("ExitGuideMask", new Action(this.SetGuideExit));
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillConfig.CustomKeyboardType>("GuideMaskShortcutEnable", new Action<SkillConfig.CustomKeyboardType>(this.AddGuideAllowedShortcut));
    Opsive.Shared.Events.EventHandler.RegisterEvent<KeyCode>("GuideMaskKeyCodeEnable", new Action<KeyCode>(this.AddGuideAllowedShortcut));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("WindowStackChange", new Action<int>(this.WindowStackChange));
  }

  private void Unregister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnShortcutSettingChanged));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("EnterGuideMask", new Action(this.SetGuideEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ExitGuideMask", new Action(this.SetGuideExit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillConfig.CustomKeyboardType>("GuideMaskShortcutEnable", new Action<SkillConfig.CustomKeyboardType>(this.AddGuideAllowedShortcut));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<KeyCode>("GuideMaskKeyCodeEnable", new Action<KeyCode>(this.AddGuideAllowedShortcut));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("WindowStackChange", new Action<int>(this.WindowStackChange));
  }

  public int currentTopWindowID { get; private set; }

  private void WindowStackChange(int id) => this.currentTopWindowID = id;

  private void LoadConfigurableShortcuts()
  {
  }

  private void OnShortcutSettingChanged() => this.ReloadAllConfigurableShortcuts();

  public void RegisterConfigurableShortcut(
    SkillConfig.CustomKeyboardType type,
    Action eventAction,
    IShortcutContext context = null,
    int? systemLockID = null,
    bool isKeyUp = false,
    int priority = 0,
    int ownerId = 0)
  {
    if (eventAction == null)
      return;
    ShortcutInfo shortcutInfo = new ShortcutInfo()
    {
      ConfigurableType = new SkillConfig.CustomKeyboardType?(type),
      Event = eventAction,
      Context = context,
      SystemLockID = systemLockID,
      Priority = priority,
      IsKeyUp = isKeyUp,
      OwnerId = ownerId
    };
    (SkillConfig.CustomKeyboardType, bool) key = (type, isKeyUp);
    List<ShortcutInfo> shortcutList;
    if (!this._configurableShortcuts.TryGetValue(key, out shortcutList))
      shortcutList = new List<ShortcutInfo>();
    if (ownerId != 0)
    {
      for (int index = shortcutList.Count - 1; index >= 0; --index)
      {
        if (shortcutList[index].OwnerId == ownerId)
          this.RemoveConfigurableShortcutInternal(shortcutList[index], key, shortcutList);
      }
    }
    else if (shortcutList.Count > 0)
    {
      for (int index = shortcutList.Count - 1; index >= 0; --index)
        this.RemoveConfigurableShortcutInternal(shortcutList[index], key, shortcutList);
      shortcutList.Clear();
    }
    if (!this._configurableShortcuts.ContainsKey(key))
      this._configurableShortcuts[key] = shortcutList;
    shortcutList.Add(shortcutInfo);
    shortcutList.Sort((Comparison<ShortcutInfo>) ((a, b) => b.Priority.CompareTo(a.Priority)));
    this.TrackConfigurableShortcut(shortcutInfo);
    this.UpdateConfigurableShortcutKeyCode(type, isKeyUp);
  }

  public void RegisterFixedShortcut(
    KeyCode keyCode,
    Action eventAction,
    IShortcutContext context = null,
    KeyCode? modifierKey = null,
    int? systemLockID = null,
    int priority = 0,
    bool isKeyUp = false)
  {
    if (eventAction == null)
      return;
    ShortcutInfo shortcutInfo = new ShortcutInfo()
    {
      FixedKeyCode = new KeyCode?(keyCode),
      ModifierKey = modifierKey,
      Event = eventAction,
      Context = context,
      SystemLockID = systemLockID,
      Priority = priority,
      IsKeyUp = isKeyUp
    };
    this._allShortcuts.Add(shortcutInfo);
    if (!this._fixedShortcuts.ContainsKey(keyCode))
      this._fixedShortcuts[keyCode] = new List<ShortcutInfo>();
    this._fixedShortcuts[keyCode].Add(shortcutInfo);
    this._fixedShortcuts[keyCode].Sort((Comparison<ShortcutInfo>) ((a, b) => b.Priority.CompareTo(a.Priority)));
  }

  public void UnregisterConfigurableShortcut(
    SkillConfig.CustomKeyboardType type,
    bool isKeyUp = false,
    int ownerId = 0)
  {
    (SkillConfig.CustomKeyboardType, bool) key = (type, isKeyUp);
    List<ShortcutInfo> shortcutInfoList;
    if (!this._configurableShortcuts.TryGetValue(key, out shortcutInfoList) || shortcutInfoList.Count == 0)
      return;
    if (ownerId != 0)
    {
      for (int index = shortcutInfoList.Count - 1; index >= 0; --index)
      {
        if (shortcutInfoList[index].OwnerId == ownerId)
          this.RemoveConfigurableShortcutInternal(shortcutInfoList[index], key, shortcutInfoList);
      }
    }
    else
    {
      ShortcutInfo shortcutInfo = shortcutInfoList.FirstOrDefault<ShortcutInfo>();
      if (shortcutInfo == null)
        return;
      this.RemoveConfigurableShortcutInternal(shortcutInfo, key, shortcutInfoList);
    }
  }

  public void UnregisterConfigurableShortcutsByOwner(int ownerId)
  {
    HashSet<ShortcutInfo> source;
    if (ownerId == 0 || !this._ownerShortcutMap.TryGetValue(ownerId, out source) || source.Count == 0)
      return;
    foreach (ShortcutInfo shortcutInfo in source.ToList<ShortcutInfo>())
    {
      if (shortcutInfo.ConfigurableType.HasValue)
      {
        (SkillConfig.CustomKeyboardType, bool) key = (shortcutInfo.ConfigurableType.Value, shortcutInfo.IsKeyUp);
        this.RemoveConfigurableShortcutInternal(shortcutInfo, key);
      }
    }
    this._ownerShortcutMap.Remove(ownerId);
  }

  public void UnregisterFixedShortcut(KeyCode keyCode, Action eventAction)
  {
    List<ShortcutInfo> source;
    if (!this._fixedShortcuts.TryGetValue(keyCode, out source))
      return;
    ShortcutInfo shortcutInfo = source.FirstOrDefault<ShortcutInfo>((Func<ShortcutInfo, bool>) (s => s.Event == eventAction));
    if (shortcutInfo == null)
      return;
    source.Remove(shortcutInfo);
    this._allShortcuts.Remove(shortcutInfo);
    if (source.Count != 0)
      return;
    this._fixedShortcuts.Remove(keyCode);
  }

  private void RemoveFromFixedShortcuts(ShortcutInfo shortcutInfo)
  {
    if (shortcutInfo.FixedKeyCode.HasValue)
      this.RemoveKeyFromFixedShortcuts(shortcutInfo.FixedKeyCode.Value, shortcutInfo);
    if (!shortcutInfo.SecondaryKeyCode.HasValue)
      return;
    this.RemoveKeyFromFixedShortcuts(shortcutInfo.SecondaryKeyCode.Value, shortcutInfo);
  }

  private void RemoveKeyFromFixedShortcuts(KeyCode keyCode, ShortcutInfo shortcutInfo)
  {
    List<ShortcutInfo> shortcutInfoList;
    if (!this._fixedShortcuts.TryGetValue(keyCode, out shortcutInfoList))
      return;
    shortcutInfoList.Remove(shortcutInfo);
    if (shortcutInfoList.Count != 0)
      return;
    this._fixedShortcuts.Remove(keyCode);
  }

  private void AddKeyToFixedShortcuts(KeyCode keyCode, ShortcutInfo shortcutInfo)
  {
    if (!this._fixedShortcuts.ContainsKey(keyCode))
      this._fixedShortcuts[keyCode] = new List<ShortcutInfo>();
    if (this._fixedShortcuts[keyCode].Contains(shortcutInfo))
      return;
    this._fixedShortcuts[keyCode].Add(shortcutInfo);
    this._fixedShortcuts[keyCode].Sort((Comparison<ShortcutInfo>) ((a, b) => b.Priority.CompareTo(a.Priority)));
  }

  private void TrackConfigurableShortcut(ShortcutInfo shortcutInfo)
  {
    this._allShortcuts.Add(shortcutInfo);
    if (shortcutInfo.OwnerId == 0)
      return;
    HashSet<ShortcutInfo> shortcutInfoSet;
    if (!this._ownerShortcutMap.TryGetValue(shortcutInfo.OwnerId, out shortcutInfoSet))
    {
      shortcutInfoSet = new HashSet<ShortcutInfo>();
      this._ownerShortcutMap[shortcutInfo.OwnerId] = shortcutInfoSet;
    }
    shortcutInfoSet.Add(shortcutInfo);
  }

  private void RemoveConfigurableShortcutInternal(
    ShortcutInfo shortcutInfo,
    (SkillConfig.CustomKeyboardType type, bool isKeyUp) key,
    List<ShortcutInfo> shortcutList = null)
  {
    if (shortcutInfo == null)
      return;
    if (shortcutList == null && !this._configurableShortcuts.TryGetValue(key, out shortcutList))
      shortcutList = (List<ShortcutInfo>) null;
    if (shortcutList != null)
    {
      shortcutList.Remove(shortcutInfo);
      if (shortcutList.Count == 0)
        this._configurableShortcuts.Remove(key);
    }
    this._allShortcuts.Remove(shortcutInfo);
    this._guideAllowedShortcuts.Remove(shortcutInfo);
    HashSet<ShortcutInfo> shortcutInfoSet;
    if (shortcutInfo.OwnerId != 0 && this._ownerShortcutMap.TryGetValue(shortcutInfo.OwnerId, out shortcutInfoSet))
    {
      shortcutInfoSet.Remove(shortcutInfo);
      if (shortcutInfoSet.Count == 0)
        this._ownerShortcutMap.Remove(shortcutInfo.OwnerId);
    }
    this.RemoveFromFixedShortcuts(shortcutInfo);
  }

  public void UpdateConfigurableShortcutKeyCode(
    SkillConfig.CustomKeyboardType type,
    KeyCode? key1 = null,
    KeyCode? key2 = null)
  {
    this.UpdateConfigurableShortcutKeyCodeInternal((type, false), key1, key2);
    this.UpdateConfigurableShortcutKeyCodeInternal((type, true), key1, key2);
  }

  public void UpdateConfigurableShortcutKeyCode(
    SkillConfig.CustomKeyboardType type,
    bool isKeyUp,
    KeyCode? key1 = null,
    KeyCode? key2 = null)
  {
    this.UpdateConfigurableShortcutKeyCodeInternal((type, isKeyUp), key1, key2);
  }

  private void UpdateConfigurableShortcutKeyCodeInternal(
    (SkillConfig.CustomKeyboardType type, bool isKeyUp) key,
    KeyCode? key1,
    KeyCode? key2)
  {
    List<ShortcutInfo> shortcutInfoList;
    if (!this._configurableShortcuts.TryGetValue(key, out shortcutInfoList))
      return;
    KeyCode? nullable1 = key1;
    KeyCode? nullable2 = key2;
    GameSettingKeyboard.KeyboardSetData data;
    if (!key1.HasValue && Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(key.type, out data))
    {
      nullable1 = new KeyCode?(data.key1);
      nullable2 = new KeyCode?(data.key2);
    }
    foreach (ShortcutInfo shortcutInfo1 in shortcutInfoList)
    {
      KeyCode? fixedKeyCode = shortcutInfo1.FixedKeyCode;
      KeyCode? secondaryKeyCode = shortcutInfo1.SecondaryKeyCode;
      KeyCode? nullable3;
      if (nullable1.HasValue)
      {
        shortcutInfo1.FixedKeyCode = nullable1;
        shortcutInfo1.SecondaryKeyCode = nullable2;
        KeyCode? nullable4;
        if (fixedKeyCode.HasValue)
        {
          nullable3 = fixedKeyCode;
          nullable4 = nullable1;
          if (!((nullable3 ?? default) == (nullable4 ?? default) & nullable3.HasValue == nullable4.HasValue))
            this.RemoveKeyFromFixedShortcuts(fixedKeyCode.Value, shortcutInfo1);
        }
        if (secondaryKeyCode.HasValue)
        {
          nullable4 = secondaryKeyCode;
          nullable3 = nullable2;
          if (!((nullable4 ?? default) == (nullable3 ?? default) & nullable4.HasValue == nullable3.HasValue))
          {
            nullable3 = secondaryKeyCode;
            nullable4 = nullable1;
            if (!((nullable3 ?? default) == (nullable4 ?? default) & nullable3.HasValue == nullable4.HasValue))
              this.RemoveKeyFromFixedShortcuts(secondaryKeyCode.Value, shortcutInfo1);
          }
        }
        this.AddKeyToFixedShortcuts(nullable1.Value, shortcutInfo1);
        if (nullable2.HasValue)
        {
          nullable4 = nullable2;
          nullable3 = nullable1;
          if (!((nullable4 ?? default) == (nullable3 ?? default) & nullable4.HasValue == nullable3.HasValue))
            this.AddKeyToFixedShortcuts(nullable2.Value, shortcutInfo1);
        }
      }
      else
      {
        if (fixedKeyCode.HasValue)
        {
          this.RemoveKeyFromFixedShortcuts(fixedKeyCode.Value, shortcutInfo1);
          ShortcutInfo shortcutInfo2 = shortcutInfo1;
          nullable3 = new KeyCode?();
          KeyCode? nullable5 = nullable3;
          shortcutInfo2.FixedKeyCode = nullable5;
        }
        if (secondaryKeyCode.HasValue)
        {
          this.RemoveKeyFromFixedShortcuts(secondaryKeyCode.Value, shortcutInfo1);
          ShortcutInfo shortcutInfo3 = shortcutInfo1;
          nullable3 = new KeyCode?();
          KeyCode? nullable6 = nullable3;
          shortcutInfo3.SecondaryKeyCode = nullable6;
        }
      }
    }
  }

  public void ReloadAllConfigurableShortcuts()
  {
    foreach ((SkillConfig.CustomKeyboardType type, bool isKeyUp) tuple in this._configurableShortcuts.Keys.ToList<(SkillConfig.CustomKeyboardType, bool)>())
      this.UpdateConfigurableShortcutKeyCode(tuple.type, tuple.isKeyUp);
  }

  public void AddSystemLock(int systemLockID) => this._activeSystemLocks.Add(systemLockID);

  public void RemoveSystemLock(int systemLockID) => this._activeSystemLocks.Remove(systemLockID);

  public bool IsSystemLocked(int systemLockID) => this._activeSystemLocks.Contains(systemLockID);

  public void SetGuideEnter() => this._isInGuide = true;

  public void SetGuideExit()
  {
    this._isInGuide = false;
    this.ClearGuideAllowedShortcuts();
  }

  public void AddGuideAllowedShortcut(ShortcutInfo shortcutInfo)
  {
    this._guideAllowedShortcuts.Add(shortcutInfo);
  }

  public void AddGuideAllowedShortcut(SkillConfig.CustomKeyboardType customKeyboardType)
  {
    bool flag = false;
    foreach (KeyValuePair<(SkillConfig.CustomKeyboardType type, bool isKeyUp), List<ShortcutInfo>> configurableShortcut in this._configurableShortcuts)
    {
      if (configurableShortcut.Key.type == customKeyboardType)
      {
        foreach (ShortcutInfo shortcutInfo in configurableShortcut.Value)
          this._guideAllowedShortcuts.Add(shortcutInfo);
        flag = true;
      }
    }
    if (!flag)
    {
      foreach (ShortcutInfo shortcutInfo in this._allShortcuts.Where<ShortcutInfo>((Func<ShortcutInfo, bool>) (info =>
      {
        SkillConfig.CustomKeyboardType? configurableType = info.ConfigurableType;
        SkillConfig.CustomKeyboardType customKeyboardType1 = customKeyboardType;
        return (configurableType ?? default) == customKeyboardType1 & configurableType.HasValue;
      })))
      {
        this._guideAllowedShortcuts.Add(shortcutInfo);
        flag = true;
      }
    }
    int num = flag ? 1 : 0;
  }

  public void AddGuideAllowedShortcut(KeyCode keyCode)
  {
    bool flag = false;
    List<ShortcutInfo> shortcutInfoList;
    if (this._fixedShortcuts.TryGetValue(keyCode, out shortcutInfoList))
    {
      foreach (ShortcutInfo shortcutInfo in shortcutInfoList)
        this._guideAllowedShortcuts.Add(shortcutInfo);
      flag = shortcutInfoList.Count > 0;
    }
    foreach (ShortcutInfo allShortcut in this._allShortcuts)
    {
      KeyCode? nullable = allShortcut.FixedKeyCode;
      if (nullable.HasValue)
      {
        nullable = allShortcut.FixedKeyCode;
        if (nullable.Value == keyCode)
          goto label_13;
      }
      nullable = allShortcut.SecondaryKeyCode;
      if (nullable.HasValue)
      {
        nullable = allShortcut.SecondaryKeyCode;
        if (nullable.Value != keyCode)
          continue;
      }
      else
        continue;
label_13:
      this._guideAllowedShortcuts.Add(allShortcut);
      flag = true;
    }
    int num = flag ? 1 : 0;
  }

  public void RemoveGuideAllowedShortcut(ShortcutInfo shortcutInfo)
  {
    this._guideAllowedShortcuts.Remove(shortcutInfo);
  }

  public void ClearGuideAllowedShortcuts() => this._guideAllowedShortcuts.Clear();

  public void SetInputEnabled(bool _enabled) => this._inputEnabled = _enabled;

  protected override void Update()
  {
    base.Update();
    if (!this._inputEnabled || !LuaCSharpBridgeUtil.GetCanInputShortcutKey())
      return;
    this.ProcessInput();
  }

  private void ProcessInput() => this.ProcessAllShortcuts();

  private void ProcessAllShortcuts()
  {
    foreach (KeyValuePair<KeyCode, List<ShortcutInfo>> fixedShortcut in this._fixedShortcuts)
    {
      KeyCode key = fixedShortcut.Key;
      List<ShortcutInfo> shortcutInfoList = fixedShortcut.Value;
      bool flag1 = false;
      bool flag2 = false;
      foreach (ShortcutInfo shortcutInfo in shortcutInfoList)
      {
        if ((shortcutInfo.IsKeyUp ? (Input.GetKeyUp(key) ? 1 : 0) : (Input.GetKeyDown(key) ? 1 : 0)) != 0)
        {
          flag1 = true;
          flag2 = shortcutInfo.IsKeyUp;
          break;
        }
      }
      if (flag1)
      {
        foreach (ShortcutInfo shortcutInfo in shortcutInfoList)
        {
          if ((flag2 ? (Input.GetKeyUp(key) ? 1 : 0) : (Input.GetKeyDown(key) ? 1 : 0)) != 0 && shortcutInfo.IsKeyUp == flag2 && this.CanTriggerShortcut(shortcutInfo))
          {
            KeyCode? modifierKey = shortcutInfo.ModifierKey;
            if (modifierKey.HasValue)
            {
              modifierKey = shortcutInfo.ModifierKey;
              if (!Input.GetKey(modifierKey.Value))
                continue;
            }
            if (this._isInGuide)
              GlobalEvent.DispatchEvent("GuideMaskShortcutClick");
            this.TriggerShortcut(shortcutInfo);
            return;
          }
        }
      }
    }
  }

  private bool CanTriggerShortcut(ShortcutInfo shortcutInfo)
  {
    if (this._isInGuide && !this._guideAllowedShortcuts.Contains(shortcutInfo))
      return false;
    int? systemLockId = shortcutInfo.SystemLockID;
    if (systemLockId.HasValue)
    {
      LuaComponent lua = GameEntry.Lua;
      systemLockId = shortcutInfo.SystemLockID;
      int systemBtnShtID = systemLockId.Value;
      if (lua.GetSystemBtnUnlock(systemBtnShtID))
        return false;
    }
    return (shortcutInfo.Context == null || shortcutInfo.Context.IsContextActive()) && GameEntry.Lua.GetWindowCanInputShortcut();
  }

  private void TriggerShortcut(ShortcutInfo shortcutInfo)
  {
    try
    {
      Action action = shortcutInfo.Event;
      if (action == null)
        return;
      action();
    }
    catch (Exception ex)
    {
      SkillConfig.CustomKeyboardType? configurableType = shortcutInfo.ConfigurableType;
      ref SkillConfig.CustomKeyboardType? local1 = ref configurableType;
      string str = local1.HasValue ? (local1 ?? default).ToString() : (string) null;
      if (str == null)
      {
        KeyCode? fixedKeyCode = shortcutInfo.FixedKeyCode;
        ref KeyCode? local2 = ref fixedKeyCode;
        str = (local2.HasValue ? (local2 ?? default).ToString() : (string) null) ?? "UnknownShortcut";
      }
      LogManager.LogError($"触发快捷键事件失败：{str}，错误：{ex}");
    }
  }

  public ShortcutInfo GetShortcutInfo(SkillConfig.CustomKeyboardType type)
  {
    List<ShortcutInfo> source1;
    if (this._configurableShortcuts.TryGetValue((type, false), out source1))
      return source1.FirstOrDefault<ShortcutInfo>();
    List<ShortcutInfo> source2;
    return this._configurableShortcuts.TryGetValue((type, true), out source2) ? source2.FirstOrDefault<ShortcutInfo>() : (ShortcutInfo) null;
  }

  public List<ShortcutInfo> GetAllShortcuts()
  {
    return new List<ShortcutInfo>((IEnumerable<ShortcutInfo>) this._allShortcuts);
  }

  public IShortcutContext GetWindowNameContext(int winID, int priority = 0)
  {
    return (IShortcutContext) new WindowNameContext(winID, priority);
  }

  public IShortcutContext WindowNamesContext(List<int> windowNames, int priority = 0)
  {
    return (IShortcutContext) new global::WindowNamesContext(windowNames, priority);
  }
}
