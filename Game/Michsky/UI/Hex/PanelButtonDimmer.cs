// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.PanelButtonDimmer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

public class PanelButtonDimmer : MonoBehaviour
{
  [SerializeField]
  private Transform buttonParent;
  private List<PanelButton> buttons = new List<PanelButton>();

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
      if ((Object) transform.GetComponent<PanelButton>() != (Object) null)
      {
        PanelButton component = transform.GetComponent<PanelButton>();
        component.dimmer = this;
        this.buttons.Add(component);
      }
    }
  }

  public void LitButtons(PanelButton source = null)
  {
    foreach (PanelButton button in this.buttons)
    {
      if (!button.isSelected && (!((Object) source != (Object) null) || !((Object) button == (Object) source)))
        button.IsInteractable(true);
    }
  }

  public void DimButtons(PanelButton source)
  {
    foreach (PanelButton button in this.buttons)
    {
      if (!button.isSelected && !((Object) button == (Object) source))
        button.IsInteractable(false);
    }
  }
}
