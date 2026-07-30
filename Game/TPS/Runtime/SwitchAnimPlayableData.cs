// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SwitchAnimPlayableData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class SwitchAnimPlayableData : SkillBlendAnimPlayableData
{
  [SerializeField]
  public AnimatorMonitor.LayerState LayerCondition = AnimatorMonitor.LayerState.Base;
  [SerializeField]
  public SwitchState StateCondition;
}
