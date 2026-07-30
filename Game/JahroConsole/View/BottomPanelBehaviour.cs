// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.BottomPanelBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class BottomPanelBehaviour : MonoBehaviour
{
  public Button CloseButton;
  public Text CBText;
  private SizeDragBehaviour _sizeDragBehaviour;
  private LayoutElement _layoutElement;
  private ConsoleMainWindow _mainWindow;

  private void Awake()
  {
    this._sizeDragBehaviour = this.GetComponentInChildren<SizeDragBehaviour>();
    this._sizeDragBehaviour.OnWindowRectChanged += new Action<Rect>(this.OnWindowRectChanged);
    this._layoutElement = this.GetComponent<LayoutElement>();
  }

  internal void Init(ConsoleMainWindow mainWindow)
  {
    this._mainWindow = mainWindow;
    if (mainWindow.IsMobileMode)
    {
      mainWindow.OnSafeAreaChanged += new Action<Rect, float>(this.OnSafeAreaChanged);
      this.CloseButton.onClick.AddListener(new UnityAction(this.OnCloseButtonClick));
      this._layoutElement.preferredHeight = 75f;
      this._sizeDragBehaviour.gameObject.CustomActive(false);
      this.OnWindowRectChanged(mainWindow.WindowTransform.rect);
    }
    else
    {
      this.CloseButton.gameObject.CustomActive(false);
      this._layoutElement.preferredHeight = 30f;
      this._sizeDragBehaviour.Init(mainWindow.Canvas.GetComponent<RectTransform>(), mainWindow.WindowTransform);
    }
  }

  private void OnWindowRectChanged(Rect obj) => this._mainWindow.WindowRectChanged(obj);

  private void OnCloseButtonClick() => this._mainWindow.Close();

  private void OnSafeAreaChanged(Rect safeArea, float scaleFactor)
  {
    this.OnWindowRectChanged(this._mainWindow.WindowTransform.rect);
    if ((double) safeArea.y <= 0.0)
      return;
    this.CBText.GetComponent<RectTransform>().anchoredPosition = new Vector2(0.0f, 25f);
  }
}
