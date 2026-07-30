// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BlendMixNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public struct BlendMixNode : ISkillNode, IWeightableNode
{
  private SkillBlendTreeEntry _mBlendTreeEntries;
  private ISkillNode[] _mSkillNodes;
  private AnimationMixerPlayable _parent;
  private AnimatorMonitor _mMonitor;
  private UltimateCharacterLocomotionHandler _characterHandler;
  private UltimateCharacterLocomotion _locomotion;
  private PlayerInput _playerInput;
  private int _lastOctant;
  private float _curCombatMixerWeight;
  private float _curCombatMixerSwitchVelocity;
  private Vector2 _currentPosition;
  private float _blendTimer;
  private float _curYaw;
  private float _curMagnitude;

  public int Port { get; set; }

  public AvatarMask SkillMask { get; set; }

  public bool IsAdditive { get; set; }

  public void Init(
    AnimationMixerPlayable mixer,
    SkillBlendAnimPlayableData[] blendData,
    AnimatorMonitor monitor,
    int skillId,
    int totalFrame,
    int startWeight = 1)
  {
    this._mMonitor = monitor;
    this._lastOctant = -1;
    this._characterHandler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(monitor.gameObject);
    if ((UnityEngine.Object) this._characterHandler != (UnityEngine.Object) null)
      this._playerInput = this._characterHandler.getPlayerInput;
    this._parent = mixer;
    this._mSkillNodes = new ISkillNode[blendData.Length];
    this._mBlendTreeEntries = new SkillBlendTreeEntry();
    this._mBlendTreeEntries.controller = new BlendTree2dSkillDirectional(monitor, PlayableExtensions.GetGraph<AnimationMixerPlayable>(mixer), blendData);
    this._mBlendTreeEntries.port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(mixer, this._mBlendTreeEntries.controller.GetRootPlayable(), 0, (float) startWeight);
    for (int index = 0; index < blendData.Length; ++index)
    {
      NormalNode normalNode = new NormalNode();
      normalNode.Init(mixer, (AnimPlayableData) blendData[index], skillId, monitor, totalFrame);
      this._mSkillNodes[index] = (ISkillNode) normalNode;
    }
  }

  public void SetWeight(float weight)
  {
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._parent, this._mBlendTreeEntries.port, weight);
  }

  public void Update(float curFrame, float clipTime)
  {
  }

  public float GetAnimDuration() => 1f;

  public ISkillNode SelectSkillNode()
  {
    this.IsAdditive = this.GetRawSwitchState().IsAdditive;
    return (ISkillNode) this;
  }

  private ISkillNode GetRawSwitchState()
  {
    Vector2 position = new Vector2(this._playerInput.GetAxis(this._characterHandler.HorizontalInputName), this._playerInput.GetAxis(this._characterHandler.ForwardInputName));
    if ((double) position.magnitude < 1.0 / 1000.0)
      return this._mSkillNodes[8];
    float num1 = Mathf.Atan2(position.y, position.x);
    int index = (double) position.magnitude < 1.0 / 1000.0 ? 2 : Mathf.RoundToInt((float) (8.0 * (double) num1 / 6.2831854820251465 + 8.0)) % 8;
    if (this._lastOctant != index)
    {
      this._curCombatMixerWeight = 0.0f;
      this._lastOctant = index;
    }
    float num2 = Mathf.InverseLerp(0.0f, 2f, (this._currentPosition - position).magnitude);
    this._curCombatMixerWeight = (double) this._blendTimer <= 0.0 ? 1f : Mathf.SmoothDamp(this._curCombatMixerWeight, 1f, ref this._curCombatMixerSwitchVelocity, this._blendTimer);
    this._curYaw = Mathf.LerpAngle(this._curYaw, (float) (-(double) this._mMonitor.AnimYaw + 90.0), num2 * 0.1f);
    this._curYaw %= 360f;
    float num3 = MathUtility.ClampInnerAngle(this._curYaw);
    float num4 = 10f;
    if ((double) num3 <= (double) num4 - 90.0 && (double) num3 >= -90.0 - (double) num4)
    {
      if (this._mMonitor.CurrentFaceDirection == AnimatorMonitor.FaceDirection.Left)
        num3 = -90f - num4;
      if (this._mMonitor.CurrentFaceDirection == AnimatorMonitor.FaceDirection.Right)
        num3 = num4 - 90f;
    }
    float f = num3 * ((float) Math.PI / 180f);
    float x;
    float y;
    if ((double) num3 >= -45.0 && (double) num3 < 45.0)
    {
      x = 1f;
      float num5 = x / Mathf.Cos(f);
      y = Mathf.Sin(f) * num5;
    }
    else if ((double) num3 >= 135.0 || (double) num3 < -135.0)
    {
      x = -1f;
      float num6 = x / Mathf.Cos(f);
      y = Mathf.Sin(f) * num6;
    }
    else if ((double) num3 >= 45.0 && (double) num3 < 135.0)
    {
      y = 1f;
      float num7 = y / Mathf.Sin(f);
      x = Mathf.Cos(f) * num7;
    }
    else
    {
      y = -1f;
      float num8 = y / Mathf.Sin(f);
      x = Mathf.Cos(f) * num8;
    }
    Vector2 vector2_1 = new Vector2(x, y);
    this._curMagnitude = Mathf.Lerp(this._curMagnitude, this._mMonitor.AnimYawMagnitude, Time.timeScale * 0.5f);
    double curMagnitude = (double) this._curMagnitude;
    Vector2 vector2_2 = vector2_1 * (float) curMagnitude;
    double num9 = (double) this._mBlendTreeEntries.controller.SetBlendPosition(position);
    this._mBlendTreeEntries.controller.Update();
    return this._mSkillNodes[index];
  }

  public float TryStartRealTime8Dir(ref ISkillNode skillNode)
  {
    Vector2 position = new Vector2(this._playerInput.GetAxis(this._characterHandler.HorizontalInputName), this._playerInput.GetAxis(this._characterHandler.ForwardInputName));
    if ((double) position.magnitude < 1.0 / 1000.0)
    {
      skillNode = this._mSkillNodes[8];
      return 1f;
    }
    float num1 = Mathf.Atan2(position.y, position.x);
    int index = (double) position.magnitude < 1.0 / 1000.0 ? 2 : Mathf.RoundToInt((float) (8.0 * (double) num1 / 6.2831854820251465 + 8.0)) % 8;
    if (this._lastOctant != index)
    {
      this._curCombatMixerWeight = 0.0f;
      this._lastOctant = index;
    }
    this._curCombatMixerWeight = (double) this._blendTimer <= 0.0 ? 1f : Mathf.SmoothDamp(this._curCombatMixerWeight, 1f, ref this._curCombatMixerSwitchVelocity, this._blendTimer);
    double num2 = (double) this._mBlendTreeEntries.controller.SetBlendPosition(position);
    skillNode = this._mSkillNodes[index];
    return this._curCombatMixerWeight;
  }
}
