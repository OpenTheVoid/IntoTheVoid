// Decompiled with JetBrains decompiler
// Type: CommonElementDamageMixerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonElementDamageMixerComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPFloat Damage;
  public SharedPElementFlagArray ElementArray;
  public ISharedFloatType ElementWeight;
  public CommonElementDamageMixerComponent.IElementMixer Mixer;
  public SharedPElementFlagArray R_ElementArray;
  public ISharedFloatType R_Damage;

  public override void EditorInit()
  {
    this.ElementWeight = (ISharedFloatType) ReferencePool.Acquire<FloatArrayType>();
    this.R_Damage = (ISharedFloatType) ReferencePool.Acquire<FloatArrayType>();
    this.Mixer?.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnit?.SafeSetReferenceID(uid);
    this.Damage?.SafeSetReferenceID(uid);
    this.ElementArray?.SafeSetReferenceID(uid);
    this.ElementWeight?.SafeSetReferenceID(uid);
    this.Mixer?.SafeSetReferenceID(uid);
    this.R_ElementArray?.SafeSetReferenceID(uid);
    this.R_Damage?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonElementDamageMixerComponent damageMixerComponent = ReferencePool.Acquire<CommonElementDamageMixerComponent>();
    damageMixerComponent.BeUnit = this.BeUnit?.Copy();
    damageMixerComponent.Damage = this.Damage?.Copy();
    damageMixerComponent.ElementArray = this.ElementArray?.Copy();
    damageMixerComponent.ElementWeight = this.ElementWeight?.Copy();
    damageMixerComponent.Mixer = this.Mixer?.Copy();
    damageMixerComponent.R_ElementArray = this.R_ElementArray?.Copy();
    damageMixerComponent.R_Damage = this.R_Damage?.Copy();
    return (IComponent) damageMixerComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPElementFlagArray elementArray = this.ElementArray;
    if (elementArray != null)
      ((IReference) elementArray).Release();
    ISharedFloatType elementWeight = this.ElementWeight;
    if (elementWeight != null)
      ((IReference) elementWeight).Release();
    CommonElementDamageMixerComponent.IElementMixer mixer = this.Mixer;
    if (mixer != null)
      ((IReference) mixer).Release();
    SharedPElementFlagArray rElementArray = this.R_ElementArray;
    if (rElementArray != null)
      ((IReference) rElementArray).Release();
    ISharedFloatType rDamage = this.R_Damage;
    if (rDamage == null)
      return;
    ((IReference) rDamage).Release();
  }

  public override bool OnEnter()
  {
    TPS.RunTime.BeUnit beUnit = this.BeUnit?.GetValue() ?? this.Caster;
    ElementFlag[] inElement = this.ElementArray?.GetValue();
    float[] result = (float[]) null;
    this.ElementWeight?.GetValue(ref result);
    if (beUnit == null || inElement == null || result == null || this.Damage == null || this.R_ElementArray == null || this.R_Damage == null)
      return false;
    float totalDamage = this.Damage.GetValue();
    this.Mixer?.Invoke(beUnit, totalDamage, inElement, result, this.R_ElementArray, this.R_Damage);
    return true;
  }

  public override bool OnExit() => true;

  public interface IElementMixer : 
    IDynamicReference,
    IDynamicCopy<CommonElementDamageMixerComponent.IElementMixer>,
    IReference
  {
    void EditorInit();

    void Invoke(
      TPS.RunTime.BeUnit beUnit,
      float totalDamage,
      ElementFlag[] inElement,
      float[] inWeight,
      SharedPElementFlagArray outElement,
      ISharedFloatType outDamage);
  }

  public abstract class ElementMixerBase : 
    CommonElementDamageMixerComponent.IElementMixer,
    IDynamicReference,
    IDynamicCopy<CommonElementDamageMixerComponent.IElementMixer>,
    IReference
  {
    public abstract void EditorInit();

    public abstract void SafeSetReferenceID(int uid);

    public abstract CommonElementDamageMixerComponent.IElementMixer Copy();

    public abstract void Clear();

    public abstract void Invoke(
      TPS.RunTime.BeUnit beUnit,
      float totalDamage,
      ElementFlag[] inElement,
      float[] inWeight,
      SharedPElementFlagArray outElement,
      ISharedFloatType outDamage);
  }

  public class DefaultMixer : CommonElementDamageMixerComponent.ElementMixerBase
  {
    public SharedPElementFlagArray ElementArray;
    public ISharedFloatType ElementWeight;

    public override void EditorInit()
    {
      this.ElementWeight = (ISharedFloatType) ReferencePool.Acquire<FloatArrayType>();
    }

    public override void SafeSetReferenceID(int uid)
    {
      this.ElementArray?.SafeSetReferenceID(uid);
      this.ElementWeight?.SafeSetReferenceID(uid);
    }

    public override CommonElementDamageMixerComponent.IElementMixer Copy()
    {
      CommonElementDamageMixerComponent.DefaultMixer defaultMixer = ReferencePool.Acquire<CommonElementDamageMixerComponent.DefaultMixer>();
      defaultMixer.ElementArray = this.ElementArray?.Copy();
      defaultMixer.ElementWeight = this.ElementWeight?.Copy();
      return (CommonElementDamageMixerComponent.IElementMixer) defaultMixer;
    }

    public override void Clear()
    {
      SharedPElementFlagArray elementArray = this.ElementArray;
      if (elementArray != null)
        ((IReference) elementArray).Release();
      ISharedFloatType elementWeight = this.ElementWeight;
      if (elementWeight == null)
        return;
      ((IReference) elementWeight).Release();
    }

    public override void Invoke(
      TPS.RunTime.BeUnit beUnit,
      float totalDamage,
      ElementFlag[] inElement,
      float[] inWeight,
      SharedPElementFlagArray rElement,
      ISharedFloatType rDamage)
    {
      ElementFlag[] elementFlagArray1 = this.ElementArray?.GetValue();
      float[] result = (float[]) null;
      this.ElementWeight?.GetValue(ref result);
      List<(ElementFlag, float)> modElementList = new List<(ElementFlag, float)>();
      foreach (KeyValuePair<ElementFlag, AttributeType> keyValuePair in DamageCalculator.WpEFlagToEAttr)
      {
        ElementFlag elementFlag1;
        AttributeType attributeType;
        keyValuePair.Deconstruct(out elementFlag1, out attributeType);
        ElementFlag elementFlag2 = elementFlag1;
        AttributeType type = attributeType;
        float num1 = 0.0f;
        for (int index = 0; index < inElement.Length; ++index)
        {
          if (elementFlag2 == inElement[index])
            num1 = index < inWeight.Length ? inWeight[index] : 0.0f;
        }
        float attrValue = beUnit.GetAttrValue(type, AttributeStateType.Final, false);
        float num2 = 1f;
        if (elementFlagArray1 != null && result != null)
        {
          for (int index = 0; index < elementFlagArray1.Length; ++index)
          {
            if (elementFlag2 == elementFlagArray1[index])
              num2 = index < result.Length ? result[index] : 0.0f;
          }
        }
        float num3 = num1 + attrValue * num2;
        if ((double) num3 > 0.0)
          modElementList.Add((elementFlag2, num3));
      }
      ElementFlagUtility.CombineCompositeElement(modElementList);
      ElementFlag[] elementFlagArray2 = new ElementFlag[modElementList.Count];
      float[] val = new float[modElementList.Count];
      int index1 = 0;
      float num4 = 0.0f;
      foreach ((ElementFlag elementFlag, float num5) in modElementList)
      {
        if ((double) num5 != 0.0)
        {
          elementFlagArray2[index1] = elementFlag;
          val[index1] = num5;
          ++index1;
          num4 += num5;
        }
      }
      if ((double) num4 > 0.0)
      {
        float num6 = beUnit is AlliedUnit ? totalDamage : totalDamage / num4;
        for (int index2 = 0; index2 < index1; ++index2)
          val[index2] *= num6;
      }
      rElement.SetValue(elementFlagArray2);
      rDamage.SetValue(val);
    }
  }
}
