// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Move8DirCameraAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Input;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class Move8DirCameraAnimation : SkillControlComponent
{
  private Move8DirCameraAnimation.Move8DirCameraInfo curCameraInfo;
  private Move8DirCameraAnimation.Move8DirCameraInfo lastCameraInfo;
  public bool InputByAnimator;
  public Dictionary<Move8Dir, Move8DirCameraAnimation.Move8DirCameraInfo> Move8DirCameraInfos = new Dictionary<Move8Dir, Move8DirCameraAnimation.Move8DirCameraInfo>()
  {
    {
      Move8Dir.MoveR,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveRFW,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveFW,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveLFW,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveL,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveLBW,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveBW,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveRBW,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    },
    {
      Move8Dir.MoveIdle,
      Move8DirCameraAnimation.Move8DirCameraInfo.Default()
    }
  };

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (this.IsEndFrame(curFrame))
    {
      this.lastCameraInfo = (Move8DirCameraAnimation.Move8DirCameraInfo) null;
      this.curCameraInfo = (Move8DirCameraAnimation.Move8DirCameraInfo) null;
      if (!(skillUnit.OriginalCreator.beObject is CharacterObject beObject))
        return;
      beObject.ResetAimIdle();
    }
    else
    {
      if (!this.CanTrigger(skillUnit, curFrame, snapShot, reEnter))
        return;
      CharacterObject beObject = skillUnit.OriginalCreator.beObject as CharacterObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      Vector3 vector3;
      if (this.InputByAnimator)
      {
        AnimatorMonitor animatorMonitor = beObject.AnimatorMonitor;
        vector3 = (Vector3) new Vector2(animatorMonitor.HorizontalMovement, animatorMonitor.ForwardMovement);
      }
      else
      {
        UltimateCharacterLocomotionHandler locomotionHandler = beObject.CharacterLocomotionHandler;
        if ((UnityEngine.Object) locomotionHandler == (UnityEngine.Object) null)
          return;
        PlayerInput getPlayerInput = locomotionHandler.getPlayerInput;
        vector3 = (Vector3) new Vector2(getPlayerInput.GetAxis(locomotionHandler.HorizontalInputName), getPlayerInput.GetAxis(locomotionHandler.ForwardInputName));
      }
      if ((double) vector3.magnitude < 1.0 / 1000.0)
      {
        this.curCameraInfo = this.Move8DirCameraInfos[Move8Dir.MoveIdle];
      }
      else
      {
        float num = Mathf.Atan2(vector3.y, vector3.x);
        this.curCameraInfo = this.Move8DirCameraInfos[(double) vector3.magnitude < 1.0 / 1000.0 ? Move8Dir.MoveFW : (Move8Dir) (Mathf.RoundToInt((float) (8.0 * (double) num / 6.2831854820251465 + 8.0)) % 8)];
      }
      if (this.lastCameraInfo != null && this.lastCameraInfo == this.curCameraInfo)
        return;
      this.lastCameraInfo = this.curCameraInfo;
      if (!this.curCameraInfo.Enable || skillUnit.OriginalCreator != Singleton<CharacterManager>.instance.Character)
        return;
      this.CameraAnimation();
    }
  }

  public override void Stop(SkillUnitBase skillUnit, int frame)
  {
    base.Stop(skillUnit, frame);
    if (this.IsEndFrame(frame))
      return;
    this.lastCameraInfo = (Move8DirCameraAnimation.Move8DirCameraInfo) null;
    this.curCameraInfo = (Move8DirCameraAnimation.Move8DirCameraInfo) null;
    if (!(skillUnit.OriginalCreator.beObject is CharacterObject beObject))
      return;
    beObject.ResetAimIdle();
  }

  private void CameraAnimation()
  {
    if (!this.curCameraInfo.Enable)
      return;
    if (this.curCameraInfo.CameraInDex == -1)
      Singleton<CameraManager>.GetInstance().CameraAnimationByData(this.curCameraInfo.CameraInfo);
    else
      Singleton<CameraManager>.GetInstance().CameraAnimationByIndex(this.curCameraInfo.CameraInDex);
  }

  [Serializable]
  public class Move8DirCameraInfo
  {
    public bool Enable;
    public int CameraInDex;
    public CameraInfo CameraInfo = new CameraInfo()
    {
      forwardAxis = new Vector3(0.0f, 0.0f, 1f),
      lookOffset = new Vector3(0.0f, -1.2f, -4.5f),
      anchorOffset = new Vector3(0.0f, 3.5f, 0.0f),
      fov = 80f
    };

    public static Move8DirCameraAnimation.Move8DirCameraInfo Default()
    {
      return new Move8DirCameraAnimation.Move8DirCameraInfo()
      {
        Enable = false,
        CameraInDex = -1
      };
    }
  }
}
