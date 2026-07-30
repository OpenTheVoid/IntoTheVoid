// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManagerFontChanger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[AddComponentMenu("Hex UI/UI Manager/UI Manager Font Changer")]
public class UIManagerFontChanger : MonoBehaviour
{
  [Header("Resources")]
  public UIManager targetUIManager;
  [Header("Fonts")]
  public TMP_FontAsset shsc_Regular;
  public TMP_FontAsset shsc_Bold;
  public TMP_FontAsset cktk_Bold;
  public TMP_FontAsset shsc_Regular_Dynamic;
  public TMP_FontAsset shsc_Bold_Dynamic;
  public TMP_FontAsset cktk_Bold_Dynamic;
  [Header("Settings")]
  [SerializeField]
  private bool applyOnStart;

  private void Start()
  {
    if (!this.applyOnStart)
      return;
    this.ApplyFonts();
  }

  public void ApplyFonts()
  {
    if ((Object) this.targetUIManager == (Object) null)
    {
      Debug.LogError((object) "Cannot apply the changes due to missing 'Target UI Manager'.", (Object) this);
    }
    else
    {
      if ((Object) this.shsc_Regular != (Object) null)
        this.targetUIManager.shsc_Regular = this.shsc_Regular;
      if ((Object) this.shsc_Bold != (Object) null)
        this.targetUIManager.shsc_Bold = this.shsc_Bold;
      if ((Object) this.cktk_Bold != (Object) null)
        this.targetUIManager.cktk_Bold = this.cktk_Bold;
      if ((Object) this.shsc_Regular_Dynamic != (Object) null)
        this.targetUIManager.shsc_Regular_Dynamic = this.shsc_Regular_Dynamic;
      if ((Object) this.shsc_Bold_Dynamic != (Object) null)
        this.targetUIManager.shsc_Bold_Dynamic = this.shsc_Bold_Dynamic;
      if ((Object) this.cktk_Bold_Dynamic != (Object) null)
        this.targetUIManager.cktk_Bold_Dynamic = this.cktk_Bold_Dynamic;
      if (this.targetUIManager.enableDynamicUpdate)
        return;
      this.targetUIManager.enableDynamicUpdate = true;
      this.Invoke("DisableDynamicUpdate", 1f);
    }
  }

  private void DisableDynamicUpdate() => this.targetUIManager.enableDynamicUpdate = false;
}
