// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UIForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.UI;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class UIForm : MonoBehaviour, IUIForm
{
  private int m_SerialId;
  private string m_UIFormAssetName;
  private IUIGroup m_UIGroup;
  private int m_DepthInUIGroup;
  private bool m_PauseCoveredUIForm;
  private UIFormLogic m_UIFormLogic;

  public int SerialId => this.m_SerialId;

  public string UIFormAssetName => this.m_UIFormAssetName;

  public object Handle => (object) this.gameObject;

  public IUIGroup UIGroup => this.m_UIGroup;

  public int DepthInUIGroup => this.m_DepthInUIGroup;

  public bool PauseCoveredUIForm => this.m_PauseCoveredUIForm;

  public UIFormLogic Logic => this.m_UIFormLogic;

  public void OnInit(
    int serialId,
    string uiFormAssetName,
    IUIGroup uiGroup,
    bool pauseCoveredUIForm,
    bool isNewInstance,
    object userData)
  {
    this.m_SerialId = serialId;
    this.m_UIFormAssetName = uiFormAssetName;
    this.m_UIGroup = uiGroup;
    this.m_DepthInUIGroup = 0;
    this.m_PauseCoveredUIForm = pauseCoveredUIForm;
    if (!isNewInstance)
      return;
    this.m_UIFormLogic = this.GetComponent<UIFormLogic>();
    if ((UnityEngine.Object) this.m_UIFormLogic == (UnityEngine.Object) null)
    {
      Log.Error<string>("UI form '{0}' can not get UI form logic.", uiFormAssetName);
    }
    else
    {
      try
      {
        this.m_UIFormLogic.OnInit(userData);
      }
      catch (Exception ex)
      {
        Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnInit with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
      }
    }
  }

  public void OnRecycle()
  {
    try
    {
      this.m_UIFormLogic.OnRecycle();
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnRecycle with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
    this.m_SerialId = 0;
    this.m_DepthInUIGroup = 0;
    this.m_PauseCoveredUIForm = true;
  }

  public void OnOpen(object userData)
  {
    try
    {
      this.m_UIFormLogic.OnOpen(userData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnOpen with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnClose(bool isShutdown, object userData)
  {
    try
    {
      this.m_UIFormLogic.OnClose(isShutdown, userData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnClose with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnPause()
  {
    try
    {
      this.m_UIFormLogic.OnPause();
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnPause with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnResume()
  {
    try
    {
      this.m_UIFormLogic.OnResume();
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnResume with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnCover()
  {
    try
    {
      this.m_UIFormLogic.OnCover();
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnCover with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnReveal()
  {
    try
    {
      this.m_UIFormLogic.OnReveal();
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnReveal with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnRefocus(object userData)
  {
    try
    {
      this.m_UIFormLogic.OnRefocus(userData);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnRefocus with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    try
    {
      this.m_UIFormLogic.OnUpdate(elapseSeconds, realElapseSeconds);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnUpdate with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }

  public void OnDepthChanged(int uiGroupDepth, int depthInUIGroup)
  {
    this.m_DepthInUIGroup = depthInUIGroup;
    try
    {
      this.m_UIFormLogic.OnDepthChanged(uiGroupDepth, depthInUIGroup);
    }
    catch (Exception ex)
    {
      Log.Error<int, string, Exception>("UI form '[{0}]{1}' OnDepthChanged with exception '{2}'.", this.m_SerialId, this.m_UIFormAssetName, ex);
    }
  }
}
