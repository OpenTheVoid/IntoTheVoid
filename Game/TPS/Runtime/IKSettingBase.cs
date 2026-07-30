// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IKSettingBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class IKSettingBase
{
  public float BlendInTime;
  public float BlendOutTime;
  public float PoleTargetWeight = 1f;

  public abstract void Update(AnimatorMonitor monitor);
}
