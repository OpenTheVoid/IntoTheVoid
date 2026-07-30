// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleBaseView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class ConsoleBaseView : MonoBehaviour
{
  public ViewToggleItem ToggleItem;
  public BaseOptionsView OptionsView;
  protected Rect SafeArea;
  protected float ScaleFactor;

  public ConsoleMainWindow MainWindow { get; private set; }

  public virtual void Init(ConsoleMainWindow mainWindow)
  {
    this.MainWindow = mainWindow;
    mainWindow.OnSafeAreaChanged += new Action<Rect, float>(this.OnSafeAreaChanged);
  }

  public void Activate()
  {
    this.gameObject.CustomActive(true);
    this.OnActivate();
  }

  public void Deactivate()
  {
    this.gameObject.CustomActive(false);
    this.OnDeactivate();
  }

  public virtual void OnStateSave(ConsoleStorage storage)
  {
  }

  public virtual void OnStateLoad(ConsoleStorage storage)
  {
  }

  protected virtual void OnActivate()
  {
  }

  protected virtual void OnDeactivate() => this.OptionsView?.Close();

  internal virtual void ShowOptions() => this.OptionsView?.Show();

  internal virtual void CloseOptions() => this.OptionsView?.Close();

  internal virtual void OnWindowRectChanged(Rect rect)
  {
  }

  protected virtual void OnSafeAreaChanged(Rect safeArea, float scaleFactor)
  {
    this.SafeArea = safeArea;
    this.ScaleFactor = scaleFactor;
    if (!((UnityEngine.Object) this.OptionsView != (UnityEngine.Object) null))
      return;
    this.OptionsView.OnSafeAreaChanged(safeArea, scaleFactor);
  }
}
