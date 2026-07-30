// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.SceneComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;
using GameFramework.Scene;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Scene")]
public sealed class SceneComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private ISceneManager m_SceneManager;
  private EventComponent m_EventComponent;
  private readonly SortedDictionary<string, int> m_SceneOrder = new SortedDictionary<string, int>((IComparer<string>) StringComparer.Ordinal);
  private Camera m_MainCamera;
  private UnityEngine.SceneManagement.Scene m_GameFrameworkScene;
  [SerializeField]
  private bool m_EnableLoadSceneUpdateEvent = true;
  [SerializeField]
  private bool m_EnableLoadSceneDependencyAssetEvent = true;

  public Camera MainCamera => this.m_MainCamera;

  protected override void Awake()
  {
    base.Awake();
    this.m_SceneManager = GameFrameworkEntry.GetModule<ISceneManager>();
    if (this.m_SceneManager == null)
    {
      Log.Fatal("Scene manager is invalid.");
    }
    else
    {
      this.m_SceneManager.LoadSceneSuccess += new EventHandler<GameFramework.Scene.LoadSceneSuccessEventArgs>(this.OnLoadSceneSuccess);
      this.m_SceneManager.LoadSceneFailure += new EventHandler<GameFramework.Scene.LoadSceneFailureEventArgs>(this.OnLoadSceneFailure);
      if (this.m_EnableLoadSceneUpdateEvent)
        this.m_SceneManager.LoadSceneUpdate += new EventHandler<GameFramework.Scene.LoadSceneUpdateEventArgs>(this.OnLoadSceneUpdate);
      if (this.m_EnableLoadSceneDependencyAssetEvent)
        this.m_SceneManager.LoadSceneDependencyAsset += new EventHandler<GameFramework.Scene.LoadSceneDependencyAssetEventArgs>(this.OnLoadSceneDependencyAsset);
      this.m_SceneManager.UnloadSceneSuccess += new EventHandler<GameFramework.Scene.UnloadSceneSuccessEventArgs>(this.OnUnloadSceneSuccess);
      this.m_SceneManager.UnloadSceneFailure += new EventHandler<GameFramework.Scene.UnloadSceneFailureEventArgs>(this.OnUnloadSceneFailure);
      this.m_GameFrameworkScene              =  SceneManager.GetSceneAt(0);
      if (this.m_GameFrameworkScene.IsValid())
        return;
      Log.Fatal("Game Framework scene is invalid.");
    }
  }

  private void Start()
  {
    BaseComponent component = GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Base component is invalid.");
    }
    else
    {
      this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
      if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
        Log.Fatal("Event component is invalid.");
      else if (component.EditorResourceMode)
        this.m_SceneManager.SetResourceManager(component.EditorResourceHelper);
      else
        this.m_SceneManager.SetResourceManager(GameFrameworkEntry.GetModule<IResourceManager>());
    }
  }

  public static string GetSceneName(string sceneAssetName)
  {
    if (string.IsNullOrEmpty(sceneAssetName))
    {
      Log.Error("Scene asset name is invalid.");
      return (string) null;
    }
    int num = sceneAssetName.LastIndexOf('/');
    if (num + 1 >= sceneAssetName.Length)
    {
      Log.Error<string>("Scene asset name '{0}' is invalid.", sceneAssetName);
      return (string) null;
    }
    string sceneName = sceneAssetName.Substring(num + 1);
    int length = sceneName.LastIndexOf(".unity");
    if (length > 0)
      sceneName = sceneName.Substring(0, length);
    return sceneName;
  }

  public bool SceneIsLoaded(string sceneAssetName)
  {
    return this.m_SceneManager.SceneIsLoaded(sceneAssetName);
  }

  public string[] GetLoadedSceneAssetNames() => this.m_SceneManager.GetLoadedSceneAssetNames();

  public void GetLoadedSceneAssetNames(List<string> results)
  {
    this.m_SceneManager.GetLoadedSceneAssetNames(results);
  }

  public bool SceneIsLoading(string sceneAssetName)
  {
    return this.m_SceneManager.SceneIsLoading(sceneAssetName);
  }

  public string[] GetLoadingSceneAssetNames() => this.m_SceneManager.GetLoadingSceneAssetNames();

  public void GetLoadingSceneAssetNames(List<string> results)
  {
    this.m_SceneManager.GetLoadingSceneAssetNames(results);
  }

  public bool SceneIsUnloading(string sceneAssetName)
  {
    return this.m_SceneManager.SceneIsUnloading(sceneAssetName);
  }

  public string[] GetUnloadingSceneAssetNames()
  {
    return this.m_SceneManager.GetUnloadingSceneAssetNames();
  }

  public void GetUnloadingSceneAssetNames(List<string> results)
  {
    this.m_SceneManager.GetUnloadingSceneAssetNames(results);
  }

  public bool HasScene(string sceneAssetName)
  {
    if (string.IsNullOrEmpty(sceneAssetName))
    {
      Log.Error("Scene asset name is invalid.");
      return false;
    }
    if (sceneAssetName.StartsWith("Assets/", StringComparison.Ordinal) && sceneAssetName.EndsWith(".unity", StringComparison.Ordinal))
      return this.m_SceneManager.HasScene(sceneAssetName);
    Log.Error<string>("Scene asset name '{0}' is invalid.", sceneAssetName);
    return false;
  }

  public void LoadScene(string sceneAssetName) => this.LoadScene(sceneAssetName, 0, (object) null);

  public void LoadScene(string sceneAssetName, int priority)
  {
    this.LoadScene(sceneAssetName, priority, (object) null);
  }

  public void LoadScene(string sceneAssetName, object userData)
  {
    this.LoadScene(sceneAssetName, 0, userData);
  }

  public void LoadScene(string sceneAssetName, int priority, object userData)
  {
    if (string.IsNullOrEmpty(sceneAssetName))
      Log.Error("Scene asset name is invalid.");
    else if (!sceneAssetName.StartsWith("Assets/", StringComparison.Ordinal) || !sceneAssetName.EndsWith(".unity", StringComparison.Ordinal))
      Log.Error<string>("Scene asset name '{0}' is invalid.", sceneAssetName);
    else
      this.m_SceneManager.LoadScene(sceneAssetName, priority, userData);
  }

  public void UnloadScene(string sceneAssetName) => this.UnloadScene(sceneAssetName, (object) null);

  public void UnloadScene(string sceneAssetName, object userData)
  {
    if (string.IsNullOrEmpty(sceneAssetName))
      Log.Error("Scene asset name is invalid.");
    else if (!sceneAssetName.StartsWith("Assets/", StringComparison.Ordinal) || !sceneAssetName.EndsWith(".unity", StringComparison.Ordinal))
    {
      Log.Error<string>("Scene asset name '{0}' is invalid.", sceneAssetName);
    }
    else
    {
      this.m_SceneManager.UnloadScene(sceneAssetName, userData);
      this.m_SceneOrder.Remove(sceneAssetName);
    }
  }

  public void SetSceneOrder(string sceneAssetName, int sceneOrder)
  {
    if (string.IsNullOrEmpty(sceneAssetName))
      Log.Error("Scene asset name is invalid.");
    else if (!sceneAssetName.StartsWith("Assets/", StringComparison.Ordinal) || !sceneAssetName.EndsWith(".unity", StringComparison.Ordinal))
      Log.Error<string>("Scene asset name '{0}' is invalid.", sceneAssetName);
    else if (this.SceneIsLoading(sceneAssetName))
      this.m_SceneOrder[sceneAssetName] = sceneOrder;
    else if (this.SceneIsLoaded(sceneAssetName))
    {
      this.m_SceneOrder[sceneAssetName] = sceneOrder;
      this.RefreshSceneOrder();
    }
    else
      Log.Error<string>("Scene '{0}' is not loaded or loading.", sceneAssetName);
  }

  public void RefreshMainCamera() => this.m_MainCamera = Camera.main;

  private void RefreshSceneOrder()
  {
    if (this.m_SceneOrder.Count > 0)
    {
      string sceneAssetName = (string) null;
      int num = 0;
      foreach (KeyValuePair<string, int> keyValuePair in this.m_SceneOrder)
      {
        if (!this.SceneIsLoading(keyValuePair.Key))
        {
          if (sceneAssetName == null)
          {
            sceneAssetName = keyValuePair.Key;
            num = keyValuePair.Value;
          }
          else if (keyValuePair.Value > num)
          {
            sceneAssetName = keyValuePair.Key;
            num = keyValuePair.Value;
          }
        }
      }
      if (sceneAssetName == null)
      {
        this.SetActiveScene(this.m_GameFrameworkScene);
      }
      else
      {
        UnityEngine.SceneManagement.Scene sceneByName = SceneManager.GetSceneByName(SceneComponent.GetSceneName(sceneAssetName));
        if (!sceneByName.IsValid())
          Log.Error<string>("Active scene '{0}' is invalid.", sceneAssetName);
        else
          this.SetActiveScene(sceneByName);
      }
    }
    else
      this.SetActiveScene(this.m_GameFrameworkScene);
  }

  private void SetActiveScene(UnityEngine.SceneManagement.Scene activeScene)
  {
    UnityEngine.SceneManagement.Scene activeScene1 = SceneManager.GetActiveScene();
    if (activeScene1 != activeScene)
    {
      SceneManager.SetActiveScene(activeScene);
      this.m_EventComponent.Fire((object) this, (GameEventArgs) ActiveSceneChangedEventArgs.Create(activeScene1, activeScene));
    }
    this.RefreshMainCamera();
  }

  private void OnLoadSceneSuccess(object sender, GameFramework.Scene.LoadSceneSuccessEventArgs e)
  {
    if (!this.m_SceneOrder.ContainsKey(e.SceneAssetName))
      this.m_SceneOrder.Add(e.SceneAssetName, 0);
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadSceneSuccessEventArgs.Create(e));
    this.RefreshSceneOrder();
  }

  private void OnLoadSceneFailure(object sender, GameFramework.Scene.LoadSceneFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadSceneFailureEventArgs.Create(e));
  }

  private void OnLoadSceneUpdate(object sender, GameFramework.Scene.LoadSceneUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadSceneUpdateEventArgs.Create(e));
  }

  private void OnLoadSceneDependencyAsset(object sender, GameFramework.Scene.LoadSceneDependencyAssetEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadSceneDependencyAssetEventArgs.Create(e));
  }

  private void OnUnloadSceneSuccess(object sender, GameFramework.Scene.UnloadSceneSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) UnloadSceneSuccessEventArgs.Create(e));
    this.m_SceneOrder.Remove(e.SceneAssetName);
    this.RefreshSceneOrder();
  }

  private void OnUnloadSceneFailure(object sender, GameFramework.Scene.UnloadSceneFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) UnloadSceneFailureEventArgs.Create(e));
  }
}
