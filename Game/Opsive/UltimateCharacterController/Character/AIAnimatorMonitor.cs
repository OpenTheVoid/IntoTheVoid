// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.AIAnimatorMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class AIAnimatorMonitor : AnimatorMonitor
{
  public float rotateTime = -1f;
  public float rotSpeedMult = 1f;

  public void SetRotationTime(float rotTime) => this.rotateTime = rotTime;

  public void SetRotSpeedMult(float SpeedMult) => this.rotSpeedMult = SpeedMult;
}
