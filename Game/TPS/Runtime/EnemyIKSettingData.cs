// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyIKSettingData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class EnemyIKSettingData
{
  [SerializeField]
  public AnimatorMonitor.IKTargetType IKTarget;
  [SerializeField]
  private LayerMask ikLayerMask;
  [SerializeField]
  private int iKIndex;
  [SerializeField]
  private float maxAngleSpd = -1f;
  [SerializeField]
  private bool ignoreY;
  [SerializeField]
  private bool onlyVertical;
  public bool SetPosition;

  public int IkIndex => this.iKIndex;

  public float MaxAngleSpd => this.maxAngleSpd;

  public bool IgnoreY => this.ignoreY;

  public bool OnlyVertical => this.onlyVertical;
}
