// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UITextField
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[Serializable]
public class UITextField
{
  [SerializeField]
  private Text m_uiText;

  public Text uiText
  {
    get => this.m_uiText;
    set => this.m_uiText = value;
  }

  public string text
  {
    get => (UnityEngine.Object) this.uiText != (UnityEngine.Object) null ? this.uiText.text : string.Empty;
    set
    {
      if (!((UnityEngine.Object) this.uiText != (UnityEngine.Object) null))
        return;
      this.uiText.text = value;
    }
  }

  public bool enabled
  {
    get => (UnityEngine.Object) this.uiText != (UnityEngine.Object) null && this.uiText.enabled;
    set
    {
      if (!((UnityEngine.Object) this.uiText != (UnityEngine.Object) null))
        return;
      this.uiText.enabled = value;
    }
  }

  public Color color
  {
    get => (UnityEngine.Object) this.uiText != (UnityEngine.Object) null ? this.uiText.color : Color.black;
    set
    {
      if (!((UnityEngine.Object) this.uiText != (UnityEngine.Object) null))
        return;
      this.uiText.color = value;
    }
  }

  public UITextField() => this.uiText = (Text) null;

  public UITextField(Text uiText) => this.uiText = uiText;

  public GameObject gameObject
  {
    get => !((UnityEngine.Object) this.uiText != (UnityEngine.Object) null) ? (GameObject) null : this.uiText.gameObject;
  }

  public bool isActiveSelf
  {
    get => (UnityEngine.Object) this.gameObject != (UnityEngine.Object) null && this.gameObject.activeSelf;
  }

  public bool activeInHierarchy
  {
    get => (UnityEngine.Object) this.gameObject != (UnityEngine.Object) null && this.gameObject.activeInHierarchy;
  }

  public void SetActive(bool value)
  {
    if (!((UnityEngine.Object) this.uiText != (UnityEngine.Object) null))
      return;
    this.uiText.gameObject.SetActive(value);
  }

  public static bool IsNull(UITextField uiTextField)
  {
    return uiTextField == null || !((UnityEngine.Object) uiTextField.uiText != (UnityEngine.Object) null);
  }
}
