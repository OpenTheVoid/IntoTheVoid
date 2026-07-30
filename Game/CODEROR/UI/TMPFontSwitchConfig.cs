// Decompiled with JetBrains decompiler
// Type: CODEROR.UI.TMPFontSwitchConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace CODEROR.UI;

[CreateAssetMenu(fileName = "TMPFontSwitchConfig", menuName = "CODEROR/TMP/Font Switch Config", order = 10)]
public class TMPFontSwitchConfig : SerializedScriptableObject
{
  public Dictionary<TMP_FontAsset, TMP_FontAsset> fontDict = new Dictionary<TMP_FontAsset, TMP_FontAsset>();

  public TMP_FontAsset GetPCFont(TMP_FontAsset sourceFont)
  {
    TMP_FontAsset tmpFontAsset;
    return this.fontDict != null && this.fontDict.TryGetValue(sourceFont, out tmpFontAsset) ? tmpFontAsset : (TMP_FontAsset) null;
  }
}
