// Decompiled with JetBrains decompiler
// Type: ControlFreak2.CustomGamepadProfileBank
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class CustomGamepadProfileBank
{
  public List<GamepadProfile> profileList;
  public const string GAMEPAD_PROFILE_LIST_KEY = "CF2GamepadProfiles";

  public CustomGamepadProfileBank() => this.profileList = new List<GamepadProfile>(16 /*0x10*/);

  public int FindDuplicate(GamepadProfile profile)
  {
    for (int index = 0; index < this.profileList.Count; ++index)
    {
      if (this.profileList[index].IsDuplicateOf(profile))
        return index;
    }
    return -1;
  }

  public GamepadProfile GetProfileById(int i)
  {
    return i < 0 || i >= this.profileList.Count ? (GamepadProfile) null : this.profileList[i];
  }

  public GamepadProfile GetProfile(string deviceName)
  {
    for (int index = 0; index < this.profileList.Count; ++index)
    {
      GamepadProfile profile = this.profileList[index];
      if (profile.IsCompatible(deviceName))
        return profile;
    }
    return (GamepadProfile) null;
  }

  public void GetCompatibleProfiles(string deviceName, List<GamepadProfile> targetList)
  {
    for (int index = 0; index < this.profileList.Count; ++index)
    {
      GamepadProfile profile = this.profileList[index];
      if (profile.IsCompatible(deviceName) && !targetList.Contains(profile))
        targetList.Add(profile);
    }
  }

  public GamepadProfile AddProfile(GamepadProfile profile)
  {
    if (profile == null)
      return (GamepadProfile) null;
    int duplicate = this.FindDuplicate(profile);
    if (duplicate >= 0)
    {
      GamepadProfile profile1 = this.profileList[duplicate];
      this.profileList.RemoveAt(duplicate);
      this.profileList.Insert(0, profile1);
      profile1.AddSupportedVersion(profile.unityVerTo);
      return profile1;
    }
    this.profileList.Insert(0, profile);
    return profile;
  }

  public void Load() => this.LoadFromPlayerPrefs();

  public void Save() => this.SaveToPlayerPrefs();

  private bool LoadFromPlayerPrefs()
  {
    string s = PlayerPrefs.GetString("CF2GamepadProfiles", (string) null);
    return s != null && s.Length != 0 && this.LoadFromStream(new XmlTextReader((TextReader) new StringReader(s)));
  }

  private bool SaveToPlayerPrefs()
  {
    TextWriter w = (TextWriter) new StringWriter();
    if (!this.SaveToStream(new XmlTextWriter(w)))
      return false;
    string str = w.ToString();
    try
    {
      PlayerPrefs.SetString("CF2GamepadProfiles", str);
    }
    catch (Exception ex)
    {
      return false;
    }
    return true;
  }

  private XmlSerializer CreateSerializer()
  {
    return new XmlSerializer(typeof (List<GamepadProfile>), new System.Type[3]
    {
      typeof (GamepadProfile),
      typeof (GamepadProfile.JoystickSource),
      typeof (GamepadProfile.KeySource)
    });
  }

  private bool SaveToStream(XmlTextWriter stream)
  {
    if (stream == null)
      return false;
    try
    {
      this.CreateSerializer().Serialize((XmlWriter) stream, (object) this.profileList);
    }
    catch (Exception ex)
    {
      return false;
    }
    return true;
  }

  private bool LoadFromStream(XmlTextReader stream)
  {
    if (stream == null)
      return false;
    List<GamepadProfile> gamepadProfileList;
    try
    {
      gamepadProfileList = (List<GamepadProfile>) this.CreateSerializer().Deserialize((XmlReader) stream);
    }
    catch (Exception ex)
    {
      return false;
    }
    for (int index = 0; index < gamepadProfileList.Count; ++index)
      Debug.Log((object) $"LoadedProfile[{index.ToString()}] : [{gamepadProfileList[index].name}] {{{gamepadProfileList[index].joystickIdentifier}}}!");
    return true;
  }
}
