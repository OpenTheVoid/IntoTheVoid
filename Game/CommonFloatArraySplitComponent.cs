// Decompiled with JetBrains decompiler
// Type: CommonFloatArraySplitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonFloatArraySplitComponent : CommonComponentBase
{
  public SharedPFloatArray2 FloatArrayValue2;
  public SharedPElementFlagArray R_ElementType;
  public SharedPFloat R_Element0;
  public SharedPFloat R_Element1;
  public SharedPFloat R_Element2;
  public SharedPFloat R_Element3;
  public SharedPFloat R_Element4;
  public SharedPFloat R_Element5;
  public SharedPFloat R_Element6;
  public SharedPFloat R_Element7;
  public SharedPFloat R_Element8;
  public SharedPFloat R_Element9;
  public SharedPFloat R_Element10;

  public override void EditorInit()
  {
    this.R_Element0 = SharedPFloat.Acquire();
    this.R_Element1 = SharedPFloat.Acquire();
    this.R_Element2 = SharedPFloat.Acquire();
    this.R_Element3 = SharedPFloat.Acquire();
    this.R_Element4 = SharedPFloat.Acquire();
    this.R_Element5 = SharedPFloat.Acquire();
    this.R_Element6 = SharedPFloat.Acquire();
    this.R_Element7 = SharedPFloat.Acquire();
    this.R_Element8 = SharedPFloat.Acquire();
    this.R_Element9 = SharedPFloat.Acquire();
    this.R_Element10 = SharedPFloat.Acquire();
    this.FloatArrayValue2 = SharedPFloatArray2.Acquire();
    this.R_ElementType = SharedPElementFlagArray.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.FloatArrayValue2?.SafeSetReferenceID(uid);
    this.R_ElementType?.SafeSetReferenceID(uid);
    this.R_Element0?.SafeSetReferenceID(uid);
    this.R_Element1?.SafeSetReferenceID(uid);
    this.R_Element2?.SafeSetReferenceID(uid);
    this.R_Element3?.SafeSetReferenceID(uid);
    this.R_Element4?.SafeSetReferenceID(uid);
    this.R_Element5?.SafeSetReferenceID(uid);
    this.R_Element6?.SafeSetReferenceID(uid);
    this.R_Element7?.SafeSetReferenceID(uid);
    this.R_Element8?.SafeSetReferenceID(uid);
    this.R_Element9?.SafeSetReferenceID(uid);
    this.R_Element10?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFloatArraySplitComponent arraySplitComponent = ReferencePool.Acquire<CommonFloatArraySplitComponent>();
    arraySplitComponent.FloatArrayValue2 = this.FloatArrayValue2?.Copy();
    arraySplitComponent.R_ElementType = this.R_ElementType?.Copy();
    arraySplitComponent.R_Element0 = this.R_Element0?.Copy();
    arraySplitComponent.R_Element1 = this.R_Element1?.Copy();
    arraySplitComponent.R_Element2 = this.R_Element2?.Copy();
    arraySplitComponent.R_Element3 = this.R_Element3?.Copy();
    arraySplitComponent.R_Element4 = this.R_Element4?.Copy();
    arraySplitComponent.R_Element5 = this.R_Element5?.Copy();
    arraySplitComponent.R_Element6 = this.R_Element6?.Copy();
    arraySplitComponent.R_Element7 = this.R_Element7?.Copy();
    arraySplitComponent.R_Element8 = this.R_Element8?.Copy();
    arraySplitComponent.R_Element9 = this.R_Element9?.Copy();
    arraySplitComponent.R_Element10 = this.R_Element10?.Copy();
    return (IComponent) arraySplitComponent;
  }

  public override void Clear()
  {
    SharedPFloatArray2 floatArrayValue2 = this.FloatArrayValue2;
    if (floatArrayValue2 != null)
      ((IReference) floatArrayValue2).Release();
    SharedPElementFlagArray rElementType = this.R_ElementType;
    if (rElementType != null)
      ((IReference) rElementType).Release();
    SharedPFloat rElement0 = this.R_Element0;
    if (rElement0 != null)
      ((IReference) rElement0).Release();
    SharedPFloat rElement1 = this.R_Element1;
    if (rElement1 != null)
      ((IReference) rElement1).Release();
    SharedPFloat rElement2 = this.R_Element2;
    if (rElement2 != null)
      ((IReference) rElement2).Release();
    SharedPFloat rElement3 = this.R_Element3;
    if (rElement3 != null)
      ((IReference) rElement3).Release();
    SharedPFloat rElement4 = this.R_Element4;
    if (rElement4 != null)
      ((IReference) rElement4).Release();
    SharedPFloat rElement5 = this.R_Element5;
    if (rElement5 != null)
      ((IReference) rElement5).Release();
    SharedPFloat rElement6 = this.R_Element6;
    if (rElement6 != null)
      ((IReference) rElement6).Release();
    SharedPFloat rElement7 = this.R_Element7;
    if (rElement7 != null)
      ((IReference) rElement7).Release();
    SharedPFloat rElement8 = this.R_Element8;
    if (rElement8 != null)
      ((IReference) rElement8).Release();
    SharedPFloat rElement9 = this.R_Element9;
    if (rElement9 != null)
      ((IReference) rElement9).Release();
    SharedPFloat rElement10 = this.R_Element10;
    if (rElement10 == null)
      return;
    ((IReference) rElement10).Release();
  }

  public override bool OnEnter()
  {
    if (this.FloatArrayValue2 == null)
    {
      LogManager.LogError($"@策划 [通用FloatArray拆分组件] 组件 输入值 == null @ID:{this.Self?.ExcelID}");
      return false;
    }
    float[] numArray = this.FloatArrayValue2.Value;
    if (numArray == null)
      return false;
    ElementFlag[] elementFlagArray = this.R_ElementType.Value;
    if (elementFlagArray == null)
    {
      LogManager.LogError($"@策划 [通用FloatArray拆分组件] 组件 输入属性组为null，要配！ @ID:{this.Self?.ExcelID}");
      return false;
    }
    if (numArray.Length != elementFlagArray.Length)
    {
      LogManager.LogError($"@策划 [通用FloatArray拆分组件] 组件 输入值和输入属性组数量对不上 @ID:{this.Self?.ExcelID}");
      return false;
    }
    int index = 0;
    foreach (ElementFlag elementFlag in elementFlagArray)
    {
      switch (elementFlag)
      {
        case ElementFlag.ELMT0:
          SharedPFloat rElement0 = this.R_Element0;
          if (rElement0 != null)
          {
            rElement0.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT1:
          SharedPFloat rElement1 = this.R_Element1;
          if (rElement1 != null)
          {
            rElement1.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT2:
          SharedPFloat rElement2 = this.R_Element2;
          if (rElement2 != null)
          {
            rElement2.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT3:
          SharedPFloat rElement3 = this.R_Element3;
          if (rElement3 != null)
          {
            rElement3.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT4:
          SharedPFloat rElement4 = this.R_Element4;
          if (rElement4 != null)
          {
            rElement4.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT5:
          SharedPFloat rElement5 = this.R_Element5;
          if (rElement5 != null)
          {
            rElement5.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT6:
          SharedPFloat rElement6 = this.R_Element6;
          if (rElement6 != null)
          {
            rElement6.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT7:
          SharedPFloat rElement7 = this.R_Element7;
          if (rElement7 != null)
          {
            rElement7.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT8:
          SharedPFloat rElement8 = this.R_Element8;
          if (rElement8 != null)
          {
            rElement8.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT9:
          SharedPFloat rElement9 = this.R_Element9;
          if (rElement9 != null)
          {
            rElement9.SetValue(numArray[index]);
            break;
          }
          break;
        case ElementFlag.ELMT10:
          SharedPFloat rElement10 = this.R_Element10;
          if (rElement10 != null)
          {
            rElement10.SetValue(numArray[index]);
            break;
          }
          break;
      }
      ++index;
    }
    return base.OnEnter();
  }
}
