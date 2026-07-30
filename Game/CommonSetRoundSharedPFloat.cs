// Decompiled with JetBrains decompiler
// Type: CommonSetRoundSharedPFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSetRoundSharedPFloat : CommonComponentBase
{
  public SharedPFloat targetValue;
  public RoundingMode _RoundingMode;
  public SharedPFloat targetVariable;

  public override void EditorInit()
  {
    this.targetValue = SharedPFloat.Acquire();
    this.targetVariable = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.targetValue?.SafeSetReferenceID(uid);
    this.targetVariable?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetRoundSharedPFloat roundSharedPfloat = ReferencePool.Acquire<CommonSetRoundSharedPFloat>();
    roundSharedPfloat.targetValue = this.targetValue?.Copy();
    roundSharedPfloat.targetVariable = this.targetVariable?.Copy();
    roundSharedPfloat._RoundingMode = this._RoundingMode;
    return (IComponent) roundSharedPfloat;
  }

  public override void Clear()
  {
    SharedPFloat targetValue = this.targetValue;
    if (targetValue != null)
      ((IReference) targetValue).Release();
    SharedPFloat targetVariable = this.targetVariable;
    if (targetVariable == null)
      return;
    ((IReference) targetVariable).Release();
  }

  public override bool OnEnter()
  {
    if (this.targetValue == null)
    {
      LogManager.LogError($"@策划 @ID:{this.Self?.ExcelID}[取整float类型的值] 组件 被取整的值 == null");
      return false;
    }
    if (this.targetVariable == null)
    {
      LogManager.LogError($"@策划 @ID:{this.Self?.ExcelID}[取整float类型的值] 组件 返回值 == null");
      return false;
    }
    this.targetVariable.SetValue(CommonSetRoundSharedPFloat.RoundFloat(this.targetValue.Value, this._RoundingMode));
    return base.OnEnter();
  }

  public static float RoundFloat(float value, RoundingMode mode)
  {
    switch (mode)
    {
      case RoundingMode.Ceil:
        return Mathf.Ceil(value);
      case RoundingMode.Floor:
        return Mathf.Floor(value);
      case RoundingMode.Round:
        return Mathf.Sign(value) * Mathf.Floor(Mathf.Abs(value) + 0.5f);
      default:
        Debug.LogWarning((object) "未知取整模式，默认返回原值");
        return value;
    }
  }
}
