// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WwiseEventBankMapping
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class WwiseEventBankMapping : SerializedScriptableObject
{
  public Dictionary<string, string> EventBankDict;
  public string defaultBankName = "normal_sound";

  public string GetBankName(string eventName)
  {
    string str;
    return this.EventBankDict.TryGetValue(eventName, out str) ? str : this.defaultBankName;
  }
}
