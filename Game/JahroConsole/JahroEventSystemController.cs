// Decompiled with JetBrains decompiler
// Type: JahroConsole.JahroEventSystemController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

#nullable disable
namespace JahroConsole;

public class JahroEventSystemController : MonoBehaviour
{
  private EventSystem _localEventSystem;
  private List<EventSystem> _eventSystems = new List<EventSystem>();

  private void Awake() => this.ProcessEventSystems();

  private void OnEnable()
  {
    SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
  }

  private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
  {
    this.ProcessEventSystems();
  }

  private void ProcessEventSystems()
  {
    this._localEventSystem = this.GetComponentInChildren<EventSystem>(true);
    this._eventSystems = ((IEnumerable<EventSystem>) Object.FindObjectsOfType<EventSystem>()).ToList<EventSystem>();
    if ((Object) this._localEventSystem != (Object) null)
      this._localEventSystem.gameObject.CustomActive(this._eventSystems.Count < 1);
    this._eventSystems = ((IEnumerable<EventSystem>) Object.FindObjectsOfType<EventSystem>()).ToList<EventSystem>();
  }

  private void OnDisable()
  {
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
  }
}
