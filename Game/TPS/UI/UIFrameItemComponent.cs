// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIFrameItemComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using System;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class UIFrameItemComponent : MonoBehaviour
{
  private int entityResID;
  private CommonEntityData entityLoadData;
  private BaseObject entityObject;
  private BaseObject skinObject;
  private bool isDispose;
  private Camera renderCam;
  private Action<BaseObject> _loadCallBack;

  public void ShowModel(int resID, Action<BaseObject> loadCallBack = null)
  {
    this.entityResID = resID;
    this.isDispose = false;
    this._loadCallBack = loadCallBack;
    this.LoadEntity();
  }

  public void AddPlayableStopAction(PlayableDirector playable, Action action)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null)
      return;
    playable.stopped += (Action<PlayableDirector>) (temp =>
    {
      Action action1 = action;
      if (action1 == null)
        return;
      action1();
    });
  }

  private void LoadEntity()
  {
    this.entityLoadData = EntityExtension.Show3DUIEntity(this.entityResID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      this.entityObject = (BaseObject) entity;
      this.EntityLoadEndFun();
    }));
  }

  private void EntityLoadEndFun()
  {
    Transform transform = this.entityObject.transform;
    PrefabLightmapData componentInChildren = transform.GetComponentInChildren<PrefabLightmapData>();
    if ((bool) (UnityEngine.Object) componentInChildren)
      componentInChildren.ReActive();
    transform.transform.position = new Vector3(999f, 999f, 999f);
    transform.gameObject.CustomActive(true);
    Transform childByName = transform.FindChildByName("Camera");
    if ((bool) (UnityEngine.Object) childByName)
    {
      this.renderCam = childByName.GetComponent<Camera>();
      Singleton<CameraManager>.instance.AddCameraToStack(this.renderCam, 0);
      Singleton<CameraManager>.instance.MainCamera.clearFlags = CameraClearFlags.Nothing;
      Singleton<QualityManager>.instance.SetCameraAA(this.renderCam, Singleton<QualityManager>.instance.antiAliasingType);
    }
    Action<BaseObject> loadCallBack = this._loadCallBack;
    if (loadCallBack == null)
      return;
    loadCallBack(this.entityObject);
  }

  private void OnDisable()
  {
    if (!(bool) (UnityEngine.Object) this.entityObject)
      return;
    this.entityObject.gameObject.CustomActive(false);
  }

  public void Dispose()
  {
    if ((UnityEngine.Object) this.entityObject != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity(this.entityObject);
    else if (this.entityLoadData != null)
      GameEntry.Entity.HideEntity(this.entityLoadData.Id);
    if ((UnityEngine.Object) this.skinObject != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity(this.skinObject);
    this.entityLoadData = (CommonEntityData) null;
    this.entityObject = (BaseObject) null;
    this.skinObject = (BaseObject) null;
    Singleton<CameraManager>.instance.MainCamera.clearFlags = CameraClearFlags.Skybox;
    Singleton<CameraManager>.instance.RmvCameraToStack(this.renderCam);
  }
}
