// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPUpdateDelegator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Caching;
using BestHTTP.Cookies;
using System;
using System.Threading;
using UnityEngine;

#nullable disable
namespace BestHTTP;

[ExecuteInEditMode]
public sealed class HTTPUpdateDelegator : MonoBehaviour
{
  public static Func<bool> OnBeforeApplicationQuit;
  private static bool IsSetupCalled;

  public static HTTPUpdateDelegator Instance { get; private set; }

  public static bool IsCreated { get; private set; }

  public static bool IsThreaded { get; set; }

  public static bool IsThreadRunning { get; private set; }

  public static int ThreadFrequencyInMS { get; set; }

  static HTTPUpdateDelegator() => HTTPUpdateDelegator.ThreadFrequencyInMS = 100;

  public static void CheckInstance()
  {
    try
    {
      if (HTTPUpdateDelegator.IsCreated)
        return;
      GameObject gameObject1 = GameObject.Find("HTTP Update Delegator");
      if ((UnityEngine.Object) gameObject1 != (UnityEngine.Object) null)
        HTTPUpdateDelegator.Instance = gameObject1.GetComponent<HTTPUpdateDelegator>();
      if ((UnityEngine.Object) HTTPUpdateDelegator.Instance == (UnityEngine.Object) null)
      {
        GameObject gameObject2 = new GameObject("HTTP Update Delegator");
        gameObject2.hideFlags = HideFlags.HideAndDontSave;
        HTTPUpdateDelegator.Instance = gameObject2.AddComponent<HTTPUpdateDelegator>();
      }
      HTTPUpdateDelegator.IsCreated = true;
    }
    catch
    {
      HTTPManager.Logger.Error(nameof (HTTPUpdateDelegator), "Please call the BestHTTP.HTTPManager.Setup() from one of Unity's event(eg. awake, start) before you send any request!");
    }
  }

  private void Setup()
  {
    HTTPCacheService.SetupCacheFolder();
    CookieJar.SetupFolder();
    CookieJar.Load();
    if (HTTPUpdateDelegator.IsThreaded)
      new Thread(new ParameterizedThreadStart(this.ThreadFunc)).Start();
    HTTPUpdateDelegator.IsSetupCalled = true;
  }

  private void ThreadFunc(object obj)
  {
    HTTPManager.Logger.Information(nameof (HTTPUpdateDelegator), "Update Thread Started");
    try
    {
      HTTPUpdateDelegator.IsThreadRunning = true;
      while (HTTPUpdateDelegator.IsThreadRunning)
      {
        HTTPManager.OnUpdate();
        Thread.Sleep(HTTPUpdateDelegator.ThreadFrequencyInMS);
      }
    }
    finally
    {
      HTTPManager.Logger.Information(nameof (HTTPUpdateDelegator), "Update Thread Ended");
    }
  }

  private void Update()
  {
    if (!HTTPUpdateDelegator.IsSetupCalled)
    {
      HTTPUpdateDelegator.IsSetupCalled = true;
      this.Setup();
    }
    if (HTTPUpdateDelegator.IsThreaded)
      return;
    HTTPManager.OnUpdate();
  }

  private void OnDisable() => this.OnApplicationQuit();

  private void OnApplicationQuit()
  {
    if (HTTPUpdateDelegator.OnBeforeApplicationQuit != null)
    {
      try
      {
        if (!HTTPUpdateDelegator.OnBeforeApplicationQuit())
        {
          HTTPManager.Logger.Information(nameof (HTTPUpdateDelegator), "OnBeforeApplicationQuit call returned false, postponing plugin shutdown.");
          return;
        }
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception(nameof (HTTPUpdateDelegator), string.Empty, ex);
      }
    }
    HTTPUpdateDelegator.IsThreadRunning = false;
    if (!HTTPUpdateDelegator.IsCreated)
      return;
    HTTPUpdateDelegator.IsCreated = false;
    HTTPManager.OnQuit();
  }
}
