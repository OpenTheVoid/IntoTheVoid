// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SaveSystemEvents
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class SaveSystemEvents : MonoBehaviour
{
  public UnityEvent onSaveStart = new UnityEvent();
  public UnityEvent onSaveEnd = new UnityEvent();
  public UnityEvent onLoadStart = new UnityEvent();
  public UnityEvent onLoadEnd = new UnityEvent();
  public UnityEvent onSceneLoad = new UnityEvent();

  private void OnEnable()
  {
    this.UnregisterEvents();
    this.RegisterEvents();
  }

  private void OnDisable() => this.UnregisterEvents();

  private void RegisterEvents()
  {
    SaveSystem.saveStarted += new Action(this.OnSaveStarted);
    SaveSystem.saveEnded += new Action(this.OnSaveEnded);
    SaveSystem.loadStarted += new Action(this.OnLoadStarted);
    SaveSystem.loadEnded += new Action(this.OnLoadEnded);
    SaveSystem.sceneLoaded += new SaveSystem.SceneLoadedDelegate(this.OnSceneLoaded);
  }

  private void UnregisterEvents()
  {
    SaveSystem.saveStarted -= new Action(this.OnSaveStarted);
    SaveSystem.saveEnded -= new Action(this.OnSaveEnded);
    SaveSystem.loadStarted -= new Action(this.OnLoadStarted);
    SaveSystem.loadEnded -= new Action(this.OnLoadEnded);
    SaveSystem.sceneLoaded -= new SaveSystem.SceneLoadedDelegate(this.OnSceneLoaded);
  }

  private void OnSaveStarted() => this.onSaveStart.Invoke();

  private void OnSaveEnded() => this.onSaveEnd.Invoke();

  private void OnLoadStarted() => this.onLoadStart.Invoke();

  private void OnLoadEnded() => this.onLoadEnd.Invoke();

  private void OnSceneLoaded(string sceneName, int sceneIndex) => this.onSceneLoad.Invoke();
}
