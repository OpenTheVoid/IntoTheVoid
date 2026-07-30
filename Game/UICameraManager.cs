// Decompiled with JetBrains decompiler
// Type: UICameraManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
public class UICameraManager : Singleton<UICameraManager>
{
  public const int camera3dDepthDefault = 90;
  public const int cameraUIDepthDefault = 100;
  public const int camera3dDepthBattle = 110;
  private Camera _MainCamera;
  private Camera _uiCamera;
  private AkAudioListener _uiCameraAkAudioListener;
  private Camera _d3Camera;
  private Camera _ComicCamera;
  private UniversalAdditionalCameraData _ctrlCamera;

  public Camera MainCamera
  {
    get
    {
      return !((Object) this._MainCamera == (Object) null) ? this._MainCamera : (this._MainCamera = Camera.main);
    }
  }

  public Camera uiCamera
  {
    get
    {
      if (!(bool) (Object) this._uiCamera)
      {
        Transform uiCamera = GameUIManager.Instance.GetUICamera();
        this._uiCamera = (Object) uiCamera != (Object) null ? uiCamera.GetComponent<Camera>() : (Camera) null;
      }
      if (!(bool) (Object) this._uiCamera)
        LogManager.LogError("Dont Find UICamera");
      return this._uiCamera;
    }
  }

  public AkAudioListener UICameraAudioListener
  {
    get
    {
      if (!(bool) (Object) this._uiCameraAkAudioListener)
        this._uiCameraAkAudioListener = this.uiCamera?.GetComponent<AkAudioListener>();
      int num = (bool) (Object) this._uiCameraAkAudioListener ? 1 : 0;
      return this._uiCameraAkAudioListener;
    }
  }

  public Camera d3Camera
  {
    get
    {
      if (!(bool) (Object) this._d3Camera)
      {
        Transform transform = GameUIManager.Instance.GetworldCameraTra();
        this._d3Camera = (Object) transform != (Object) null ? transform.GetComponent<Camera>() : (Camera) null;
      }
      if (!(bool) (Object) this._d3Camera)
        LogManager.LogError("Dont Find 3DCamera");
      return this._d3Camera;
    }
  }

  public Camera comicCamera
  {
    get
    {
      if (!(bool) (Object) this._ComicCamera)
        this._ComicCamera = GameEntry.Lua.GetComicCamera();
      if (!(bool) (Object) this._ComicCamera)
        LogManager.LogError("Dont Find ComicCamera");
      return this._ComicCamera;
    }
  }

  public UniversalAdditionalCameraData ctrlCamera
  {
    get
    {
      if (!(bool) (Object) this._ctrlCamera)
      {
        Transform ctrlCamera = GameUIManager.Instance.GetCtrlCamera();
        this._ctrlCamera = (Object) ctrlCamera != (Object) null ? ctrlCamera.GetComponent<UniversalAdditionalCameraData>() : (UniversalAdditionalCameraData) null;
      }
      if (!(bool) (Object) this._ctrlCamera)
        LogManager.LogError("Dont Find CtrlCamera");
      return this._ctrlCamera;
    }
  }

  public bool CtrlCamIsBaseType() => this.ctrlCamera.renderType == CameraRenderType.Base;

  public void SetMainCameraLayers(int layerMask)
  {
    if (!((Object) this.uiCamera != (Object) null))
      return;
    this.uiCamera.cullingMask = layerMask;
  }

  public int GetUICameraLayers()
  {
    return !((Object) this.uiCamera != (Object) null) ? 0 : this.uiCamera.cullingMask;
  }

  public void EnterBattle()
  {
    if ((Object) this.ctrlCamera != (Object) null)
      this.ctrlCamera.gameObject.CustomActive(false);
    if (!((Object) this.d3Camera != (Object) null))
      return;
    this.d3Camera.gameObject.CustomActive(false);
  }

  public void ExitBattle()
  {
    this.ctrlCamera.gameObject.CustomActive(true);
    this.d3Camera.gameObject.CustomActive(true);
  }

  public void RestoreCtrlCamera()
  {
    this.ctrlCamera.renderType = CameraRenderType.Base;
    if (!this.ctrlCamera.cameraStack.Contains(this.comicCamera))
      this.ctrlCamera.cameraStack.Add(this.comicCamera);
    if (!this.ctrlCamera.cameraStack.Contains(this.uiCamera))
      this.ctrlCamera.cameraStack.Add(this.uiCamera);
    if (this.ctrlCamera.cameraStack.Contains(this.d3Camera))
      return;
    this.AddCameraToCtrlCameraStack(this.d3Camera);
  }

  public bool MoveCtrlStackToTargetCam(UniversalAdditionalCameraData targetCamera)
  {
    if (!(bool) (Object) targetCamera)
      return false;
    if (targetCamera.renderType == CameraRenderType.Overlay)
    {
      LogManager.LogError($"targetCamera={targetCamera} 的RenderType=Overlay 请设置为Base在添加");
      return false;
    }
    if (this.ctrlCamera.renderType == CameraRenderType.Overlay)
      return false;
    List<Camera> cameraStack = this.ctrlCamera.cameraStack;
    targetCamera.cameraStack.AddRange((IEnumerable<Camera>) cameraStack);
    this.ctrlCamera.cameraStack.RemoveRange(0, cameraStack.Count);
    this.ctrlCamera.renderType = CameraRenderType.Overlay;
    return true;
  }

  public bool RmvCameraToCtrlCameraStack(Camera targetCamera)
  {
    if ((Object) targetCamera == (Object) null || (Object) this.ctrlCamera == (Object) null || this.ctrlCamera.renderType == CameraRenderType.Overlay || !this.ctrlCamera.cameraStack.Contains(targetCamera))
      return false;
    this.ctrlCamera.cameraStack.Remove(targetCamera);
    return true;
  }

  public bool AddCameraToCtrlCameraStack(Camera targetCamera, int index = 0)
  {
    if ((Object) targetCamera == (Object) null)
      return false;
    UniversalAdditionalCameraData component = targetCamera.GetComponent<UniversalAdditionalCameraData>();
    if (!(bool) (Object) this.ctrlCamera || !(bool) (Object) component)
      return false;
    if (this.ctrlCamera.renderType == CameraRenderType.Overlay)
    {
      LogManager.LogError("CtrlCamera 的RenderType=Overlay 请设置为Base在添加");
      return false;
    }
    if (this.ctrlCamera.cameraStack.Contains(targetCamera))
      return false;
    component.renderType = CameraRenderType.Overlay;
    this.ctrlCamera.cameraStack.Insert(index, targetCamera);
    return true;
  }

  public bool Set3DCameraStack(bool stackTop = false)
  {
    List<Camera> cameraStack = Singleton<CameraManager>.instance._stackCamerUniversal.cameraStack;
    if (!cameraStack.Contains(this.d3Camera))
      return false;
    cameraStack.Remove(this.d3Camera);
    if (stackTop)
    {
      cameraStack.Add(this.d3Camera);
      this.d3Camera.depth = 110f;
    }
    else
    {
      cameraStack.Insert(0, this.d3Camera);
      this.d3Camera.depth = 90f;
    }
    return true;
  }

  public void ResetCameraDepth()
  {
    this.d3Camera.depth = 90f;
    this.uiCamera.depth = 100f;
  }

  public void SetUIAudioListenerActive(bool active)
  {
    if (!((Object) this.UICameraAudioListener != (Object) null))
      return;
    ((Behaviour) this.UICameraAudioListener).enabled = active;
  }
}
