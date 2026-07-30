// Decompiled with JetBrains decompiler
// Type: ControlFreak2.UI.LeftRightMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2.UI;

public class LeftRightMenu : Selectable
{
  public Button buttonLeft;
  public Button buttonRight;
  public Button buttonBack;
  public RectTransform contentPlaceholder;
  public Text titleText;
  public Action onBackPressed;
  public LeftRightMenu.OptionSwitchCallback onOptionSwitch;
  public RectTransform[] optionItems;

  public override void OnSelect(BaseEventData data) => base.OnSelect(data);

  public override void OnDeselect(BaseEventData data) => base.OnDeselect(data);

  public override void OnMove(AxisEventData data)
  {
    if (data.moveDir == MoveDirection.Left || data.moveDir == MoveDirection.Right)
    {
      this.OnSwitch(data.moveDir == MoveDirection.Left ? -1 : 1);
      data.Use();
    }
    else
      base.OnMove(data);
  }

  public int GetItemCount() => this.optionItems.Length;

  public void SetItemActive(int id)
  {
    for (int index = 0; index < this.optionItems.Length; ++index)
    {
      RectTransform optionItem = this.optionItems[index];
      if (!((UnityEngine.Object) optionItem == (UnityEngine.Object) null))
        optionItem.gameObject.SetActive(id == index);
    }
  }

  public void SetTitle(string title)
  {
    if (!((UnityEngine.Object) this.titleText != (UnityEngine.Object) null))
      return;
    this.titleText.text = title;
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.buttonLeft.onClick.AddListener(new UnityAction(this.OnLeftPressed));
    this.buttonRight.onClick.AddListener(new UnityAction(this.OnRightPressed));
    this.buttonBack.onClick.AddListener(new UnityAction(this.OnBackPressed));
    for (int index = 0; index < this.optionItems.Length; ++index)
    {
      RectTransform optionItem = this.optionItems[index];
      if (!((UnityEngine.Object) optionItem == (UnityEngine.Object) null))
      {
        optionItem.SetParent((Transform) this.contentPlaceholder, false);
        optionItem.gameObject.SetActive(false);
      }
    }
  }

  protected override void OnDisable()
  {
    this.buttonLeft.onClick.RemoveAllListeners();
    this.buttonRight.onClick.RemoveAllListeners();
    this.buttonBack.onClick.RemoveAllListeners();
    base.OnDisable();
  }

  private void OnSwitch(int dir)
  {
    if (this.onOptionSwitch == null)
      return;
    this.onOptionSwitch(dir);
  }

  private void OnBackPressed()
  {
    if (this.onBackPressed == null)
      return;
    this.onBackPressed();
  }

  private void OnLeftPressed() => this.OnSwitch(-1);

  private void OnRightPressed() => this.OnSwitch(1);

  public delegate void OptionSwitchCallback(int dir);
}
