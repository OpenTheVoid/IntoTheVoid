// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioResAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AudioResAsset : SerializedScriptableObject
{
  [HideInInspector]
  public int ID;
  public string showName;
  public string ConfigName;
  public string stateGroup;
  public string stateValue;

  public string GetConfig() => this.ConfigName;

  public static CharacterUnit GetCharacterUnit(int beObjectID, int networkId = 0)
  {
    return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? AudioResAsset.GetMultiplayerCharacter(beObjectID, networkId) : Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(beObjectID, true);
  }

  private static CharacterUnit GetMultiplayerCharacter(int beObjectID, int networkId)
  {
    NetworkedUnitManager networkedUnitManager = Singleton<RoomManagerDemo>.instance._networkedUnitManager;
    CharacterUnit p1;
    if (networkId != 0 && networkedUnitManager.TryGetCharacterUnit(networkId, out p1))
      return p1;
    foreach (CharacterUnit unit in (IEnumerable<CharacterUnit>) networkedUnitManager.GetAllCharacter())
    {
      if (unit.isReadyInit && unit.ExcelID == beObjectID && unit.IsLocalPlayer())
        return unit;
    }
    int networkedId = Singleton<RoomManagerDemo>.instance.myNetworkedId;
    CharacterUnit p2;
    return networkedUnitManager.TryGetCharacterUnit(networkedId, out p2) ? p2 : (CharacterUnit) null;
  }

  [Obsolete("使用 GetState(AudioContext) 替代")]
  public static string ReplaceStateName(
    int beObjectID,
    string value,
    int frameID = 0,
    int dynamicsID = -1,
    int suitOrder = -1,
    int networkId = 0)
  {
    AudioContext context = new AudioContext()
    {
      ObjectID = beObjectID,
      FrameID = frameID,
      DynamicsID = dynamicsID,
      NetworkID = networkId,
      SkillIndex = suitOrder
    };
    return AudioStringProcessor.ProcessString(value, context);
  }

  public (string, string) GetState(AudioContext context)
  {
    if (string.IsNullOrEmpty(this.stateGroup) || string.IsNullOrEmpty(this.stateValue))
    {
      AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Warning, nameof (GetState), $"StateGroup或StateValue为空, ID: {this.ID}");
      return ("", "");
    }
    string str = AudioStringProcessor.ProcessString(this.stateValue, context);
    if (context.SkillIndex >= 0 && context.SkillIndex < AudioConstants.SkillIndexSuffixes.Length)
      str += AudioConstants.SkillIndexSuffixes[context.SkillIndex];
    return (this.stateGroup, str);
  }

  public (string, string) GetState(int beUnitID, int skillIndex = -1, int dynamicsID = 0, int networkId = -1)
  {
    return this.GetState(new AudioContext()
    {
      ObjectID = beUnitID,
      SkillIndex = skillIndex,
      DynamicsID = dynamicsID,
      NetworkID = networkId
    });
  }

  public (string, string) GetState(string characterName, int index)
  {
    return this.GetState(new AudioContext()
    {
      CharacterName = characterName,
      SkillIndex = -1,
      Index = index
    });
  }

  public (string, string) GetBGMState(int index)
  {
    if (string.IsNullOrEmpty(this.stateGroup) || string.IsNullOrEmpty(this.stateValue))
      return ("", "");
    string str = this.stateValue;
    if (index > 1)
      str = str.Substring(0, str.Length - 1) + index.ToString();
    return (this.stateGroup, str);
  }

  public (string, string) GetSurfaceVoiceState(int magazineIndex, SurfaceType surfaceType)
  {
    return this.GetState(new AudioContext()
    {
      MagazineIndex = magazineIndex,
      SurfaceType = new SurfaceType?(surfaceType)
    });
  }

  public (string, string) GetMaterialVoiceState(int magazineIndex, MaterialType materialType)
  {
    return this.GetState(new AudioContext()
    {
      MagazineIndex = magazineIndex,
      MaterialType = new MaterialType?(materialType)
    });
  }

  public (string, string) GetStepVoiceState(int charaID, SurfaceType surfaceType)
  {
    return this.GetState(new AudioContext()
    {
      ObjectID = charaID,
      SurfaceType = new SurfaceType?(surfaceType)
    });
  }

  public string GetEventName(int beUnitID, int dynamicsID = 0, int networkId = 0, int magazineIndex = 0)
  {
    string config = this.GetConfig();
    if (string.IsNullOrEmpty(config))
      return (string) null;
    AudioContext context = new AudioContext()
    {
      ObjectID = beUnitID,
      DynamicsID = dynamicsID,
      NetworkID = networkId,
      MagazineIndex = magazineIndex
    };
    return AudioStringProcessor.ProcessString(config, context);
  }

  public string GetEventName(string knotName)
  {
    string config = this.GetConfig();
    if (string.IsNullOrEmpty(config))
      return (string) null;
    AudioContext context = new AudioContext()
    {
      KnotName = knotName
    };
    return AudioStringProcessor.ProcessString(config, context);
  }

  public string GetEventIndex(string eventName, int skillIndex = -1)
  {
    return (string.IsNullOrEmpty(this.stateGroup) || string.IsNullOrEmpty(this.stateValue)) && skillIndex >= 0 && skillIndex < AudioConstants.SkillIndexSuffixes.Length ? eventName + AudioConstants.SkillIndexSuffixes[skillIndex] : eventName;
  }
}
