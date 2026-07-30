// Decompiled with JetBrains decompiler
// Type: EnergyBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Serialization;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class EnergyBar : BaseUIObject
{
  [HideInInspector]
  public bool animationEnabled;
  [HideInInspector]
  public float animValueF;
  [SerializeField]
  [FormerlySerializedAs("valueCurrent")]
  protected int _valueCurrent = 50;
  public int valueMin;
  public int valueMax = 100;

  public int valueCurrent
  {
    get => Mathf.Clamp(this._valueCurrent, this.valueMin, this.valueMax);
    set => this._valueCurrent = value;
  }

  protected internal override void OnHide(bool isShutdown, object userData)
  {
    this._valueCurrent = 0;
    this.valueMin = 0;
    this.valueMax = 100;
  }

  protected void Update()
  {
    if (!this.animationEnabled)
      return;
    this.valueCurrent = this.valueMin + (int) ((double) this.animValueF * (double) (this.valueMax - this.valueMin));
  }

  public void UpdateScale(Vector3 vec)
  {
    if (vec == this.transform.localScale)
      return;
    this.transform.localScale = vec;
  }

  public void SetValueCurrent(int valueCurrent) => this.valueCurrent = valueCurrent;

  public void SetValueMin(int valueMin) => this.valueMin = valueMin;

  public void SetValueMax(int valueMax) => this.valueMax = valueMax;

  public void SetValueF(float valueF) => this.ValueF = valueF;

  public void ChangeValueF(float valueF)
  {
    this.ValueF += valueF;
    this.ValueF = Mathf.Clamp01(this.ValueF);
  }

  public void ChangeValueCurrent(int value)
  {
    this.valueCurrent += value;
    this.ValueF = Mathf.Clamp01(this.ValueF);
  }

  public virtual float ValueF
  {
    get
    {
      if (this.valueMax == this.valueMin)
        return 0.0f;
      return !this.animationEnabled ? Mathf.Clamp((float) (this.valueCurrent - this.valueMin) / (float) (this.valueMax - this.valueMin), 0.0f, 1f) : Mathf.Clamp(this.animValueF, 0.0f, 1f);
    }
    set
    {
      this.valueCurrent = Mathf.RoundToInt(value * (float) (this.valueMax - this.valueMin) + (float) this.valueMin);
    }
  }
}
