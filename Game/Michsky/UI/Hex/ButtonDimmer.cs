// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ButtonDimmer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

public class ButtonDimmer : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private Transform buttonParent;
  [Header("Settings")]
  public bool allowGamepad = true;
  private List<ButtonManager> buttons = new List<ButtonManager>();

  private void Awake()
  {
    if ((Object) this.buttonParent == (Object) null)
      this.buttonParent = this.gameObject.transform;
    this.FetchButtons();
  }

  public void FetchButtons()
  {
    this.buttons.Clear();
    foreach (Transform transform in this.buttonParent)
    {
      if ((Object) transform.GetComponent<ButtonManager>() != (Object) null)
      {
        ButtonManager component = transform.GetComponent<ButtonManager>();
        component.dimmer = this;
        this.buttons.Add(component);
      }
    }
  }

  public void LitButtons(ButtonManager source = null)
  {
    foreach (ButtonManager button in this.buttons)
    {
      if (!((Object) source != (Object) null) || !((Object) button == (Object) source))
        button.Interactable(true);
    }
  }

  public void DimButtons(ButtonManager source)
  {
    foreach (ButtonManager button in this.buttons)
    {
      if (!((Object) button == (Object) source))
        button.Interactable(false);
    }
  }
}
