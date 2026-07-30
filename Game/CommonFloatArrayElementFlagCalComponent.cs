// Decompiled with JetBrains decompiler
// Type: CommonFloatArrayElementFlagCalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonFloatArrayElementFlagCalComponent : CommonComponentBase
{
  public SharedPElementFlagArray M_ElementType;
  public SharedPFloatArray2 M_FloatArrayValue2;
  public ElementFlag flag;
  public SharedPFloat M_ElementValue;
  public SharedPFloatArray2 R_FloatArrayValue2;

  public override void EditorInit()
  {
    this.M_ElementType = SharedPElementFlagArray.Acquire();
    this.M_FloatArrayValue2 = SharedPFloatArray2.Acquire();
    this.R_FloatArrayValue2 = SharedPFloatArray2.Acquire();
    this.M_ElementValue = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.M_ElementType?.SafeSetReferenceID(uid);
    this.M_FloatArrayValue2?.SafeSetReferenceID(uid);
    this.R_FloatArrayValue2?.SafeSetReferenceID(uid);
    this.M_ElementValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFloatArrayElementFlagCalComponent flagCalComponent = ReferencePool.Acquire<CommonFloatArrayElementFlagCalComponent>();
    flagCalComponent.M_FloatArrayValue2 = this.M_FloatArrayValue2?.Copy();
    flagCalComponent.M_ElementType = this.M_ElementType?.Copy();
    flagCalComponent.R_FloatArrayValue2 = this.R_FloatArrayValue2?.Copy();
    flagCalComponent.M_ElementValue = this.M_ElementValue?.Copy();
    flagCalComponent.flag = this.flag;
    return (IComponent) flagCalComponent;
  }

  public override void Clear()
  {
    SharedPFloatArray2 floatArrayValue2_1 = this.M_FloatArrayValue2;
    if (floatArrayValue2_1 != null)
      ((IReference) floatArrayValue2_1).Release();
    SharedPElementFlagArray elementType = this.M_ElementType;
    if (elementType != null)
      ((IReference) elementType).Release();
    SharedPFloatArray2 floatArrayValue2_2 = this.R_FloatArrayValue2;
    if (floatArrayValue2_2 != null)
      ((IReference) floatArrayValue2_2).Release();
    SharedPFloat elementValue = this.M_ElementValue;
    if (elementValue == null)
      return;
    ((IReference) elementValue).Release();
  }

  public override bool OnEnter()
  {
    if (this.M_FloatArrayValue2 == null)
    {
      LogManager.LogError($"@策划 [通用对指定元素FloatArray加乘组件] 组件 输入值 == null @ID:{this.Self?.ExcelID}");
      return false;
    }
    float[] numArray = this.M_FloatArrayValue2.Value;
    if (numArray == null)
      return false;
    ElementFlag[] elementFlagArray = this.M_ElementType.Value;
    if (elementFlagArray == null)
      return false;
    if (numArray.Length != elementFlagArray.Length)
    {
      LogManager.LogError($"@策划 [通用对指定元素FloatArray加乘组件] 组件 输入值和输入属性组数量对不上 @ID:{this.Self?.ExcelID}");
      return false;
    }
    for (int index = 0; index < elementFlagArray.Length; ++index)
    {
      if (elementFlagArray[index] == this.flag)
      {
        ref float local = ref numArray[index];
        double num1 = (double) local;
        float num2 = 1f;
        float? nullable = this.M_ElementValue?.Value;
        double valueOrDefault = (double) (nullable.HasValue ? new float?(num2 + nullable ?? default) : (new float?()) ?? default);
        local = (float) (num1 * valueOrDefault);
        break;
      }
    }
    this.R_FloatArrayValue2.SetValue(numArray);
    return base.OnEnter();
  }
}
