// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameSettingManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSLuaFramework.GameSettingAttribute;
using UnityEngine;
using UnityGameFramework.Runtime;
using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
public class GameSettingManager : Singleton<GameSettingManager>
{
  public const string GameSettingAssetPath = "Assets/ABResources/Data/Scriptables/GameSettingData/GameSetting.asset";
  public GameSettingManager.OnLoadSettingAssetBeforeCallBack onLoadSettingAssetBefore;
  public GameSettingManager.OnLoadSettingAssetAfterCallBack onLoadSettingAssetAfter;
  private Dictionary<string, FieldInfo> settingNameToFieldInfos = new Dictionary<string, FieldInfo>();
  private Dictionary<object, object> LogicalValues = new Dictionary<object, object>();
  private int m_FrameID;

  public string GameSettingName
  {
    get => "GameSetting20250418_NetType" + ((int) APPCofing.instance.netType).ToString();
  }

  private string GameCharacterSettingName => this.GameSettingName + "_CharacterSettings";

  public GameSettingAsset settingAsset { private set; get; }

  public GameSettingCharacterAsset characterSettingAsset { private set; get; }

  public GameSettingAsset defaultSettingAsset { private set; get; }

  public GameSettingData settingDataUser
  {
    get
    {
      return !((UnityEngine.Object) this.settingAsset != (UnityEngine.Object) null) ? (GameSettingData) null : this.settingAsset.GameSettingDataUser;
    }
    set => this.settingAsset.GameSettingDataUser = value;
  }

  public GameSettingKeyboard keyboardData
  {
    get
    {
      if ((UnityEngine.Object) this.settingAsset == (UnityEngine.Object) null)
        return (GameSettingKeyboard) null;
      return (UnityEngine.Object) this.settingAsset.keyboardSettingData == (UnityEngine.Object) null ? (GameSettingKeyboard) null : this.settingAsset.keyboardSettingData;
    }
  }

  public bool IsPad()
  {
    int num = Application.isMobilePlatform ? 1 : 0;
    return false;
  }

  private GameSettingAsset InitDefaultSetting(GameSettingAsset inputDefault)
  {
    DevicePerformanceLevel performanceLevel = DevicePerformanceUtil.GetDevicePerformanceLevel();
    GameSettingAsset deepCopy = inputDefault.CreateDeepCopy<GameSettingAsset>();
    if (Application.isMobilePlatform)
    {
      GameSettingGraphicsData settingGraphicsData = deepCopy.GameSettingGraphicsData;
      int num;
      switch (performanceLevel)
      {
        case DevicePerformanceLevel.Mid:
          num = 2;
          break;
        case DevicePerformanceLevel.High:
          num = 3;
          break;
        default:
          num = 1;
          break;
      }
      settingGraphicsData.GraphicsIndexUser = num;
    }
    else
    {
      GameSettingGraphicsData settingGraphicsData = deepCopy.GameSettingGraphicsData;
      int num;
      switch (performanceLevel)
      {
        case DevicePerformanceLevel.Mid:
          num = 3;
          break;
        case DevicePerformanceLevel.High:
          num = 4;
          break;
        default:
          num = 2;
          break;
      }
      settingGraphicsData.GraphicsIndexUser = num;
    }
    if (this.IsPad())
      deepCopy.GameSettingDataDefault.GameSettingGamePlay.UIRootOffset = 0;
    foreach (GameSettingGraphics gameSettingGraphics in deepCopy.GameSettingGraphicsData.GameSettingGraphicsDefault)
    {
      foreach (FieldInfo field in gameSettingGraphics.GetType().GetFields())
      {
        if (field.FieldType.IsEnum)
        {
          object obj1 = field.GetValue((object) gameSettingGraphics);
          System.Type fieldType = field.FieldType;
          Array values = Enum.GetValues(fieldType);
          int index = Array.IndexOf(values, obj1);
          string enumName1 = fieldType.GetEnumName(obj1);
          for (UIShowIfAttribute[] array = CustomAttributeExtensions.GetCustomAttributes<UIShowIfAttribute>((MemberInfo) fieldType.GetField(enumName1)).ToArray<UIShowIfAttribute>(); !UIShowIfAttribute.IsPerformanceValid(array) && index > 0; --index)
          {
            object obj2 = values.GetValue(index - 1);
            string enumName2 = fieldType.GetEnumName(obj2);
            array = CustomAttributeExtensions.GetCustomAttributes<UIShowIfAttribute>((MemberInfo) fieldType.GetField(enumName2)).ToArray<UIShowIfAttribute>();
          }
          field.SetValue((object) gameSettingGraphics, values.GetValue(index));
        }
      }
    }
    Resolution currentResolution = Screen.currentResolution;
    float num1 = (float) currentResolution.width * 1f / (float) currentResolution.height;
    Dictionary<AspectRatioType, float> dictionary = new Dictionary<AspectRatioType, float>();
    dictionary[AspectRatioType.FourToThree] = 1.33333337f;
    dictionary[AspectRatioType.SixteenToTen] = 1.6f;
    dictionary[AspectRatioType.SixteenToNine] = 1.77777779f;
    dictionary[AspectRatioType.FiveToFour] = 1.25f;
    dictionary[AspectRatioType.TwoOneNine] = 2.33333325f;
    dictionary[AspectRatioType.ThreeTwoNine] = 3.55555558f;
    float num2 = float.MaxValue;
    AspectRatioType key = AspectRatioType.FourToThree;
    foreach (KeyValuePair<AspectRatioType, float> keyValuePair in dictionary)
    {
      float num3 = Math.Abs(keyValuePair.Value - num1);
      if ((double) num3 < (double) num2)
      {
        num2 = num3;
        key = keyValuePair.Key;
      }
    }
    float num4 = float.MaxValue;
    ResolutionQualityType resolutionQualityType = ResolutionQualityType.Low;
    foreach (KeyValuePair<ResolutionQualityType, ResolutionType> keyValuePair in GameSettingGraphics.PcResolutionPreset[key])
    {
      if (keyValuePair.Value.width <= 2560 /*0x0A00*/)
      {
        int num5 = Math.Abs(keyValuePair.Value.width - currentResolution.width);
        if ((double) num5 < (double) num4)
        {
          num4 = (float) num5;
          ResolutionType resolutionType = keyValuePair.Value;
          resolutionQualityType = keyValuePair.Key;
        }
      }
    }
    for (int index = 0; index < deepCopy.GameSettingGraphicsData.GameSettingGraphicsDefault.Length; ++index)
    {
      deepCopy.GameSettingGraphicsData.GameSettingGraphicsDefault[index].ScreenMode = FullScreenMode.ExclusiveFullScreen;
      deepCopy.GameSettingGraphicsData.GameSettingGraphicsDefault[index].AspectRatio = key;
      deepCopy.GameSettingGraphicsData.GameSettingGraphicsDefault[index].ResolutionRatio = resolutionQualityType;
    }
    deepCopy.GameSettingGraphicsData.GameSettingGraphicsCustom.ScreenMode = FullScreenMode.ExclusiveFullScreen;
    deepCopy.GameSettingGraphicsData.GameSettingGraphicsCustom.AspectRatio = key;
    deepCopy.GameSettingGraphicsData.GameSettingGraphicsCustom.ResolutionRatio = resolutionQualityType;
    return deepCopy;
  }

  public void InitSetting()
  {
    if ((UnityEngine.Object) this.settingAsset != (UnityEngine.Object) null)
      return;
    SettingComponent settingComponent = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if ((UnityEngine.Object) settingComponent == (UnityEngine.Object) null)
    {
      Log.Fatal("Setting component is invalid.");
    }
    else
    {
      GameSettingManager.OnLoadSettingAssetBeforeCallBack settingAssetBefore = this.onLoadSettingAssetBefore;
      if (settingAssetBefore != null)
        settingAssetBefore();
      this.onLoadSettingAssetBefore = (GameSettingManager.OnLoadSettingAssetBeforeCallBack) null;
      this.onLoadSettingAssetAfter += (GameSettingManager.OnLoadSettingAssetAfterCallBack) (() =>
      {
        this.SetGraphicsGlobalIndex(this.settingAsset.GameSettingGraphicsData.GraphicsIndexUser);
        Singleton<QualityManager>.GetInstance().SetAntiAliasing(this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.antiAliasing);
      });
      this.onLoadSettingAssetAfter += new GameSettingManager.OnLoadSettingAssetAfterCallBack(this.Save);
      this.onLoadSettingAssetAfter += new GameSettingManager.OnLoadSettingAssetAfterCallBack(this.ExecuteOnLoadGameSettingEvents);
      this.onLoadSettingAssetAfter += new GameSettingManager.OnLoadSettingAssetAfterCallBack(this.SettingLogicalValueAffectByOther);
      ResourceManager.LoadScriptObject<GameSettingAsset>("Assets/ABResources/Data/Scriptables/GameSettingData/GameSetting.asset", (CallBack<GameSettingAsset>) (asset =>
      {
        this.defaultSettingAsset = this.InitDefaultSetting(asset);
        GameSettingAsset tempSettingAsset1;
        bool customSettingAsset = this.TryGetCustomSettingAsset(settingComponent, out tempSettingAsset1);
        this.settingAsset = customSettingAsset ? tempSettingAsset1 : this.defaultSettingAsset.DeepCopyJson<GameSettingAsset>();
        this.defaultSettingAsset.GameSettingResetFields?.TryReset();
        this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault = this.defaultSettingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault.CreateDeepCopy<GameSettingGraphics[]>();
        this.settingAsset.TryResetByPerformanceLevel();
        this.settingAsset.keyboardSettingData.CheckVersion(this.defaultSettingAsset.keyboardSettingData);
        GameSettingCharacterAsset tempSettingAsset2;
        this.characterSettingAsset = this.TryGetCustomCharacterSettingAsset(settingComponent, out tempSettingAsset2) ? tempSettingAsset2 : new GameSettingCharacterAsset();
        if (!customSettingAsset)
        {
          this.ResetAllSetting();
          int index = this.settingAsset.GameSettingGraphicsData.GraphicsIndexUser - 1;
          if (index < 0)
            index = 0;
          else if (index >= this.defaultSettingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault.Length)
            index = this.defaultSettingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault.Length - 1;
          this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.antiAliasing = this.defaultSettingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault[index].antiAliasing;
        }
        Singleton<QualityManager>.GetInstance().InitGameSetting(this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom);
        this.InitKeyoword(settingComponent);
        GlobalEvent.DispatchEvent("UpdateBindButton");
      }));
    }
  }

  private bool TryGetValue(GameSettingTag tag, int type, out object value)
  {
    value = (object) null;
    string name;
    object obj;
    switch (tag)
    {
      case GameSettingTag.Control:
        name = Enum.GetName(typeof (SettingControlType), (object) type);
        obj = (object) this.settingDataUser.GameSettingControl;
        break;
      case GameSettingTag.Sound:
        name = Enum.GetName(typeof (SettingSoundType), (object) type);
        obj = (object) this.settingDataUser.GameSettingSound;
        break;
      case GameSettingTag.Graphic:
        name = Enum.GetName(typeof (SettingGraphicType), (object) type);
        int num = Mathf.Clamp(this.settingAsset.GameSettingGraphicsData.GraphicsIndexUser, 1, 6);
        obj = num <= this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault.Length ? (object) this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault[num - 1] : (object) this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom;
        break;
      case GameSettingTag.GamePlay:
        name = Enum.GetName(typeof (SettingGmaPlayType), (object) type);
        obj = (object) this.settingDataUser.GameSettingGamePlay;
        break;
      case GameSettingTag.Notification:
        name = Enum.GetName(typeof (SettingNotificationType), (object) type);
        obj = (object) this.settingDataUser.GameSettingNotification;
        break;
      default:
        return false;
    }
    if (string.IsNullOrEmpty(name))
      return false;
    FieldInfo fieldInfo;
    if (this.settingNameToFieldInfos.TryGetValue(name, out fieldInfo))
    {
      if (fieldInfo == (FieldInfo) null)
        return false;
      value = fieldInfo.GetValue(obj);
      return true;
    }
    FieldInfo field = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public);
    this.settingNameToFieldInfos[name] = field;
    if (field == (FieldInfo) null)
      return false;
    value = field.GetValue(obj);
    return true;
  }

  public GameSettingManager.GameSettingFieldObserver ObserveSettingField(
    GameSettingTag tag,
    int type,
    Action<object> act)
  {
    if (this.settingDataUser != null)
      Cb();
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnLoadGameSettingManager", new Action(Cb2));
    return GameSettingManager.GameSettingFieldObserver.Observe(tag, type, act);

    void Cb()
    {
      object obj1;
      if (this.LogicalValues.TryGetValue((object) type, out obj1))
      {
        act(obj1);
      }
      else
      {
        object obj2;
        if (!this.TryGetValue(tag, type, out obj2))
          return;
        act(obj2);
      }
    }

    void Cb2()
    {
      Cb();
      Opsive.Shared.Events.EventHandler.UnregisterEvent("OnLoadGameSettingManager", new Action(Cb2));
    }
  }

  private void SettingLogicalValueAffectByOther()
  {
    List<(SettingControlType, object, SettingControlType, object)> valueTupleList = new List<(SettingControlType, object, SettingControlType, object)>();
    GameSettingControl control = this.settingDataUser.GameSettingControl;
    foreach ((SettingControlType settingControlType, object obj1, SettingControlType key, object obj2) in valueTupleList)
    {
      string name1 = Enum.GetName(typeof (SettingControlType), (object) settingControlType);
      if (control.GetType().GetField(name1, BindingFlags.Instance | BindingFlags.Public).GetValue((object) control).Equals(obj1))
      {
        this.LogicalValues[(object) key] = obj2;
        GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) key, obj2);
      }
      GlobalEvent.AddEvent((Enum) GameSettingTag.Control, (EventHandle) (ps =>
      {
        int p1 = (int) ps[0];
        object p2 = ps[1];
        int num = (int) settingControlType;
        if (p1 != num)
          return;
        if (p2.Equals(obj1))
        {
          this.LogicalValues[(object) key] = obj2;
          GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) key, obj2);
        }
        else
        {
          string name2 = Enum.GetName(typeof (SettingControlType), (object) key);
          object obj3 = control.GetType().GetField(name2, BindingFlags.Instance | BindingFlags.Public).GetValue((object) control);
          this.LogicalValues[(object) key] = obj3;
          GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) key, obj3);
        }
      }));
    }
  }

  private bool TryGetCustomSettingAsset(
    SettingComponent settingComponent,
    out GameSettingAsset tempSettingAsset)
  {
    tempSettingAsset = (GameSettingAsset) null;
    if (GlobalConfig.instance.reloadGameSetting)
      return false;
    string str1 = settingComponent.GetString(this.GameSettingName, "error");
    if (str1 == "error")
      return false;
    try
    {
      string[] strArray = str1.Split('|', StringSplitOptions.None);
      if (strArray.Length == 2)
      {
        string input = strArray[0];
        if (strArray[1] != this.GenerateChecksum(input))
          return false;
        string str2 = this.SimpleXorDecrypt(input, "JinZhangShu");
        tempSettingAsset = GameFramework.Utility.Json.ToObject<GameSettingAsset>(str2);
      }
    }
    catch (Exception ex)
    {
      tempSettingAsset = (GameSettingAsset) null;
      settingComponent.SetString(this.GameSettingName, "error");
      return false;
    }
    if (!((UnityEngine.Object) tempSettingAsset == (UnityEngine.Object) null) && !((UnityEngine.Object) tempSettingAsset.keyboardSettingData == (UnityEngine.Object) null))
      return true;
    settingComponent.SetString(this.GameSettingName, "error");
    return false;
  }

  private bool TryGetCustomCharacterSettingAsset(
    SettingComponent settingComponent,
    out GameSettingCharacterAsset tempSettingAsset)
  {
    tempSettingAsset = (GameSettingCharacterAsset) null;
    if (GlobalConfig.instance.reloadGameSetting)
      return false;
    string str1 = settingComponent.GetString(this.GameCharacterSettingName, "error");
    if (str1 == "error")
      return false;
    try
    {
      string[] strArray = str1.Split('|', StringSplitOptions.None);
      if (strArray.Length == 2)
      {
        string input = strArray[0];
        if (strArray[1] != this.GenerateChecksum(input))
          return false;
        string str2 = this.SimpleXorDecrypt(input, "JinZhangShu");
        tempSettingAsset = GameFramework.Utility.Json.ToObject<GameSettingCharacterAsset>(str2);
      }
    }
    catch (Exception ex)
    {
      tempSettingAsset = (GameSettingCharacterAsset) null;
      settingComponent.SetString(this.GameCharacterSettingName, "error");
      return false;
    }
    if (tempSettingAsset != null)
      return true;
    settingComponent.SetString(this.GameCharacterSettingName, "error");
    return false;
  }

  private void ExecuteOnLoadGameSettingEvents()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("OnLoadGameSettingManager");
  }

  private void ResetAllSetting()
  {
    this.settingDataUser = this.defaultSettingAsset.GameSettingDataDefault.CreateDeepCopy<GameSettingData>();
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom = this.defaultSettingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.CreateDeepCopy<GameSettingGraphics>();
    this.characterSettingAsset.ResetAll();
    this.keyboardData.ResetAll(this.defaultSettingAsset.keyboardSettingData);
  }

  public void ResetGraphicsSetting()
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom = this.defaultSettingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.CreateDeepCopy<GameSettingGraphics>();
  }

  public void ResetGraphicsIdx()
  {
    this.settingAsset.GameSettingGraphicsData.GraphicsIndexUser = this.defaultSettingAsset.GameSettingGraphicsData.GraphicsIndexUser;
  }

  public void ResetKeyboardSetting(int frameID)
  {
    if (frameID > 0)
    {
      this.characterSettingAsset.Remove(frameID);
      if (Singleton<CharacterManager>.instance.Character.frameID != frameID)
        return;
      this.ExecuteSaveEvent();
    }
    else
    {
      this.keyboardData.ResetAll(this.defaultSettingAsset.keyboardSettingData);
      this.characterSettingAsset.ResetAll();
      this.ExecuteSaveEvent();
    }
  }

  public bool TryGetControlSetting(out GameSettingControl control)
  {
    if (this.settingDataUser == null)
    {
      control = (GameSettingControl) null;
      return false;
    }
    if (this.settingDataUser.GameSettingControl == null)
    {
      control = (GameSettingControl) null;
      return false;
    }
    control = this.settingDataUser.GameSettingControl;
    return true;
  }

  public GameSettingControl GetControlSetting() => this.settingDataUser?.GameSettingControl;

  public GameSettingSound GetSoundSetting() => this.settingDataUser?.GameSettingSound;

  public GameSettingGraphicsData GetGraphicsSettingData()
  {
    return !((UnityEngine.Object) this.settingAsset != (UnityEngine.Object) null) ? (GameSettingGraphicsData) null : this.settingAsset.GameSettingGraphicsData;
  }

  public GameSettingGamePlay GetGamePlaySetting() => this.settingDataUser?.GameSettingGamePlay;

  public GameSettingNotification GetNotificationSetting()
  {
    return this.settingDataUser?.GameSettingNotification;
  }

  public int GetGamePlaySettingUIRootOffset()
  {
    if (!Application.isEditor && !Application.isMobilePlatform)
      return 0;
    GameSettingData settingDataUser = this.settingDataUser;
    return settingDataUser == null ? 0 : settingDataUser.GameSettingGamePlay.UIRootOffset;
  }

  public void SetKeyboardSetting(
    int frameID,
    SkillConfig.CustomKeyboardType type,
    int startType,
    KeyCode key1,
    KeyCode key2)
  {
    if (frameID > 0)
    {
      GameSettingAsset gameSettingAsset;
      if (this.characterSettingAsset.FrameSetting.TryGetValue(frameID, out gameSettingAsset))
      {
        gameSettingAsset.keyboardSettingData.TrySetKeyBoardSetting(type, startType, key1, key2);
      }
      else
      {
        gameSettingAsset = this.settingAsset.DeepCopyJson<GameSettingAsset>();
        gameSettingAsset.keyboardSettingData.TrySetKeyBoardSetting(type, startType, key1, key2);
        this.characterSettingAsset.FrameSetting.Add(frameID, gameSettingAsset);
      }
      if (key1 == KeyCode.None && key2 == KeyCode.None)
        this.characterSettingAsset.FrameSettingHasEmpty.Add(frameID);
      else if (gameSettingAsset.keyboardSettingData.HasEmpty())
        this.characterSettingAsset.FrameSettingHasEmpty.Add(frameID);
      else
        this.characterSettingAsset.FrameSettingHasEmpty.Remove(frameID);
      if (frameID == Singleton<CharacterManager>.instance.Character.frameID)
        this.ExecuteSaveEvent();
      else
        GlobalEvent.DispatchEvent("UpdateBindButton");
    }
    else
    {
      this.keyboardData.TrySetKeyBoardSetting(type, startType, key1, key2);
      if (key1 == KeyCode.None && key2 == KeyCode.None)
        this.characterSettingAsset.FrameSettingHasEmpty.Add(frameID);
      else if (this.keyboardData.HasEmpty())
        this.characterSettingAsset.FrameSettingHasEmpty.Add(frameID);
      else
        this.characterSettingAsset.FrameSettingHasEmpty.Remove(frameID);
      this.ExecuteSaveEvent();
    }
  }

  private void ExecuteSaveEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("UpdateBindButton");
    GlobalEvent.DispatchEvent("UpdateBindButton");
    Singleton<SkillUIManager>.instance.UpdateAbilityBindBtn();
  }

  public void ChangeFrameID(int frameID)
  {
    this.m_FrameID = frameID;
    this.ExecuteSaveEvent();
  }

  public bool TryGetKeyboardSetting(
    SkillConfig.CustomKeyboardType type,
    out GameSettingKeyboard.KeyboardSetData data)
  {
    GameSettingAsset gameSettingAsset;
    GameSettingKeyboard gameSettingKeyboard = this.m_FrameID <= 0 || !this.characterSettingAsset.FrameSetting.TryGetValue(this.m_FrameID, out gameSettingAsset) ? this.keyboardData : gameSettingAsset.keyboardSettingData;
    if (!((UnityEngine.Object) gameSettingKeyboard == (UnityEngine.Object) null))
      return gameSettingKeyboard.TryGetKeyboardSetting(type, out data);
    data = new GameSettingKeyboard.KeyboardSetData();
    return false;
  }

  public void SetTextureQuality(GraphicsQualityType type)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.TextureQuality = type;
  }

  public void SetResolutionRatio(ResolutionQualityType type)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.ResolutionRatio = type;
  }

  public void SetantiAliasing(AntiAliasingType type)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.antiAliasing = type;
    Singleton<QualityManager>.instance.SetAntiAliasing(type);
  }

  public void SetShadowQuality(ShadowQualityType type)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.ShadowQuality = type;
  }

  public void SetFps(FPSType type)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.Fps = type;
  }

  public void SetVSync(bool b)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.VSync = b;
  }

  public void SetHDR(bool boolean)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.HDR = boolean;
  }

  public void SetPostProcessing(bool boolean)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.PostProcessing = boolean;
  }

  public void SetPostProcessingLevel(PostProcessingLevel lvl)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.PostProcessingLevel = lvl;
  }

  public void SetEffectLevel(EffectLevel lvl)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.EffectLevel = lvl;
  }

  public void SetScreenJitter(bool boolean)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.ScreenJitter = boolean;
  }

  public void SetScreenMode(FullScreenMode mode)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.ScreenMode = mode;
  }

  public void SetAspectRatio(AspectRatioType type)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.AspectRatio = type;
  }

  public void SetSceneLevel(GraphicsQualityType type)
  {
    this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom.SceneLevel = type;
  }

  public void SetGraphicsIndexUser(GraphicsQualityType type)
  {
  }

  public void SetGraphicsGlobalIndex(int value)
  {
    value = Mathf.Clamp(value, 1, 6);
    this.settingAsset.GameSettingGraphicsData.GraphicsIndexUser = value;
    GameSettingGraphics gameSettingGraphics = value <= this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault.Length ? this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsDefault[value - 1] : this.settingAsset.GameSettingGraphicsData.GameSettingGraphicsCustom;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.GraphicGlobal, (object) value);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.TextureQuality, (object) gameSettingGraphics.TextureQuality);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.ResolutionRatio, (object) gameSettingGraphics.ResolutionRatio, (object) gameSettingGraphics.AspectRatio);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.ShadowQuality, (object) gameSettingGraphics.ShadowQuality);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.FPS, (object) gameSettingGraphics.Fps);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.HDR, (object) gameSettingGraphics.HDR);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.ScreenJitter, (object) gameSettingGraphics.ScreenJitter);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.Msaa, (object) gameSettingGraphics.antiAliasing);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.FullScreen, (object) gameSettingGraphics.ScreenMode);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.VSync, (object) gameSettingGraphics.VSync);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.EffectLevel, (object) gameSettingGraphics.EffectLevel);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.SceneLevel, (object) gameSettingGraphics.SceneLevel);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.PostProcessingLevel, (object) gameSettingGraphics.PostProcessingLevel);
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Graphic, (object) SettingGraphicType.PostProcessing, (object) gameSettingGraphics.PostProcessing);
  }

  public void Save()
  {
    SettingComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Setting component is invalid.");
    }
    else
    {
      component.TryRemoveSetting("GameSetting20250122");
      string json1 = GameFramework.Utility.Json.ToJson((object) this.settingAsset);
      this.SetString(component, this.GameSettingName, json1);
      if (this.characterSettingAsset != null)
      {
        string json2 = GameFramework.Utility.Json.ToJson((object) this.characterSettingAsset);
        this.SetString(component, this.GameCharacterSettingName, json2);
      }
      component.Save();
    }
  }

  private void SetString(SettingComponent settingComponent, string name, string input)
  {
    string input1 = this.SimpleXorEncrypt(input, "JinZhangShu");
    string checksum = this.GenerateChecksum(input1);
    settingComponent.SetString(name, $"{input1}|{checksum}");
  }

  public void RunWithSettingLoaded(Action action)
  {
    if (this.settingDataUser == null)
    {
      this.onLoadSettingAssetAfter += (GameSettingManager.OnLoadSettingAssetAfterCallBack) (() =>
      {
        Action action1 = action;
        if (action1 == null)
          return;
        action1();
      });
    }
    else
    {
      Action action2 = action;
      if (action2 == null)
        return;
      action2();
    }
  }

  private string SimpleXorEncrypt(string input, string key)
  {
    char[] charArray1 = input.ToCharArray();
    char[] charArray2 = key.ToCharArray();
    for (int index = 0; index < charArray1.Length; ++index)
      charArray1[index] = (char) ((uint) charArray1[index] ^ (uint) charArray2[index % charArray2.Length]);
    return Convert.ToBase64String(Encoding.UTF8.GetBytes(new string(charArray1)));
  }

  private string GenerateChecksum(string input)
  {
    using (MD5 md5 = MD5.Create())
      return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(input + "MadeInChina"))).Replace("-", "").Substring(0, 8);
  }

  private string SimpleXorDecrypt(string input, string key)
  {
    char[] charArray1 = Encoding.UTF8.GetString(Convert.FromBase64String(input)).ToCharArray();
    char[] charArray2 = key.ToCharArray();
    for (int index = 0; index < charArray1.Length; ++index)
      charArray1[index] = (char) ((uint) charArray1[index] ^ (uint) charArray2[index % charArray2.Length]);
    return new string(charArray1);
  }

  public void SetJoystickType(JoystickType value)
  {
    this.settingDataUser.GameSettingControl.JoystickType = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.JoystickType, (object) value);
  }

  public void SetGlobalSensitivity(GlobalSensitiveType value)
  {
    this.settingDataUser.GameSettingControl.GlobalSensitivity = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GlobalSensitivity, (object) value);
  }

  public void SetVerticalSensitiveScale(int value)
  {
    this.settingDataUser.GameSettingControl.VerticalSensitiveScale = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.VerticalSensitiveScale, (object) value);
  }

  public void SetCameraSensitive(int value)
  {
    this.settingDataUser.GameSettingControl.CameraSensitive = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.CameraSensitive, (object) value);
  }

  public void SetCameraSensitiveFocus(int value)
  {
    this.settingDataUser.GameSettingControl.CameraSensitiveFocus = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.CameraSensitiveFocus, (object) value);
  }

  public void SetCameraSensitiveSniperFocus2half(int value)
  {
    this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus2half = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.CameraSensitiveSniperFocus2half, (object) value);
  }

  public void SetCameraSensitiveSniperFocus3(int value)
  {
    this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus3 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.CameraSensitiveSniperFocus3, (object) value);
  }

  public void SetCameraSensitiveSniperFocus4(int value)
  {
    this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus4 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.CameraSensitiveSniperFocus4, (object) value);
  }

  public void SetCameraSensitiveSniperFocus6(int value)
  {
    this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus6 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.CameraSensitiveSniperFocus6, (object) value);
  }

  public void SetFireSensitive(int value)
  {
    this.settingDataUser.GameSettingControl.FireSensitive = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.FireSensitive, (object) value);
  }

  public void SetFireSensitiveFocus(int value)
  {
    this.settingDataUser.GameSettingControl.FireSensitiveFocus = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.FireSensitiveFocus, (object) value);
  }

  public void SetSniperFireSensitiveFocus2half(int value)
  {
    this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus2half = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.SniperFireSensitiveFocus2half, (object) value);
  }

  public void SetSniperFireSensitiveFocus3(int value)
  {
    this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus3 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.SniperFireSensitiveFocus3, (object) value);
  }

  public void SetSniperFireSensitiveFocus4(int value)
  {
    this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus4 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.SniperFireSensitiveFocus4, (object) value);
  }

  public void SetSniperFireSensitiveFocus6(int value)
  {
    this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus6 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.SniperFireSensitiveFocus6, (object) value);
  }

  public void SetAccelerateType(AccelerateType value)
  {
    this.settingDataUser.GameSettingControl.AccelerateType = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.AccelerateType, (object) value);
  }

  public void SetHorizontalAccAmplitude(int value)
  {
    this.settingDataUser.GameSettingControl.HorizontalAccAmplitude = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.HorizontalAccAmplitude, (object) value);
  }

  public void SetGyroOpen(bool value)
  {
    this.settingDataUser.GameSettingControl.GyroOpen = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroOpen, (object) value);
  }

  public void SetGyroHorizontalReverse(bool value)
  {
    this.settingDataUser.GameSettingControl.GyroHorizontalReverse = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroHorizontalReverse, (object) value);
  }

  public void SetGyroVerticalReverse(bool value)
  {
    this.settingDataUser.GameSettingControl.GyroVerticalReverse = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroVerticalReverse, (object) value);
  }

  public void SetGyroSensitive(int value)
  {
    this.settingDataUser.GameSettingControl.GyroSensitive = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroSensitive, (object) value);
  }

  public void SetGyroSensitiveFocus(int value)
  {
    this.settingDataUser.GameSettingControl.GyroSensitiveFocus = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroSensitiveFocus, (object) value);
  }

  public void SetGyroSensitiveSniperFocus2half(int value)
  {
    this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus2half = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroSensitiveSniperFocus2half, (object) value);
  }

  public void SetGyroSensitiveSniperFocus3(int value)
  {
    this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus3 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroSensitiveSniperFocus3, (object) value);
  }

  public void SetGyroSensitiveSniperFocus4(int value)
  {
    this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus4 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroSensitiveSniperFocus4, (object) value);
  }

  public void SetGyroSensitiveSniperFocus6(int value)
  {
    this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus6 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroSensitiveSniperFocus6, (object) value);
  }

  public void SetGyroFireSensitive(int value)
  {
    this.settingDataUser.GameSettingControl.GyroFireSensitive = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroFireSensitive, (object) value);
  }

  public void SetGyroFireSensitiveFocus(int value)
  {
    this.settingDataUser.GameSettingControl.GyroFireSensitiveFocus = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroFireSensitiveFocus, (object) value);
  }

  public void SetGyroFireSensitiveSniperFocus2half(int value)
  {
    this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus2half = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroFireSensitiveSniperFocus2half, (object) value);
  }

  public void SetGyroFireSensitiveSniperFocus3(int value)
  {
    this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus3 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroFireSensitiveSniperFocus3, (object) value);
  }

  public void SetGyroFireSensitiveSniperFocus4(int value)
  {
    this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus4 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroFireSensitiveSniperFocus4, (object) value);
  }

  public void SetGyroFireSensitiveSniperFocus6(int value)
  {
    this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus6 = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroFireSensitiveSniperFocus6, (object) value);
  }

  public void SetGyroVerticalSensitiveScale(int value)
  {
    this.settingDataUser.GameSettingControl.GyroVerticalSensitiveScale = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.GyroVerticalSensitiveScale, (object) value);
  }

  public void SetClickFocus(bool value)
  {
    this.settingDataUser.GameSettingControl.ClickFocus = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.ClickFocus, (object) value);
  }

  public void SetAutoExitFocusBySkill(bool value)
  {
    this.settingDataUser.GameSettingControl.AutoExitFocusBySkill = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.AutoExitFocusBySkill, (object) value);
  }

  public void SetAutoExitFocusBySniper(bool value)
  {
    this.settingDataUser.GameSettingControl.AutoExitFocusBySniper = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.AutoExitFocusBySniper, (object) value);
  }

  public void SetChargeType(ChargeType value)
  {
    this.settingDataUser.GameSettingControl.ChargeType = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.ChargeType, (object) value);
  }

  public void SetClickFocusMobileType(ClickFocusMobileType value)
  {
    this.settingDataUser.GameSettingControl.ClickFocusMobileType = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.ClickFocusMobileType, (object) value);
  }

  public void SetClickFocusMobileMode(ClickFocusMobileMode value)
  {
    this.settingDataUser.GameSettingControl.ClickFocusMobileMode = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.ClickFocusMobileMode, (object) value);
  }

  public void SetAutoFire(bool value)
  {
    this.settingDataUser.GameSettingControl.AutoFire = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.AutoFire, (object) value);
  }

  public void SetInteractionAutoFire(bool value)
  {
    this.settingDataUser.GameSettingControl.InteractionAutoFire = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.InteractionAutoFire, (object) value);
  }

  public void SetFocusStateAutoFire(bool value)
  {
    this.settingDataUser.GameSettingControl.FocusStateAutoFire = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.FocusStateAutoFire, (object) value);
  }

  public void SetSniperFocusStateAutoFire(bool value)
  {
    this.settingDataUser.GameSettingControl.SniperFocusStateAutoFire = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.SniperFocusStateAutoFire, (object) value);
  }

  public void SetChargeShootAutoFire(bool value)
  {
    this.settingDataUser.GameSettingControl.ChargeShootAutoFire = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.ChargeShootAutoFire, (object) value);
  }

  public void SetAimAssistType(AimAssistType value)
  {
    this.settingDataUser.GameSettingControl.AimAssistType = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.AimAssistType, (object) value);
  }

  public void SetAimAssistDampType(AimAssistDampType value)
  {
    this.settingDataUser.GameSettingControl.AimAssistDampType = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.AimAssistDampType, (object) value);
  }

  public void SetAimAssistFireAdsorbType(AimAssistFireAdsorbType value)
  {
    this.settingDataUser.GameSettingControl.AimAssistFireAdsorbType = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Control, (object) SettingControlType.AimAssistFireAdsorbType, (object) value);
  }

  public void SetMainVolume(int value)
  {
    this.settingDataUser.GameSettingSound.MainVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.MainVolume, (object) value);
  }

  public void SetBGMVolume(int value)
  {
    this.settingDataUser.GameSettingSound.BGMVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.BGMVolume, (object) value);
  }

  public void SetSoundEffectVolume(int value)
  {
    this.settingDataUser.GameSettingSound.SoundEffectVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.SoundEffectVolume, (object) value);
  }

  public void SetDialogueVolume(int value)
  {
    this.settingDataUser.GameSettingSound.DialogueVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.DialogueVolume, (object) value);
  }

  public void SetCutsceneVolume(int value)
  {
    this.settingDataUser.GameSettingSound.CutsceneVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.CutsceneVolume, (object) value);
  }

  public void SetUIVolume(int value)
  {
    this.settingDataUser.GameSettingSound.UIVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.UIVolume, (object) value);
  }

  public void SetAmbVolume(int value)
  {
    this.settingDataUser.GameSettingSound.AmbVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.AmbVolume, (object) value);
  }

  public void SetMicVolume(int value)
  {
    this.settingDataUser.GameSettingSound.MicVolume = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.MicVolume, (object) value);
  }

  public void SetJoystickLanguage(JoystickLanguageType value)
  {
    this.settingDataUser.GameSettingSound.JoystickLanguage = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Sound, (object) SettingSoundType.JoystickLanguage, (object) value);
  }

  public void SetUIRootOffset(int value)
  {
    this.settingDataUser.GameSettingGamePlay.UIRootOffset = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.UIRootOffset, (object) value);
  }

  public void SetIsShowTimeline(bool value)
  {
    this.settingDataUser.GameSettingGamePlay.IsShowTimeline = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.IsShowTimeline, (object) value);
  }

  public void SetDamageTextSize(DamageSizeType value)
  {
    this.settingDataUser.GameSettingGamePlay.DamageTextSize = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.DamageTextSize, (object) value);
  }

  public void SetDamageTextMerge(DamageTextMergeType value)
  {
    this.settingDataUser.GameSettingGamePlay.DamageTextMerge = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.DamageTextMerge, (object) value);
  }

  public void SetIsShowEnemyHp(bool value)
  {
    this.settingDataUser.GameSettingGamePlay.IsShowEnemyHp = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.IsShowEnemyHp, (object) value);
  }

  public void SetHideSelfEffect(bool value)
  {
    this.settingDataUser.GameSettingGamePlay.HideSelfEffect = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.HideSelfEffect, (object) value);
  }

  public void SetHideOtherPlayerEffect(bool value)
  {
    this.settingDataUser.GameSettingGamePlay.HideOtherPlayerEffect = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.HideOtherPlayerEffect, (object) value);
  }

  public void SetHideBeHitEffect(bool value)
  {
    this.settingDataUser.GameSettingGamePlay.HideBeHitEffect = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.HideBeHitEffect, (object) value);
  }

  public void SetHideMapIconUnderA(bool value)
  {
    this.settingDataUser.GameSettingGamePlay.HideMapIconUnderA = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.HideMapIconUnderA, (object) value);
  }

  public void SetHideSelfTitle(bool value)
  {
    this.settingDataUser.GameSettingGamePlay.HideSelfTitle = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.GamePlay, (object) SettingGmaPlayType.HideSelfTitle, (object) value);
  }

  public void SetTeamInviteNotification(TeamInvite value)
  {
    this.settingDataUser.GameSettingNotification.TeamInviteNotification = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Notification, (object) SettingNotificationType.TeamInviteNotification, (object) value);
  }

  public void SetTeamJoinNotification(TeamJoin value)
  {
    this.settingDataUser.GameSettingNotification.TeamJoinNotification = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Notification, (object) SettingNotificationType.TeamJoinNotification, (object) value);
  }

  public void SetFriendRequestNotification(bool value)
  {
    this.settingDataUser.GameSettingNotification.FriendRequestNotification = value;
    GlobalEvent.DispatchEvent((Enum) GameSettingTag.Notification, (object) SettingNotificationType.FriendRequestNotification, (object) value);
  }

  public void ResetControlSetting()
  {
    if (this.settingDataUser.GameSettingControl.JoystickType != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.JoystickType)
      this.SetJoystickType(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.JoystickType);
    if (this.settingDataUser.GameSettingControl.GlobalSensitivity != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GlobalSensitivity)
      this.SetGlobalSensitivity(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GlobalSensitivity);
    if (this.settingDataUser.GameSettingControl.VerticalSensitiveScale != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.VerticalSensitiveScale)
      this.SetVerticalSensitiveScale(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.VerticalSensitiveScale);
    if (this.settingDataUser.GameSettingControl.CameraSensitive != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitive)
      this.SetCameraSensitive(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitive);
    if (this.settingDataUser.GameSettingControl.CameraSensitiveFocus != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveFocus)
      this.SetCameraSensitiveFocus(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveFocus);
    if (this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus2half != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus2half)
      this.SetCameraSensitiveSniperFocus2half(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus2half);
    if (this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus3 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus3)
      this.SetCameraSensitiveSniperFocus3(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus3);
    if (this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus4 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus4)
      this.SetCameraSensitiveSniperFocus4(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus4);
    if (this.settingDataUser.GameSettingControl.CameraSensitiveSniperFocus6 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus6)
      this.SetCameraSensitiveSniperFocus6(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CameraSensitiveSniperFocus6);
    if (this.settingDataUser.GameSettingControl.FireSensitive != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.FireSensitive)
      this.SetFireSensitive(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.FireSensitive);
    if (this.settingDataUser.GameSettingControl.FireSensitiveFocus != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.FireSensitiveFocus)
      this.SetFireSensitiveFocus(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.FireSensitiveFocus);
    if (this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus2half != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus2half)
      this.SetSniperFireSensitiveFocus2half(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus2half);
    if (this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus3 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus3)
      this.SetSniperFireSensitiveFocus3(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus3);
    if (this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus4 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus4)
      this.SetSniperFireSensitiveFocus4(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus4);
    if (this.settingDataUser.GameSettingControl.SniperFireSensitiveFocus6 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus6)
      this.SetSniperFireSensitiveFocus6(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFireSensitiveFocus6);
    if (this.settingDataUser.GameSettingControl.AccelerateType != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AccelerateType)
      this.SetAccelerateType(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AccelerateType);
    if (this.settingDataUser.GameSettingControl.HorizontalAccAmplitude != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.HorizontalAccAmplitude)
      this.SetHorizontalAccAmplitude(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.HorizontalAccAmplitude);
    if (this.settingDataUser.GameSettingControl.GyroOpen != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroOpen)
      this.SetGyroOpen(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroOpen);
    if (this.settingDataUser.GameSettingControl.GyroHorizontalReverse != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroHorizontalReverse)
      this.SetGyroHorizontalReverse(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroHorizontalReverse);
    if (this.settingDataUser.GameSettingControl.GyroVerticalReverse != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroVerticalReverse)
      this.SetGyroVerticalReverse(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroVerticalReverse);
    if (this.settingDataUser.GameSettingControl.GyroSensitive != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitive)
      this.SetGyroSensitive(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitive);
    if (this.settingDataUser.GameSettingControl.GyroSensitiveFocus != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveFocus)
      this.SetGyroSensitiveFocus(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveFocus);
    if (this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus2half != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus2half)
      this.SetGyroSensitiveSniperFocus2half(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus2half);
    if (this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus3 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus3)
      this.SetGyroSensitiveSniperFocus3(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus3);
    if (this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus4 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus4)
      this.SetGyroSensitiveSniperFocus4(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus4);
    if (this.settingDataUser.GameSettingControl.GyroSensitiveSniperFocus6 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus6)
      this.SetGyroSensitiveSniperFocus6(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroSensitiveSniperFocus6);
    if (this.settingDataUser.GameSettingControl.GyroFireSensitive != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitive)
      this.SetGyroFireSensitive(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitive);
    if (this.settingDataUser.GameSettingControl.GyroFireSensitiveFocus != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveFocus)
      this.SetGyroFireSensitiveFocus(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveFocus);
    if (this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus2half != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus2half)
      this.SetGyroFireSensitiveSniperFocus2half(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus2half);
    if (this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus3 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus3)
      this.SetGyroFireSensitiveSniperFocus3(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus3);
    if (this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus4 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus4)
      this.SetGyroFireSensitiveSniperFocus4(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus4);
    if (this.settingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus6 != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus6)
      this.SetGyroFireSensitiveSniperFocus6(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus6);
    if (this.settingDataUser.GameSettingControl.GyroVerticalSensitiveScale != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroVerticalSensitiveScale)
      this.SetGyroVerticalSensitiveScale(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.GyroVerticalSensitiveScale);
    if (this.settingDataUser.GameSettingControl.ClickFocus != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ClickFocus)
      this.SetClickFocus(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ClickFocus);
    if (this.settingDataUser.GameSettingControl.AutoExitFocusBySkill != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AutoExitFocusBySkill)
      this.SetAutoExitFocusBySkill(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AutoExitFocusBySkill);
    if (this.settingDataUser.GameSettingControl.AutoExitFocusBySniper != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AutoExitFocusBySniper)
      this.SetAutoExitFocusBySniper(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AutoExitFocusBySniper);
    if (this.settingDataUser.GameSettingControl.ChargeType != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ChargeType)
      this.SetChargeType(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ChargeType);
    if (this.settingDataUser.GameSettingControl.ClickFocusMobileType != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ClickFocusMobileType)
      this.SetClickFocusMobileType(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ClickFocusMobileType);
    if (this.settingDataUser.GameSettingControl.ClickFocusMobileMode != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ClickFocusMobileMode)
      this.SetClickFocusMobileMode(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ClickFocusMobileMode);
    if (this.settingDataUser.GameSettingControl.AutoFire != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AutoFire)
      this.SetAutoFire(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AutoFire);
    if (this.settingDataUser.GameSettingControl.InteractionAutoFire != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.InteractionAutoFire)
      this.SetInteractionAutoFire(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.InteractionAutoFire);
    if (this.settingDataUser.GameSettingControl.FocusStateAutoFire != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.FocusStateAutoFire)
      this.SetFocusStateAutoFire(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.FocusStateAutoFire);
    if (this.settingDataUser.GameSettingControl.SniperFocusStateAutoFire != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFocusStateAutoFire)
      this.SetSniperFocusStateAutoFire(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.SniperFocusStateAutoFire);
    if (this.settingDataUser.GameSettingControl.ChargeShootAutoFire != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ChargeShootAutoFire)
      this.SetChargeShootAutoFire(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.ChargeShootAutoFire);
    if (this.settingDataUser.GameSettingControl.AimAssistType != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AimAssistType)
      this.SetAimAssistType(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AimAssistType);
    if (this.settingDataUser.GameSettingControl.AimAssistDampType != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AimAssistDampType)
      this.SetAimAssistDampType(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AimAssistDampType);
    if (this.settingDataUser.GameSettingControl.AimAssistFireAdsorbType != this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AimAssistFireAdsorbType)
      this.SetAimAssistFireAdsorbType(this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.AimAssistFireAdsorbType);
    this.settingDataUser.GameSettingControl = this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl.CreateDeepCopy<GameSettingControl>();
  }

  public void ResetSoundSetting()
  {
    if (this.settingDataUser.GameSettingSound.MainVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.MainVolume)
      this.SetMainVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.MainVolume);
    if (this.settingDataUser.GameSettingSound.BGMVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.BGMVolume)
      this.SetBGMVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.BGMVolume);
    if (this.settingDataUser.GameSettingSound.SoundEffectVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.SoundEffectVolume)
      this.SetSoundEffectVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.SoundEffectVolume);
    if (this.settingDataUser.GameSettingSound.DialogueVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.DialogueVolume)
      this.SetDialogueVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.DialogueVolume);
    if (this.settingDataUser.GameSettingSound.CutsceneVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.CutsceneVolume)
      this.SetCutsceneVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.CutsceneVolume);
    if (this.settingDataUser.GameSettingSound.UIVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.UIVolume)
      this.SetUIVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.UIVolume);
    if (this.settingDataUser.GameSettingSound.AmbVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.AmbVolume)
      this.SetAmbVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.AmbVolume);
    if (this.settingDataUser.GameSettingSound.MicVolume != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.MicVolume)
      this.SetMicVolume(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.MicVolume);
    if (this.settingDataUser.GameSettingSound.JoystickLanguage != this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.JoystickLanguage)
      this.SetJoystickLanguage(this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.JoystickLanguage);
    this.settingDataUser.GameSettingSound = this.defaultSettingAsset.GameSettingDataDefault.GameSettingSound.CreateDeepCopy<GameSettingSound>();
  }

  public void ResetGamePlaySetting()
  {
    if (this.settingDataUser.GameSettingGamePlay.UIRootOffset != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.UIRootOffset)
      this.SetUIRootOffset(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.UIRootOffset);
    if (this.settingDataUser.GameSettingGamePlay.IsShowTimeline != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.IsShowTimeline)
      this.SetIsShowTimeline(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.IsShowTimeline);
    if (this.settingDataUser.GameSettingGamePlay.DamageTextSize != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.DamageTextSize)
      this.SetDamageTextSize(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.DamageTextSize);
    if (this.settingDataUser.GameSettingGamePlay.DamageTextMerge != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.DamageTextMerge)
      this.SetDamageTextMerge(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.DamageTextMerge);
    if (this.settingDataUser.GameSettingGamePlay.IsShowEnemyHp != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.IsShowEnemyHp)
      this.SetIsShowEnemyHp(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.IsShowEnemyHp);
    if (this.settingDataUser.GameSettingGamePlay.HideSelfEffect != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideSelfEffect)
      this.SetHideSelfEffect(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideSelfEffect);
    if (this.settingDataUser.GameSettingGamePlay.HideOtherPlayerEffect != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideOtherPlayerEffect)
      this.SetHideOtherPlayerEffect(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideOtherPlayerEffect);
    if (this.settingDataUser.GameSettingGamePlay.HideBeHitEffect != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideBeHitEffect)
      this.SetHideBeHitEffect(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideBeHitEffect);
    if (this.settingDataUser.GameSettingGamePlay.HideMapIconUnderA != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideMapIconUnderA)
      this.SetHideMapIconUnderA(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideMapIconUnderA);
    if (this.settingDataUser.GameSettingGamePlay.HideSelfTitle != this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideSelfTitle)
      this.SetHideSelfTitle(this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.HideSelfTitle);
    this.settingDataUser.GameSettingGamePlay = this.defaultSettingAsset.GameSettingDataDefault.GameSettingGamePlay.CreateDeepCopy<GameSettingGamePlay>();
  }

  public void ResetNotificationSetting()
  {
    if (this.settingDataUser.GameSettingNotification.TeamInviteNotification != this.defaultSettingAsset.GameSettingDataDefault.GameSettingNotification.TeamInviteNotification)
      this.SetTeamInviteNotification(this.defaultSettingAsset.GameSettingDataDefault.GameSettingNotification.TeamInviteNotification);
    if (this.settingDataUser.GameSettingNotification.TeamJoinNotification != this.defaultSettingAsset.GameSettingDataDefault.GameSettingNotification.TeamJoinNotification)
      this.SetTeamJoinNotification(this.defaultSettingAsset.GameSettingDataDefault.GameSettingNotification.TeamJoinNotification);
    if (this.settingDataUser.GameSettingNotification.FriendRequestNotification != this.defaultSettingAsset.GameSettingDataDefault.GameSettingNotification.FriendRequestNotification)
      this.SetFriendRequestNotification(this.defaultSettingAsset.GameSettingDataDefault.GameSettingNotification.FriendRequestNotification);
    this.settingDataUser.GameSettingNotification = this.defaultSettingAsset.GameSettingDataDefault.GameSettingNotification.CreateDeepCopy<GameSettingNotification>();
  }

  public GameSettingKeyword keywordDataAsset { private set; get; }

  public SingleKeywordData userDefinedKeyword { private set; get; }

  public SingleKeywordData defaultDefinedKeyword { private set; get; }

  public SingleKeywordData threeFingerDefinedKeyword { private set; get; }

  public SingleKeywordData fourFingerDefinedKeyword { private set; get; }

  public int keywordSelectIndex { private set; get; }

  private void InitKeyoword(SettingComponent settingComponent)
  {
    this.LoadGameSettingKeyword(settingComponent);
  }

  private void LoadGameSettingKeyword(SettingComponent settingComponent)
  {
    ResourceManager.LoadScriptObject<GameSettingKeyword>("Assets/ABResources/Data/Scriptables/GameSettingData/GameSettingKeyword.asset", (CallBack<GameSettingKeyword>) (asset =>
    {
      this.keywordDataAsset = asset;
      this.SetRecordKeywordData(settingComponent, this.keywordDataAsset);
      GameSettingManager.OnLoadSettingAssetAfterCallBack settingAssetAfter = this.onLoadSettingAssetAfter;
      if (settingAssetAfter != null)
        settingAssetAfter();
      this.onLoadSettingAssetAfter = (GameSettingManager.OnLoadSettingAssetAfterCallBack) null;
    }));
  }

  private void SetRecordKeywordData(SettingComponent settingComponent, GameSettingKeyword keyword)
  {
    int intRecordConfig = this.GetIntRecordConfig(settingComponent, "KeywordVersion");
    bool versionChange = intRecordConfig < keyword.resetVer;
    if (versionChange)
    {
      settingComponent.SetInt(this.GetSaveKeyByNetType("KeywordVersion"), keyword.resetVer);
      this.keywordSelectIndex = 0;
    }
    else
      this.keywordSelectIndex = this.GetIntRecordConfig(settingComponent, "KeywordIndex");
    this.SetRecordKeywordData(settingComponent, intRecordConfig, versionChange);
    settingComponent.Save();
  }

  private void SetRecordKeywordData(
    SettingComponent settingComponent,
    int recVersion,
    bool versionChange)
  {
    string stringRecordConfig1 = this.GetStringRecordConfig(settingComponent, "DefinedKeywordName");
    if (stringRecordConfig1.StringIsNull())
    {
      this.userDefinedKeyword = (SingleKeywordData) null;
    }
    else
    {
      this.userDefinedKeyword = GameFramework.Utility.Json.ToObject<SingleKeywordData>(stringRecordConfig1);
      if (this.userDefinedKeyword != null & versionChange)
        this.CheckUserDefinedKeyword(this.userDefinedKeyword, 0, "DefinedKeywordName", recVersion);
    }
    string stringRecordConfig2 = this.GetStringRecordConfig(settingComponent, "DefaultKeywordName");
    if (stringRecordConfig2.StringIsNull())
    {
      this.defaultDefinedKeyword = (SingleKeywordData) null;
    }
    else
    {
      this.defaultDefinedKeyword = GameFramework.Utility.Json.ToObject<SingleKeywordData>(stringRecordConfig2);
      if (this.defaultDefinedKeyword != null & versionChange)
        this.CheckUserDefinedKeyword(this.defaultDefinedKeyword, 0, "DefinedKeywordName", recVersion);
    }
    string stringRecordConfig3 = this.GetStringRecordConfig(settingComponent, "ThreeFingerKeywordName");
    if (stringRecordConfig3.StringIsNull())
    {
      this.threeFingerDefinedKeyword = (SingleKeywordData) null;
    }
    else
    {
      this.threeFingerDefinedKeyword = GameFramework.Utility.Json.ToObject<SingleKeywordData>(stringRecordConfig3);
      if (this.threeFingerDefinedKeyword != null & versionChange)
        this.CheckUserDefinedKeyword(this.threeFingerDefinedKeyword, 1, "ThreeFingerKeywordName", recVersion);
    }
    string stringRecordConfig4 = this.GetStringRecordConfig(settingComponent, "FourFingerKeywordName");
    if (stringRecordConfig4.StringIsNull())
    {
      this.fourFingerDefinedKeyword = (SingleKeywordData) null;
    }
    else
    {
      this.fourFingerDefinedKeyword = GameFramework.Utility.Json.ToObject<SingleKeywordData>(stringRecordConfig4);
      if (!(this.fourFingerDefinedKeyword != null & versionChange))
        return;
      LogManager.LogError("[测试按键重置问题] versionChange  threeFingerDefinedKeyword");
      this.CheckUserDefinedKeyword(this.fourFingerDefinedKeyword, 2, "FourFingerKeywordName", recVersion);
    }
  }

  private string GetStringRecordConfig(SettingComponent settingComponent, string defaultkey)
  {
    string saveKeyByNetType = this.GetSaveKeyByNetType(defaultkey);
    string str = settingComponent.GetString(saveKeyByNetType, "");
    if (str.StringIsNull())
      str = settingComponent.GetString(defaultkey, "");
    return str;
  }

  private bool BtnIsResetToDefault(KeywordBtnType btnType, int recVersion)
  {
    Dictionary<KeywordBtnType, int> dictionary = !Application.isMobilePlatform ? this.keywordDataAsset.pcResetBtnDict : this.keywordDataAsset.mobileResetBtnDict;
    int num;
    return !((UnityEngine.Object) this.keywordDataAsset == (UnityEngine.Object) null) && dictionary != null && dictionary.Count > 0 && dictionary.TryGetValue(btnType, out num) && num > recVersion;
  }

  private int GetIntRecordConfig(SettingComponent settingComponent, string key)
  {
    string saveKeyByNetType = this.GetSaveKeyByNetType(key);
    return settingComponent.GetInt(saveKeyByNetType, 0);
  }

  private void RmvRecordConfig(SettingComponent settingComponent, string defaultkey)
  {
    string saveKeyByNetType = this.GetSaveKeyByNetType(defaultkey);
    settingComponent.TryRemoveSetting(defaultkey);
    settingComponent.TryRemoveSetting(saveKeyByNetType);
  }

  private void CheckUserDefinedKeyword(
    SingleKeywordData keywordData,
    int index,
    string saveKey,
    int recVersion)
  {
    SingleKeywordData keywordAsset = this.GetKeywordAsset(index);
    if (keywordAsset == null || keywordData.keywordDict == null)
      return;
    bool flag = false;
    foreach (KeyValuePair<KeywordBtnType, SingleKeywordData.KeywordSetData> keyValuePair in keywordAsset.keywordDict)
    {
      if (!keywordData.keywordDict.ContainsKey(keyValuePair.Key))
      {
        flag = true;
        keywordData.keywordDict[keyValuePair.Key] = keyValuePair.Value;
      }
      else if (this.BtnIsResetToDefault(keyValuePair.Key, recVersion))
      {
        flag = true;
        keywordData.keywordDict[keyValuePair.Key] = keyValuePair.Value;
      }
    }
    List<KeywordBtnType> keywordBtnTypeList = (List<KeywordBtnType>) null;
    foreach (KeyValuePair<KeywordBtnType, SingleKeywordData.KeywordSetData> keyValuePair in keywordData.keywordDict)
    {
      if (!keywordAsset.keywordDict.ContainsKey(keyValuePair.Key))
      {
        flag = true;
        if (keywordBtnTypeList == null)
          keywordBtnTypeList = new List<KeywordBtnType>();
        keywordBtnTypeList.Add(keyValuePair.Key);
      }
    }
    if (!LinqExtensions.IsNullOrEmpty<KeywordBtnType>((IList<KeywordBtnType>) keywordBtnTypeList))
    {
      foreach (KeywordBtnType key in keywordBtnTypeList)
        keywordData.keywordDict.Remove(key);
    }
    keywordBtnTypeList?.Clear();
    if (!flag)
      return;
    this.SaveDefinedKeyword(saveKey, keywordData);
  }

  public SingleKeywordData GetKeywordSetData(int index)
  {
    List<SingleKeywordData> singleKeywordDataList = (List<SingleKeywordData>) null;
    if (Application.isMobilePlatform)
      singleKeywordDataList = this.keywordDataAsset.mobileDefaultConfigs;
    else if (singleKeywordDataList == null)
      singleKeywordDataList = this.keywordDataAsset.pcDefaultConfigs;
    if (singleKeywordDataList.Count <= 0)
      singleKeywordDataList.Add(new SingleKeywordData());
    switch (index)
    {
      case -1:
        if (this.userDefinedKeyword == null)
        {
          if (singleKeywordDataList.Count >= 3)
            return singleKeywordDataList[2].CreateDeepCopy<SingleKeywordData>();
          this.userDefinedKeyword = singleKeywordDataList[0].CreateDeepCopy<SingleKeywordData>();
        }
        return this.userDefinedKeyword;
      case 0:
        if (this.defaultDefinedKeyword == null)
          this.defaultDefinedKeyword = singleKeywordDataList[0].CreateDeepCopy<SingleKeywordData>();
        return this.defaultDefinedKeyword;
      case 1:
        if (this.threeFingerDefinedKeyword == null)
        {
          int index1 = singleKeywordDataList.Count > 1 ? 1 : 0;
          this.threeFingerDefinedKeyword = singleKeywordDataList[index1].CreateDeepCopy<SingleKeywordData>();
        }
        return this.threeFingerDefinedKeyword;
      case 2:
        if (this.fourFingerDefinedKeyword == null)
        {
          int index2 = singleKeywordDataList.Count > 2 ? 2 : 0;
          this.fourFingerDefinedKeyword = singleKeywordDataList[index2].CreateDeepCopy<SingleKeywordData>();
        }
        return this.fourFingerDefinedKeyword;
      default:
        LogManager.LogError($"键位设置中没有配置第{index + 1}套设置，返回null");
        return (SingleKeywordData) null;
    }
  }

  public SingleKeywordData GetKeywordAsset(int index)
  {
    List<SingleKeywordData> singleKeywordDataList = (List<SingleKeywordData>) null;
    if (Application.isMobilePlatform)
      singleKeywordDataList = this.keywordDataAsset.mobileDefaultConfigs;
    else if (singleKeywordDataList == null)
      singleKeywordDataList = this.keywordDataAsset.pcDefaultConfigs;
    if (singleKeywordDataList.Count <= 0)
      singleKeywordDataList.Add(new SingleKeywordData());
    switch (index)
    {
      case -1:
        return singleKeywordDataList.Count >= 3 ? singleKeywordDataList[2].CreateDeepCopy<SingleKeywordData>() : singleKeywordDataList[0].CreateDeepCopy<SingleKeywordData>();
      case 0:
        return singleKeywordDataList[0].CreateDeepCopy<SingleKeywordData>();
      case 1:
        int index1 = singleKeywordDataList.Count > 1 ? 1 : 0;
        return singleKeywordDataList[index1].CreateDeepCopy<SingleKeywordData>();
      case 2:
        int index2 = singleKeywordDataList.Count > 2 ? 2 : 0;
        return this.fourFingerDefinedKeyword = singleKeywordDataList[index2].CreateDeepCopy<SingleKeywordData>();
      default:
        LogManager.LogError($"键位设置中没有配置第{index + 1}套设置，返回null");
        return (SingleKeywordData) null;
    }
  }

  public SingleKeywordData GetKeywordSetOriginalData(int index)
  {
    List<SingleKeywordData> singleKeywordDataList = (List<SingleKeywordData>) null;
    if (Application.isMobilePlatform)
      singleKeywordDataList = this.keywordDataAsset.mobileDefaultConfigs;
    else if (singleKeywordDataList == null)
      singleKeywordDataList = this.keywordDataAsset.pcDefaultConfigs;
    if (singleKeywordDataList.Count <= 0)
      singleKeywordDataList.Add(new SingleKeywordData());
    switch (index)
    {
      case -1:
        return singleKeywordDataList.Count >= 3 ? singleKeywordDataList[2].CreateDeepCopy<SingleKeywordData>() : singleKeywordDataList[0].CreateDeepCopy<SingleKeywordData>();
      case 0:
        return singleKeywordDataList[0].CreateDeepCopy<SingleKeywordData>();
      case 1:
        int index1 = singleKeywordDataList.Count > 1 ? 1 : 0;
        return singleKeywordDataList[index1].CreateDeepCopy<SingleKeywordData>();
      case 2:
        int index2 = singleKeywordDataList.Count > 2 ? 2 : 0;
        return singleKeywordDataList[index2].CreateDeepCopy<SingleKeywordData>();
      default:
        LogManager.LogError($"键位设置中没有配置第{index + 1}套设置，返回null");
        return (SingleKeywordData) null;
    }
  }

  public bool IsShowSkillIndex(SkillIndex index)
  {
    KeywordBtnType uiType = SingleKeywordData.SkillIndex2UIType(index);
    return uiType == KeywordBtnType.Null || this.CanShowKeywordUI(uiType);
  }

  public bool GetMainCityOverrideData(
    int index,
    out Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> dict)
  {
    dict = new Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData>();
    if (Application.isMobilePlatform || LinqExtensions.IsNullOrEmpty<KeywordBtnType>((IList<KeywordBtnType>) this.keywordDataAsset.pcHideList) || LinqExtensions.IsNullOrEmpty<KeywordBtnType>((IList<KeywordBtnType>) this.keywordDataAsset.pcMainSceneHideList) || Singleton<LevelManager>.instance.battleModeType != BattleModeType.InSimplerBattle)
      return false;
    SingleKeywordData keywordSetOriginalData = this.GetKeywordSetOriginalData(index);
    foreach (KeywordBtnType pcHide in this.keywordDataAsset.pcHideList)
    {
      SingleKeywordData.KeywordSetData keywordSetData;
      if (!this.keywordDataAsset.pcMainSceneHideList.Contains(pcHide) && keywordSetOriginalData != null && keywordSetOriginalData.keywordDict.TryGetValue(pcHide, out keywordSetData))
        dict[pcHide] = keywordSetData;
    }
    return dict.Count > 0;
  }

  public bool CanShowKeywordUI(KeywordBtnType uiType, bool checkSimplerBattle = true)
  {
    List<KeywordBtnType> keywordBtnTypeList = (List<KeywordBtnType>) null;
    if (Application.isMobilePlatform)
      keywordBtnTypeList = this.keywordDataAsset.mobuileHideList;
    else if (keywordBtnTypeList == null)
      keywordBtnTypeList = !checkSimplerBattle || Singleton<LevelManager>.instance.battleModeType != BattleModeType.InSimplerBattle ? this.keywordDataAsset.pcHideList : this.keywordDataAsset.pcMainSceneHideList;
    return keywordBtnTypeList == null || !keywordBtnTypeList.Contains(uiType);
  }

  public Dictionary<KeywordBtnType, string> GetKeywordNames()
  {
    return this.keywordDataAsset.btnUINameDict;
  }

  public bool IsShowBtnByShowMode(KeywordBtnType btnType, KeywordShowMode showMode)
  {
    Dictionary<KeywordBtnType, KeywordShowMode> btnShowModelDict = this.keywordDataAsset.btnShowModelDict;
    KeywordShowMode keywordShowMode;
    return btnShowModelDict == null || btnShowModelDict.Count <= 0 || !btnShowModelDict.TryGetValue(btnType, out keywordShowMode) || keywordShowMode == KeywordShowMode.Both || keywordShowMode == showMode;
  }

  public void SaveDefinedKeyword(string key, SingleKeywordData saveData)
  {
    string json = GameFramework.Utility.Json.ToJson((object) saveData);
    SettingComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Setting component is invalid.");
    }
    else
    {
      component.SetString(this.GetSaveKeyByNetType(key), json);
      component.Save();
    }
  }

  private string GetSaveKeyByNetType(string defaultKey)
  {
    return $"{((int) APPCofing.instance.netType).ToString()}_{defaultKey}";
  }

  public void SaveKeywordSelectIndex(int index)
  {
    this.keywordSelectIndex = index;
    SettingComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Setting component is invalid.");
    }
    else
    {
      component.SetInt(this.GetSaveKeyByNetType("KeywordIndex"), this.keywordSelectIndex);
      component.Save();
    }
  }

  public void SaveKeywordRootSize(int selectIndex, int weight, int height)
  {
    SettingComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Log.Fatal("Setting component is invalid.");
    else
      KeywordConstHelper.SetKeywordIndexSizeRecord(component, selectIndex, weight, height);
  }

  public bool GetKeywordUIRootSize(int selectIndex, out int w, out int h)
  {
    w = h = 0;
    SettingComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Setting component is invalid.");
      return false;
    }
    KeywordConstHelper.GetKeywordIndexSizeRecord(component, selectIndex, out w, out h);
    return w > 0;
  }

  public static bool IsMaskKeywordOperate(
    KeywordBtnType keywordBtnType,
    KeywordOperateType compType)
  {
    GameSettingKeyword keywordDataAsset = Singleton<GameSettingManager>.instance.keywordDataAsset;
    KeywordOperateType keywordOperateType;
    return !((UnityEngine.Object) keywordDataAsset == (UnityEngine.Object) null) && keywordDataAsset.maskOperateDic != null && keywordDataAsset.maskOperateDic.TryGetValue(keywordBtnType, out keywordOperateType) && (keywordOperateType & compType) != 0;
  }

  public void SetAllAimAssistActive(bool active)
  {
    GameSettingControl gameSettingControl = this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl;
    this.SetAimAssistType(active ? gameSettingControl.AimAssistType : AimAssistType.Close);
    this.SetAimAssistDampType(active ? gameSettingControl.AimAssistDampType : AimAssistDampType.Close);
    this.SetAimAssistFireAdsorbType(active ? gameSettingControl.AimAssistFireAdsorbType : AimAssistFireAdsorbType.Close);
  }

  public void SetJoystickType(int value) => this.SetJoystickType((JoystickType) (value - 1));

  public void SetClickFocusMobileType(int value)
  {
    this.SetClickFocusMobileType((ClickFocusMobileType) (value - 1));
  }

  public void SetClickFocusMobileMode(int value)
  {
    this.SetClickFocusMobileMode((ClickFocusMobileMode) (value - 1));
  }

  public void SetAimAssistFireAdsorbType(bool active)
  {
    GameSettingControl gameSettingControl = this.defaultSettingAsset.GameSettingDataDefault.GameSettingControl;
    this.SetAimAssistFireAdsorbType(active ? AimAssistFireAdsorbType.Close : gameSettingControl.AimAssistFireAdsorbType);
  }

  public void PresetSetAimAssist(int value)
  {
    this.SetAimAssistType(value == 1 ? AimAssistType.Low : AimAssistType.Close);
  }

  public void SetPresetType(int typeIndex)
  {
    if (typeIndex == 1)
    {
      this.PresetType1();
    }
    else
    {
      if (typeIndex != 2)
        return;
      this.PresetType2();
    }
  }

  private void PresetType1()
  {
    this.SetJoystickType(JoystickType.Fixed);
    this.SetGyroOpen(false);
    this.SetGlobalSensitivity(GlobalSensitiveType.Middle);
    this.SetClickFocusMobileMode(ClickFocusMobileMode.Press);
    this.SetAutoFire(true);
    this.SetAimAssistType(AimAssistType.High);
    this.SetAimAssistDampType(AimAssistDampType.High);
    this.SetAimAssistFireAdsorbType(AimAssistFireAdsorbType.High);
  }

  private void PresetType2()
  {
    this.SetJoystickType(JoystickType.Fixed);
    this.SetGyroOpen(false);
    this.SetGlobalSensitivity(GlobalSensitiveType.Middle);
    this.SetClickFocusMobileMode(ClickFocusMobileMode.Press);
    this.SetAutoFire(false);
    this.SetAimAssistType(AimAssistType.Middle);
    this.SetAimAssistDampType(AimAssistDampType.Middle);
    this.SetAimAssistFireAdsorbType(AimAssistFireAdsorbType.Middle);
  }

  public void SetAimAssistLevel(int index)
  {
    AimAssistType aimAssistType;
    AimAssistDampType aimAssistDampType;
    AimAssistFireAdsorbType assistFireAdsorbType;
    switch (index)
    {
      case 1:
        aimAssistType = AimAssistType.Close;
        aimAssistDampType = AimAssistDampType.Close;
        assistFireAdsorbType = AimAssistFireAdsorbType.Close;
        break;
      case 2:
        aimAssistType = AimAssistType.Low;
        aimAssistDampType = AimAssistDampType.Low;
        assistFireAdsorbType = AimAssistFireAdsorbType.Low;
        break;
      case 3:
        aimAssistType = AimAssistType.Middle;
        aimAssistDampType = AimAssistDampType.Middle;
        assistFireAdsorbType = AimAssistFireAdsorbType.Middle;
        break;
      case 4:
        aimAssistType = AimAssistType.High;
        aimAssistDampType = AimAssistDampType.High;
        assistFireAdsorbType = AimAssistFireAdsorbType.High;
        break;
      default:
        aimAssistType = AimAssistType.Middle;
        aimAssistDampType = AimAssistDampType.Middle;
        assistFireAdsorbType = AimAssistFireAdsorbType.Middle;
        break;
    }
    this.SetAimAssistType(aimAssistType);
    this.SetAimAssistDampType(aimAssistDampType);
    this.SetAimAssistFireAdsorbType(assistFireAdsorbType);
  }

  public delegate void OnLoadSettingAssetBeforeCallBack();

  public delegate void OnLoadSettingAssetAfterCallBack();

  public class GameSettingFieldObserver
  {
    private Action<object> act;
    private GameSettingTag tag;
    private int type;

    private GameSettingFieldObserver(GameSettingTag tag, int type)
    {
      this.type = type;
      switch (tag)
      {
        case GameSettingTag.Control:
          GlobalEvent.AddEvent((Enum) GameSettingTag.Control, new EventHandle(this.Cb));
          break;
        case GameSettingTag.Sound:
          GlobalEvent.AddEvent((Enum) GameSettingTag.Sound, new EventHandle(this.Cb));
          break;
        case GameSettingTag.Graphic:
          GlobalEvent.AddEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.Cb));
          break;
        case GameSettingTag.GamePlay:
          GlobalEvent.AddEvent((Enum) GameSettingTag.GamePlay, new EventHandle(this.Cb));
          break;
        case GameSettingTag.Notification:
          GlobalEvent.AddEvent((Enum) GameSettingTag.Notification, new EventHandle(this.Cb));
          break;
        default:
          throw new ArgumentOutOfRangeException(nameof (tag), (object) tag, (string) null);
      }
    }

    public void Release()
    {
      switch (this.tag)
      {
        case GameSettingTag.Control:
          GlobalEvent.RemoveEvent((Enum) GameSettingTag.Control, new EventHandle(this.Cb));
          break;
        case GameSettingTag.Sound:
          GlobalEvent.RemoveEvent((Enum) GameSettingTag.Sound, new EventHandle(this.Cb));
          break;
        case GameSettingTag.Graphic:
          GlobalEvent.RemoveEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.Cb));
          break;
        case GameSettingTag.GamePlay:
          GlobalEvent.RemoveEvent((Enum) GameSettingTag.GamePlay, new EventHandle(this.Cb));
          break;
        case GameSettingTag.Notification:
          GlobalEvent.RemoveEvent((Enum) GameSettingTag.Notification, new EventHandle(this.Cb));
          break;
      }
    }

    private void Cb(object[] ps)
    {
      if ((int) ps[0] != this.type)
        return;
      object p = ps[1];
      Action<object> act = this.act;
      if (act == null)
        return;
      act(p);
    }

    public static GameSettingManager.GameSettingFieldObserver Observe(
      GameSettingTag tag,
      int type,
      Action<object> v)
    {
      return new GameSettingManager.GameSettingFieldObserver(tag, type)
      {
        act = v
      };
    }
  }
}
