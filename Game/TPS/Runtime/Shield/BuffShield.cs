// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Shield.BuffShield
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Shield;

public class BuffShield
{
  public BuffUnit buffUnit;
  public ShieldBase shield;

  public bool Update(float deltaTime) => this.shield.Update(deltaTime);

  public void UnInit() => this.shield.UnInit();
}
