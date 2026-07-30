// Decompiled with JetBrains decompiler
// Type: TPSFramework.BuiltinDataComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class BuiltinDataComponent : GameFrameworkComponent
{
  [SerializeField]
  private TextAsset m_BuildInfoTextAsset;
  [SerializeField]
  private TextAsset m_DefaultDictionaryTextAsset;
  private BuildInfo m_BuildInfo;

  public BuildInfo BuildInfo => this.m_BuildInfo;

  public void InitBuildInfo()
  {
    if ((Object) this.m_BuildInfoTextAsset == (Object) null || string.IsNullOrEmpty(this.m_BuildInfoTextAsset.text))
      return;
    this.m_BuildInfo = GameFramework.Utility.Json.ToObject<BuildInfo>(this.m_BuildInfoTextAsset.text);
    BuildInfo buildInfo = this.m_BuildInfo;
  }

  public void InitDefaultDictionary()
  {
    if ((Object) this.m_DefaultDictionaryTextAsset == (Object) null || string.IsNullOrEmpty(this.m_DefaultDictionaryTextAsset.text))
      return;
    GameEntry.Localization.ParseData(this.m_DefaultDictionaryTextAsset.text);
  }
}
