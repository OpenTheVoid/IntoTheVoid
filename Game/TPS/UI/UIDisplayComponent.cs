// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIDisplayComponent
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
public class UIDisplayComponent : MonoBehaviour
{
  private CommonEntityData _entityLoadData;
  private Action _disPoeCallBack;

  private TPSFramework.CreateBeObjectSuccessCallback OnShowEntity { get; set; }

  public void StartLoad(int displayResID, Action<BaseObject> cb = null)
  {
    if (displayResID <= 0)
      return;
    if (this.OnShowEntity == null)
    {
      TPSFramework.CreateBeObjectSuccessCallback objectSuccessCallback;
      this.OnShowEntity = objectSuccessCallback = (TPSFramework.CreateBeObjectSuccessCallback) (e =>
      {
        this.SetRenderState();
        this.SetCamera((BaseObject) e);
        this.SetEntityPosition((BaseObject) e);
        Action<BaseObject> action = cb;
        if (action == null)
          return;
        action((BaseObject) e);
      });
    }
    this._entityLoadData = EntityExtension.Show3DUIEntity(displayResID, this.OnShowEntity);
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

  public void Dispose()
  {
    Action disPoeCallBack = this._disPoeCallBack;
    if (disPoeCallBack != null)
      disPoeCallBack();
    this._disPoeCallBack = (Action) null;
    this.OnShowEntity = (TPSFramework.CreateBeObjectSuccessCallback) null;
  }

  private void SetCamera(BaseObject entity)
  {
    if ((bool) (UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera)
      TimelineManager.SetCinemachineBrainEnabled(false);
    Transform childByName = entity.transform.FindChildByName("Camera");
    if (!(bool) (UnityEngine.Object) childByName)
      return;
    Camera renderCamera = childByName.GetComponent<Camera>();
    renderCamera.depth = -1f;
    this._disPoeCallBack = (Action) (() =>
    {
      Singleton<CameraManager>.instance.RmvCameraToStack(renderCamera);
      this._entityLoadData?.OnRecycle();
      this._entityLoadData = (CommonEntityData) null;
    });
  }

  public void SetRenderState()
  {
    RenderMachineMgr.EnterState(RenderStateType.SkyCameraDisplayState);
  }

  private void SetEntityPosition(BaseObject entity)
  {
    entity.transform.position = new Vector3(-999f, -999f, -999f);
  }
}
