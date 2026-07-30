// Decompiled with JetBrains decompiler
// Type: EffectConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;

#nullable disable
public class EffectConfig : SerializedScriptableObject
{
  public Dictionary<int, EffectConfig.EffectConfigData> Data;

  public struct EffectConfigData
  {
    public bool IgnoreHideEffectSetting;
  }
}
