// Decompiled with JetBrains decompiler
// Type: MonoEventManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.Quest;
using UnityEngine;

#nullable disable
public class MonoEventManager : MonoSingleton<MonoEventManager>
{
  public static ApplicationVoidCallback s_OnApplicationQuit;
  public static ApplicationBoolCallback s_OnApplicationPause;
  public static ApplicationBoolCallback s_OnApplicationFocus;
  public static ApplicationVoidCallback s_OnApplicationUpdate;
  public static ApplicationVoidCallback s_OnApplicationFixedUpdate;
  public static ApplicationVoidCallback s_OnApplicationOnGUI;
  public static ApplicationVoidCallback s_OnApplicationOnDrawGizmos;
  public static ApplicationVoidCallback s_OnApplicationLateUpdate;

  protected override void OnAwake()
  {
    base.OnAwake();
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
  }

  private void OnApplicationQuit()
  {
    if (MonoEventManager.s_OnApplicationQuit == null)
      return;
    try
    {
      MonoEventManager.s_OnApplicationQuit();
      ResourceManager.ShutDown();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("程序退出报错" + ex.ToString()));
    }
  }

  private void OnApplicationPause(bool pauseStatus)
  {
    if (MonoEventManager.s_OnApplicationPause == null)
      return;
    try
    {
      MonoEventManager.s_OnApplicationPause(pauseStatus);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  private void OnApplicationFocus(bool focusStatus)
  {
    if (MonoEventManager.s_OnApplicationFocus == null)
      return;
    try
    {
      MonoEventManager.s_OnApplicationFocus(focusStatus);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  protected override void Update()
  {
    if (MonoEventManager.s_OnApplicationUpdate != null)
      MonoEventManager.s_OnApplicationUpdate();
    Singleton<QuestManager>.GetInstance().Update(Time.deltaTime, Time.unscaledDeltaTime);
    Singleton<QualityManager>.GetInstance().Update(Time.deltaTime, Time.unscaledDeltaTime);
    Singleton<SDKManager>.GetInstance().Update(Time.deltaTime, Time.unscaledDeltaTime);
  }

  private void LateUpdate()
  {
    if (MonoEventManager.s_OnApplicationLateUpdate != null)
      MonoEventManager.s_OnApplicationLateUpdate();
    Singleton<QuestManager>.GetInstance().LateUpdate();
  }

  private void FixedUpdate()
  {
    if (MonoEventManager.s_OnApplicationFixedUpdate == null)
      return;
    MonoEventManager.s_OnApplicationFixedUpdate();
  }

  private void OnGUI()
  {
    if (MonoEventManager.s_OnApplicationOnGUI == null)
      return;
    MonoEventManager.s_OnApplicationOnGUI();
  }

  private void OnDrawGizmos()
  {
    if (MonoEventManager.s_OnApplicationOnDrawGizmos == null)
      return;
    MonoEventManager.s_OnApplicationOnDrawGizmos();
  }
}
