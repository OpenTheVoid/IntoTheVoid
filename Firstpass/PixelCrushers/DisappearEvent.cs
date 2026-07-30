// Decompiled with JetBrains decompiler
// Type: PixelCrushers.DisappearEvent
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class DisappearEvent : MonoBehaviour
{
  [Tooltip("Run the event when this happens.")]
  [SerializeField]
  private DisappearEvent.EventTrigger m_eventTrigger = DisappearEvent.EventTrigger.OnDestroy;
  [SerializeField]
  private UnityEvent m_onDisappeared = new UnityEvent();
  private bool m_ignore;

  public DisappearEvent.EventTrigger eventTrigger
  {
    get => this.m_eventTrigger;
    set => this.m_eventTrigger = value;
  }

  public UnityEvent onDisappeared
  {
    get => this.m_onDisappeared;
    set => this.m_onDisappeared = value;
  }

  private void OnEnable()
  {
    SceneNotifier.willUnloadScene -= new SceneNotifier.UnloadSceneDelegate(this.OnWillUnload);
    SceneNotifier.willUnloadScene += new SceneNotifier.UnloadSceneDelegate(this.OnWillUnload);
  }

  private void OnDisable()
  {
    SceneNotifier.willUnloadScene -= new SceneNotifier.UnloadSceneDelegate(this.OnWillUnload);
    if (this.m_ignore || this.eventTrigger != DisappearEvent.EventTrigger.OnDisable)
      return;
    this.RunEvent();
  }

  private void OnDestroy()
  {
    if (this.m_ignore || this.eventTrigger != DisappearEvent.EventTrigger.OnDestroy)
      return;
    this.RunEvent();
  }

  public void RunEvent() => this.onDisappeared.Invoke();

  public void OnWillUnload(int sceneIndex) => this.m_ignore = true;

  private void OnApplicationQuit() => this.m_ignore = true;

  public enum EventTrigger
  {
    OnDisable,
    OnDestroy,
  }
}
