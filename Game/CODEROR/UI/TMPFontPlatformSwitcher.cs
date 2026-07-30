// Decompiled with JetBrains decompiler
// Type: CODEROR.UI.TMPFontPlatformSwitcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using TPS.UI;
using UnityEngine;

#nullable disable
namespace CODEROR.UI;

public class TMPFontPlatformSwitcher : MonoBehaviour
{
  [Header("按字体映射替换（优先级高于默认）")]
  public List<TMPFontPlatformSwitcher.FontMapping> mappings = new List<TMPFontPlatformSwitcher.FontMapping>();
  public TMPFontSwitchConfig config;
  [Header("运行设置")]
  public bool runInEditor = true;
  public bool includeInactive = true;
  public bool switchOnAwake = true;
  public bool onlyOnce = true;
  private bool _applied;

  private TMPFontSwitchConfig switchConfig => Singleton<UIResManager>.instance.pcFontSwitchConfig;

  private void Awake()
  {
    if (!this.switchOnAwake)
      return;
    this.TryApply();
  }

  private void OnEnable()
  {
    if (this.switchOnAwake)
      return;
    this.TryApply();
  }

  public void TryApply()
  {
    if (this._applied && this.onlyOnce || !this.ShouldRunForCurrentPlatform())
      return;
    this.ApplySwitch();
    this._applied = true;
  }

  private bool ShouldRunForCurrentPlatform()
  {
    bool flag = !Application.isMobilePlatform && (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.LinuxEditor);
    return Application.isEditor ? this.runInEditor & flag : flag;
  }

  private void ApplySwitch()
  {
    TMP_Text[] componentsInChildren = this.GetComponentsInChildren<TMP_Text>(this.includeInactive);
    if ((UnityEngine.Object) this.switchConfig == (UnityEngine.Object) null)
      return;
    foreach (TMP_Text tmpText in componentsInChildren)
    {
      if (!((UnityEngine.Object) tmpText == (UnityEngine.Object) null))
      {
        TMP_FontAsset pcFont = this.switchConfig.GetPCFont(tmpText.font);
        if ((UnityEngine.Object) pcFont == (UnityEngine.Object) null)
          break;
        if ((UnityEngine.Object) tmpText.font != (UnityEngine.Object) pcFont)
          tmpText.font = pcFont;
      }
    }
  }

  [Serializable]
  public class FontMapping
  {
    public TMP_FontAsset sourceFont;
    public TMP_FontAsset pcFont;
    public Material pcMaterial;
  }
}
