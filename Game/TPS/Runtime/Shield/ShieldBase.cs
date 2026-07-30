// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Shield.ShieldBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Shield;

public abstract class ShieldBase
{
  public BeUnit owner;
  public MaterialType materialType;
  public float curShield;
  public float maxShield;
  public float reg;
  public RegAction regAction;
  public float delayTime;
  public bool canStack;
  public bool notStackMax;
  protected bool isWait;
  private float timer;

  public bool Update(float deltaTime)
  {
    return this.owner != null && !this.owner.Invalid() && (!(this.owner is CharacterUnit) || this.owner == Singleton<CharacterManager>.instance.Character) && this.Recover(deltaTime);
  }

  public void UnInit()
  {
    this.materialType = MaterialType.Null;
    this.curShield = 0.0f;
    this.maxShield = 0.0f;
    this.reg = 0.0f;
    this.regAction = (RegAction) null;
    this.delayTime = 0.0f;
    this.canStack = false;
    this.isWait = false;
  }

  public abstract float ShieldBeHit(float damage, out float changedShield);

  private bool Recover(float deltaTime)
  {
    if (this.regAction == null && (double) this.reg == 0.0)
      return false;
    if (this.isWait)
    {
      this.timer += deltaTime;
      if ((double) this.timer > (double) this.delayTime / 1000.0)
        this.isWait = false;
      return false;
    }
    RegAction regAction = this.regAction;
    float num = regAction != null ? regAction(this) : this.reg;
    if ((double) num == 0.0)
      return false;
    double curShield1 = (double) this.curShield;
    this.curShield = Mathf.Clamp(this.curShield + num * deltaTime, 0.0f, this.maxShield);
    double curShield2 = (double) this.curShield;
    return curShield1 != curShield2;
  }

  public void ResetDelayTimer()
  {
    this.isWait = true;
    this.timer = 0.0f;
  }
}
