// Decompiled with JetBrains decompiler
// Type: CameraControlBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class CameraControlBehaviour : PlayableBehaviour
{
  public LayerMask cullingMask = (LayerMask) LayerManager.Default;
  public float fieldOfView;
  public bool fovIsAdd;
  public Vector3 lookOffset;
  public bool offsetIsAdd;
  private LayerMask originCullingMask = (LayerMask) LayerManager.Default;
  public bool setCullingMask;
  public bool setFOV;
  public bool setOffset;
  public ThirdPerson thirdPerson;
  public UnityEngine.Camera _camera;

  public override void OnGraphStart(Playable playable)
  {
    if (this.thirdPerson == null)
      return;
    if ((Object) this._camera == (Object) null)
      this._camera = Singleton<CameraManager>.instance.MainCamera;
    this.originCullingMask = (LayerMask) this._camera.cullingMask;
  }

  public override void OnGraphStop(Playable playable)
  {
    if (this.thirdPerson == null)
      return;
    this.thirdPerson.ResetFov3();
    this.thirdPerson.ResetLookOffset3();
    if ((Object) this._camera == (Object) null)
      this._camera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) this._camera || this._camera.cullingMask == (int) this.originCullingMask)
      return;
    this._camera.cullingMask = (int) this.originCullingMask;
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this.thirdPerson == null)
      return;
    if ((Object) this._camera == (Object) null)
      this._camera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) this._camera || this._camera.cullingMask == (int) this.cullingMask)
      return;
    this._camera.cullingMask = (int) this.cullingMask;
  }

  public override void OnBehaviourPause(Playable playable, FrameData info)
  {
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    if (PlayableExtensions.GetPlayState<Playable>(playable) != PlayState.Playing)
      return;
    int inputCount = PlayableExtensions.GetInputCount<Playable>(playable);
    if (inputCount == 0)
      return;
    int num1 = 0;
    int inputPort1 = -1;
    int inputPort2 = -1;
    float t = 1f;
    for (int index = 0; index < inputCount; ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      if ((double) inputWeight > 0.0 && ((ScriptPlayable<CameraControlBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour() != null)
      {
        inputPort1 = inputPort2;
        inputPort2 = index;
        t = inputWeight;
        if (++num1 == 2)
          break;
      }
    }
    bool flag = false;
    switch (num1)
    {
      case 1:
        if ((double) t < 1.0)
        {
          Playable input = PlayableExtensions.GetInput<Playable>(playable, inputPort2);
          if (PlayableExtensions.GetTime<Playable>(input) > PlayableExtensions.GetDuration<Playable>(input) / 2.0)
          {
            flag = true;
            break;
          }
          break;
        }
        break;
      case 2:
        Playable input1 = PlayableExtensions.GetInput<Playable>(playable, inputPort2);
        Playable input2 = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
        flag = PlayableExtensions.GetTime<Playable>(input1) >= PlayableExtensions.GetTime<Playable>(input2);
        if (PlayableExtensions.GetTime<Playable>(input1) == PlayableExtensions.GetTime<Playable>(input2))
        {
          flag = PlayableExtensions.GetDuration<Playable>(input1) < PlayableExtensions.GetDuration<Playable>(input2);
          break;
        }
        break;
    }
    if (flag)
    {
      int num2 = inputPort2;
      int num3 = inputPort1;
      inputPort1 = num2;
      inputPort2 = num3;
      t = 1f - t;
    }
    if (inputPort1 < 0 && inputPort2 < 0)
      return;
    ThirdPerson thirdPerson = (ThirdPerson) null;
    float a1 = 0.0f;
    Vector3 a2 = Vector3.zero;
    if (inputPort1 >= 0)
    {
      CameraControlBehaviour behaviour = ((ScriptPlayable<CameraControlBehaviour>) PlayableExtensions.GetInput<Playable>(playable, inputPort1)).GetBehaviour();
      thirdPerson = behaviour.thirdPerson;
      a1 = behaviour.fieldOfView;
      a2 = behaviour.lookOffset;
    }
    bool isAdd1 = true;
    bool isAdd2 = true;
    float b1 = a1;
    Vector3 b2 = a2;
    if (inputPort2 >= 0)
    {
      CameraControlBehaviour behaviour = ((ScriptPlayable<CameraControlBehaviour>) PlayableExtensions.GetInput<Playable>(playable, inputPort2)).GetBehaviour();
      if (thirdPerson == null)
        thirdPerson = behaviour.thirdPerson;
      b1 = behaviour.fieldOfView;
      b2 = behaviour.lookOffset;
      isAdd1 = behaviour.fovIsAdd;
      isAdd2 = behaviour.offsetIsAdd;
      if ((Object) this._camera == (Object) null)
        this._camera = Singleton<CameraManager>.instance.MainCamera;
      if ((bool) (Object) this._camera && this._camera.cullingMask != (int) behaviour.cullingMask)
        this._camera.cullingMask = (int) behaviour.cullingMask;
    }
    if (thirdPerson == null)
      return;
    float fov = Mathf.Lerp(a1, b1, t);
    Vector3 offset = Vector3.Lerp(a2, b2, t);
    if (this.setFOV)
      thirdPerson.SetFov3(isAdd1, fov);
    if (!this.setOffset)
      return;
    thirdPerson.SetLookOffset3(isAdd2, offset);
  }
}
