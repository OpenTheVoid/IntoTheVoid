// Decompiled with JetBrains decompiler
// Type: SwitchCinemachineComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SwitchCinemachineComponent : EntityComponentBase
{
  public SharedPInt CameraIndex;
  public SharedPBool UseLerp;
  public SharedPInt FadeInTime;
  public SharedPInt ExistTime;
  public SharedPInt FadeOutTime;
  private static CoroutineHandle handle;
  private const float delayStartTime = 0.1f;

  public override void OnAwake(int uid)
  {
    this.CameraIndex?.SafeSetReferenceID(uid);
    this.UseLerp?.SafeSetReferenceID(uid);
    this.FadeInTime?.SafeSetReferenceID(uid);
    this.ExistTime?.SafeSetReferenceID(uid);
    this.FadeOutTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SwitchCinemachineComponent cinemachineComponent = ReferencePool.Acquire<SwitchCinemachineComponent>();
    cinemachineComponent.CameraIndex = this.CameraIndex?.Copy();
    cinemachineComponent.UseLerp = this.UseLerp?.Copy();
    cinemachineComponent.FadeInTime = this.FadeInTime?.Copy();
    cinemachineComponent.ExistTime = this.ExistTime?.Copy();
    cinemachineComponent.FadeOutTime = this.FadeOutTime?.Copy();
    return (IComponent) cinemachineComponent;
  }

  public override void Clear()
  {
    SharedPInt cameraIndex = this.CameraIndex;
    if (cameraIndex != null)
      ((IReference) cameraIndex).Release();
    SharedPBool useLerp = this.UseLerp;
    if (useLerp != null)
      ((IReference) useLerp).Release();
    SharedPInt fadeInTime = this.FadeInTime;
    if (fadeInTime != null)
      ((IReference) fadeInTime).Release();
    SharedPInt existTime = this.ExistTime;
    if (existTime != null)
      ((IReference) existTime).Release();
    SharedPInt fadeOutTime = this.FadeOutTime;
    if (fadeOutTime == null)
      return;
    ((IReference) fadeOutTime).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt cameraIndex = this.CameraIndex;
    int index = cameraIndex != null ? cameraIndex.GetValue() : 0;
    SharedPBool useLerp = this.UseLerp;
    bool flag = useLerp != null && useLerp.GetValue();
    SharedPInt existTime1 = this.ExistTime;
    float num1 = (existTime1 != null ? (float) existTime1.GetValue() : 0.0f) / 1000f;
    SharedPInt fadeInTime1 = this.FadeInTime;
    float num2 = Mathf.Max((fadeInTime1 != null ? (float) fadeInTime1.GetValue() : 0.0f) / 1000f, 0.1f);
    SharedPInt fadeOutTime1 = this.FadeOutTime;
    float num3 = (fadeOutTime1 != null ? (float) fadeOutTime1.GetValue() : 0.0f) / 1000f;
    int num4 = flag ? 1 : 0;
    double fadeInTime2 = (double) num2;
    double fadeOutTime2 = (double) num3;
    double existTime2 = (double) num1;
    (bool, string) tuple = SwitchCinemachineComponent.Play(index, num4 != 0, (float) fadeInTime2, (float) fadeOutTime2, (float) existTime2);
    if (!tuple.Item1)
      LogManager.LogError(tuple.Item2);
    return tuple.Item1;
  }

  public static (bool, string) Play(
    int index,
    bool useLerp,
    float fadeInTime,
    float fadeOutTime,
    float existTime)
  {
    if (!Singleton<CameraManager>.instance.TryGetVirtualCamera(index, out CinemachineVirtualCamera _))
      return (false, $"场景内找不到序列号为{index}的虚拟相机");
    CinemachineBrain cameraBrain = Singleton<CameraManager>.instance.MainCamera.gameObject.SafeAddComponent<CinemachineBrain>();
    TimelineManager.SetCinemachineBrainEnabled(true);
    if (useLerp)
    {
      Singleton<CameraManager>.instance.GetCopyVirtualCamera();
      ((CinemachineVirtualCameraBase) targetVirtualCamera).m_Priority = -1;
      float timer = 0.0f;
      float startFadeOut = fadeInTime + existTime;
      float endFadeOut = fadeInTime + existTime + fadeOutTime;
      double timeframe = (double) fadeInTime + (double) existTime + (double) fadeOutTime + 0.10000000149011612;
      bool hasDone1 = false;
      bool hasDone2 = false;
      bool hasDone3 = false;
      Timing.KillCoroutines(SwitchCinemachineComponent.handle);
      Action action = (Action) (() =>
      {
        timer += Time.deltaTime;
        if ((double) timer >= 0.10000000149011612 && (double) timer < (double) startFadeOut && !hasDone1)
        {
          cameraBrain.m_DefaultBlend.m_Time = fadeInTime;
          ((CinemachineVirtualCameraBase) targetVirtualCamera).m_Priority = 1;
          hasDone1 = true;
        }
        else if ((double) timer >= (double) startFadeOut && (double) timer < (double) endFadeOut)
        {
          Singleton<CameraManager>.instance.GetCopyVirtualCamera();
          if (hasDone2)
            return;
          cameraBrain.m_DefaultBlend.m_Time = fadeOutTime;
          ((CinemachineVirtualCameraBase) targetVirtualCamera).m_Priority = -1;
          hasDone2 = true;
        }
        else
        {
          if ((double) timer < (double) endFadeOut || hasDone3)
            return;
          Singleton<CameraManager>.instance.HideVirtualCamera(index);
          Singleton<CameraManager>.instance.HideCopyAsVirtualCamera();
          hasDone3 = true;
        }
      });
      SwitchCinemachineComponent.handle = Timing.CallContinuously((float) timeframe, action);
    }
    else
    {
      Timing.KillCoroutines(SwitchCinemachineComponent.handle);
      SwitchCinemachineComponent.handle = Timing.CallDelayed(existTime, (Action) (() =>
      {
        Singleton<CameraManager>.instance.HideVirtualCamera(index);
        Singleton<CameraManager>.instance.HideCopyAsVirtualCamera();
      }));
    }
    return (true, (string) null);
  }

  public override bool OnExit()
  {
    CameraManager instance = Singleton<CameraManager>.instance;
    SharedPInt cameraIndex = this.CameraIndex;
    int index = cameraIndex != null ? cameraIndex.GetValue() : 0;
    instance.HideVirtualCamera(index);
    Singleton<CameraManager>.instance.HideCopyAsVirtualCamera();
    Timing.KillCoroutines(SwitchCinemachineComponent.handle);
    TimelineManager.SetCinemachineBrainEnabled(false);
    return true;
  }
}
