// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TargetingConstants
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class TargetingConstants
{
  public const string SMART_AIM_ASSIST_PATH = "PlayerCanvas/AimFocus/SmartAimAssist";
  public const float FIND_CD = 0.2f;
  public const int BATCH_SIZE = 8;
  public static readonly float COS_20_DEG = 0.9396926f;
  public static readonly float COS_160_DEG = -0.9396926f;
  public static readonly LayerMask ALL_OBJECT_LAYERS = (LayerMask) (1 << LayerManager.Water | 1 << LayerManager.FollowArea | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility | 1 << LayerManager.Wall | 1 << LayerManager.Enemy | 1 << LayerManager.MovingPlatform | 1 << LayerManager.SubCharacter);
  public static readonly LayerMask LOCK_TARGET_LAYERS = (LayerMask) (1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility | 1 << LayerManager.Wall | 1 << LayerManager.Enemy | 1 << LayerManager.MovingPlatform);
  public static readonly LayerMask BLOCK_LAYERS = (LayerMask) (1 << LayerManager.InteractiveObject | 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.Neutral);
  public const int MAX_COUNT = 100;
}
