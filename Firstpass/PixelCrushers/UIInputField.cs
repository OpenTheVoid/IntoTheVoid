// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UIInputField
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[Serializable]
public class UIInputField
{
  [SerializeField]
  private InputField m_uiInputField;

  public InputField uiInputField
  {
    get => this.m_uiInputField;
    set => this.m_uiInputField = value;
  }

  public string text
  {
    get => (UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null ? this.uiInputField.text : string.Empty;
    set
    {
      if (!((UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null))
        return;
      this.uiInputField.text = value;
    }
  }

  public int characterLimit
  {
    get => (UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null ? this.uiInputField.characterLimit : 0;
    set
    {
      if (!((UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null))
        return;
      this.uiInputField.characterLimit = value;
    }
  }

  public bool enabled
  {
    get => (UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null && this.uiInputField.enabled;
    set
    {
      if (!((UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null))
        return;
      this.uiInputField.enabled = value;
    }
  }

  public UIInputField() => this.uiInputField = (InputField) null;

  public UIInputField(InputField uiInputField) => this.uiInputField = uiInputField;

  public GameObject gameObject
  {
    get
    {
      return !((UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null) ? (GameObject) null : this.uiInputField.gameObject;
    }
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
    if (!((UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null))
      return;
    this.uiInputField.gameObject.SetActive(value);
  }

  public void ActivateInputField()
  {
    if (!((UnityEngine.Object) this.uiInputField != (UnityEngine.Object) null))
      return;
    this.uiInputField.ActivateInputField();
  }

  public static bool IsNull(UITextField uiTextField)
  {
    return uiTextField == null || !((UnityEngine.Object) uiTextField.uiText != (UnityEngine.Object) null);
  }
}
