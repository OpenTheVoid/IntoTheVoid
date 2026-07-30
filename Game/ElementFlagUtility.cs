// Decompiled with JetBrains decompiler
// Type: ElementFlagUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class ElementFlagUtility
{
  private static readonly List<ElementFlagUtility.ElementCompositeFlag> AllCompositeFlags;
  private static readonly Dictionary<ElementFlag, AttributeType> ElementFlagToAttributeType = new Dictionary<ElementFlag, AttributeType>()
  {
    {
      ElementFlag.ELMT0,
      AttributeType.WPElement0Dmg
    },
    {
      ElementFlag.ELMT1,
      AttributeType.WPElement1Dmg
    },
    {
      ElementFlag.ELMT2,
      AttributeType.WPElement2Dmg
    },
    {
      ElementFlag.ELMT3,
      AttributeType.WPElement3Dmg
    },
    {
      ElementFlag.ELMT4,
      AttributeType.WPElement4Dmg
    },
    {
      ElementFlag.ELMT5,
      AttributeType.WPElement5Dmg
    },
    {
      ElementFlag.ELMT6,
      AttributeType.WPElement6Dmg
    },
    {
      ElementFlag.ELMT7,
      AttributeType.WPElement7Dmg
    },
    {
      ElementFlag.ELMT8,
      AttributeType.WPElement8Dmg
    },
    {
      ElementFlag.ELMT9,
      AttributeType.WPElement9Dmg
    },
    {
      ElementFlag.ELMT10,
      AttributeType.WPElement10Dmg
    }
  };
  private static readonly Dictionary<AttributeType, ElementFlag> AttributeTypeToElementFlag = new Dictionary<AttributeType, ElementFlag>()
  {
    {
      AttributeType.WPElement0Dmg,
      ElementFlag.ELMT0
    },
    {
      AttributeType.WPElement1Dmg,
      ElementFlag.ELMT1
    },
    {
      AttributeType.WPElement2Dmg,
      ElementFlag.ELMT2
    },
    {
      AttributeType.WPElement3Dmg,
      ElementFlag.ELMT3
    },
    {
      AttributeType.WPElement4Dmg,
      ElementFlag.ELMT4
    },
    {
      AttributeType.WPElement5Dmg,
      ElementFlag.ELMT5
    },
    {
      AttributeType.WPElement6Dmg,
      ElementFlag.ELMT6
    },
    {
      AttributeType.WPElement7Dmg,
      ElementFlag.ELMT7
    },
    {
      AttributeType.WPElement8Dmg,
      ElementFlag.ELMT8
    },
    {
      AttributeType.WPElement9Dmg,
      ElementFlag.ELMT9
    },
    {
      AttributeType.WPElement10Dmg,
      ElementFlag.ELMT10
    }
  };

  static ElementFlagUtility()
  {
    Dictionary<ElementFlag, int[]> dictionary = new Dictionary<ElementFlag, int[]>();
    dictionary.Add(ElementFlag.ELMT5, GameConfigUtilities.ElementFlag5);
    dictionary.Add(ElementFlag.ELMT6, GameConfigUtilities.ElementFlag6);
    dictionary.Add(ElementFlag.ELMT7, GameConfigUtilities.ElementFlag7);
    dictionary.Add(ElementFlag.ELMT8, GameConfigUtilities.ElementFlag8);
    dictionary.Add(ElementFlag.ELMT9, GameConfigUtilities.ElementFlag9);
    dictionary.Add(ElementFlag.ELMT10, GameConfigUtilities.ElementFlag10);
    ElementFlagUtility.AllCompositeFlags = new List<ElementFlagUtility.ElementCompositeFlag>();
    foreach (KeyValuePair<ElementFlag, int[]> keyValuePair in dictionary)
    {
      ElementFlagUtility.ElementCompositeFlag elementCompositeFlag = ElementFlagUtility.ElementConfigArray2CompositeFlag(keyValuePair.Value, keyValuePair.Key);
      if (elementCompositeFlag != null)
        ElementFlagUtility.AllCompositeFlags.Add(elementCompositeFlag);
    }
  }

  private static ElementFlagUtility.ElementCompositeFlag ElementConfigArray2CompositeFlag(
    int[] elementConfigArray,
    ElementFlag targetFlag)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) elementConfigArray))
    {
      LogManager.LogError("@策划=》ElementFlag 配置错误");
      return (ElementFlagUtility.ElementCompositeFlag) null;
    }
    if (elementConfigArray.Length < 2)
    {
      LogManager.LogError("@策划=》ElementFlag 配置错误");
      return (ElementFlagUtility.ElementCompositeFlag) null;
    }
    int elementConfig1 = elementConfigArray[0];
    int elementConfig2 = elementConfigArray[1];
    ElementFlag element1 = (ElementFlag) Mathf.Pow(2f, (float) elementConfig1);
    ElementFlag element2 = (ElementFlag) Mathf.Pow(2f, (float) elementConfig2);
    int num = (int) (element1 + (int) element2);
    if (element1 == ElementFlag.Null || ElementFlagUtility.IsCompositeElement(element1))
    {
      LogManager.LogError("@策划=》ElementFlag 配置错误");
      return (ElementFlagUtility.ElementCompositeFlag) null;
    }
    if (element2 == ElementFlag.Null || ElementFlagUtility.IsCompositeElement(element2))
    {
      LogManager.LogError("@策划=》ElementFlag 配置错误");
      return (ElementFlagUtility.ElementCompositeFlag) null;
    }
    return new ElementFlagUtility.ElementCompositeFlag()
    {
      sumNum = num,
      elementFlag = targetFlag,
      sourceElement1 = element1,
      sourceElement2 = element2
    };
  }

  public static ElementFlag AttributeTypeToElement(AttributeType attributeType)
  {
    ElementFlag elementFlag;
    return ElementFlagUtility.AttributeTypeToElementFlag.TryGetValue(attributeType, out elementFlag) ? elementFlag : ElementFlag.Null;
  }

  public static AttributeType ElementToAttributeType(ElementFlag elementFlag)
  {
    AttributeType attributeType;
    return ElementFlagUtility.ElementFlagToAttributeType.TryGetValue(elementFlag, out attributeType) ? attributeType : AttributeType.Null;
  }

  public static bool WeaponElementAttrCombine(
    WeaponSht weaponSht,
    float dmgFix,
    List<(AttributeType, float)> elementList,
    ref Dictionary<int, float> modValDic)
  {
    if (weaponSht == null)
      return false;
    ElementFlag[] weaponElementFlag = weaponSht.WeaponElementFlag;
    float[] arrayWithCopy = IArrayPool<float>.GetArrayWithCopy(weaponSht.WeaponElementFlagDmg);
    float num1 = dmgFix;
    for (int index = 0; index < arrayWithCopy.Length; ++index)
      arrayWithCopy[index] *= num1;
    Dictionary<int, float> weaponModElementAttr = ElementFlagUtility.CalculateWeaponModElementAttr(weaponElementFlag, arrayWithCopy, elementList, true);
    IArrayPool<float>.Release(arrayWithCopy);
    // ISSUE: explicit non-virtual call
    if (weaponModElementAttr == null || (weaponModElementAttr.Count) <= 0)
      return false;
    if (modValDic == null)
      modValDic = new Dictionary<int, float>();
    modValDic.Clear();
    float num2 = 0.0f;
    foreach (KeyValuePair<int, float> keyValuePair in weaponModElementAttr)
    {
      modValDic[keyValuePair.Key] = keyValuePair.Value;
      num2 += keyValuePair.Value;
    }
    modValDic[383] = num2;
    return modValDic.Count > 0;
  }

  public static bool ToweElementAttrCombine(
    AlliedLevelSht alliedLevelSht,
    float dmgFix,
    List<(AttributeType, float)> elementList,
    ref Dictionary<int, float> modValDic)
  {
    if (alliedLevelSht == null)
      return false;
    ElementFlag[] baseElement = new ElementFlag[1]
    {
      alliedLevelSht.InitialElementFlag
    };
    float[] arrayWithCopy = IArrayPool<float>.GetArrayWithCopy(new float[1]
    {
      alliedLevelSht.InitialElementDmg
    });
    float num1 = dmgFix;
    for (int index = 0; index < arrayWithCopy.Length; ++index)
      arrayWithCopy[index] *= num1;
    Dictionary<int, float> weaponModElementAttr = ElementFlagUtility.CalculateWeaponModElementAttr(baseElement, arrayWithCopy, elementList, true);
    IArrayPool<float>.Release(arrayWithCopy);
    // ISSUE: explicit non-virtual call
    if (weaponModElementAttr == null || (weaponModElementAttr.Count) <= 0)
      return false;
    if (modValDic == null)
      modValDic = new Dictionary<int, float>();
    modValDic.Clear();
    float num2 = 0.0f;
    foreach (KeyValuePair<int, float> keyValuePair in weaponModElementAttr)
    {
      modValDic[keyValuePair.Key] = keyValuePair.Value;
      num2 += keyValuePair.Value;
    }
    modValDic[383] = num2;
    return modValDic.Count > 0;
  }

  public static bool CalculateSystemAttributeCombine(
    int weaponId,
    List<(AttributeType, float)> elementList,
    float wepfix,
    ref Dictionary<int, float> modValDic,
    bool isRSystemAttr,
    out ElementFlag[] resultElementArray,
    out float[] resultElementNumbers,
    bool isMultCal,
    List<(AttributeType, float)> elementListadd = null)
  {
    resultElementArray = Array.Empty<ElementFlag>();
    resultElementNumbers = Array.Empty<float>();
    if (weaponId <= 0)
    {
      LogManager.LogError($"无效的武器ID: {weaponId}");
      return false;
    }
    Dictionary<int, float> result;
    if (!ExcelUtility.GetWeaponSystemFixedElement(weaponId, isRSystemAttr, out result) || result == null || result.Count <= 0)
      return false;
    ElementFlag[] elementFlagArray = (ElementFlag[]) null;
    float[] numArray = (float[]) null;
    try
    {
      elementFlagArray = IArrayPool<ElementFlag>.Get(result.Count);
      numArray = IArrayPool<float>.Get(result.Count);
      if (ElementFlagUtility.ConvertFixedElementsToArrays(result, elementFlagArray, numArray, wepfix) == 0)
        return false;
      // ISSUE: explicit non-virtual call
      if (elementListadd != null && (elementListadd.Count) > 0)
      {
        for (int index = 0; index < elementListadd.Count; ++index)
          elementListadd[index] = (elementListadd[index].Item1, elementListadd[index].Item2 * wepfix);
      }
      Dictionary<int, float> weaponModElementAttr = ElementFlagUtility.CalculateWeaponModElementAttr(elementFlagArray, numArray, elementList, true, elementListadd);
      // ISSUE: explicit non-virtual call
      return (weaponModElementAttr == null || (weaponModElementAttr.Count) > 0) && ElementFlagUtility.ProcessFinalElementData(weaponModElementAttr, isRSystemAttr, ref modValDic, ref resultElementArray, ref resultElementNumbers);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"计算武器{weaponId}元素融合时发生异常: {ex.Message}\n{ex.StackTrace}");
      return false;
    }
    finally
    {
      if (elementFlagArray != null)
        IArrayPool<ElementFlag>.Release(elementFlagArray);
      if (numArray != null)
        IArrayPool<float>.Release(numArray);
    }
  }

  private static int ConvertFixedElementsToArrays(
    Dictionary<int, float> fixedSubDict,
    ElementFlag[] elementFlags,
    float[] elementNumbers,
    float wepfix)
  {
    int arrays = 0;
    foreach (KeyValuePair<int, float> keyValuePair in fixedSubDict)
    {
      if (arrays < elementFlags.Length)
      {
        ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) keyValuePair.Key);
        if (element != ElementFlag.Null && (double) keyValuePair.Value != 0.0)
        {
          elementFlags[arrays] = element;
          elementNumbers[arrays] = keyValuePair.Value * wepfix;
          ++arrays;
        }
      }
      else
        break;
    }
    return arrays;
  }

  private static bool ProcessFinalElementData(
    Dictionary<int, float> finalData,
    bool isRSystemAttr,
    ref Dictionary<int, float> modValDic,
    ref ElementFlag[] resultElementArray,
    ref float[] resultElementNumbers)
  {
    if (modValDic == null)
      modValDic = new Dictionary<int, float>();
    foreach (KeyValuePair<int, float> keyValuePair in finalData)
    {
      if ((double) Math.Abs(keyValuePair.Value) >= 1.0 / 1000.0)
      {
        SystemAttributeType key = ExcelUtility.AttrType2SystemAttr(keyValuePair.Key, isRSystemAttr);
        modValDic[(int) key] = keyValuePair.Value;
      }
    }
    if (resultElementArray == null)
      resultElementArray = Array.Empty<ElementFlag>();
    if (resultElementNumbers == null)
      resultElementNumbers = Array.Empty<float>();
    if (modValDic.Count == 0)
      return false;
    List<ElementFlag> list1 = IPool<ElementFlag>.Get();
    List<float> list2 = IPool<float>.Get();
    try
    {
      List<int> list3 = IPool<int>.Get();
      foreach (KeyValuePair<int, float> keyValuePair in modValDic)
      {
        if ((double) keyValuePair.Value != 0.0)
        {
          bool isRSystemAttr1;
          AttributeType attributeType = ExcelUtility.SystemAttr2AttrType(keyValuePair.Key, out isRSystemAttr1);
          if (isRSystemAttr1 == isRSystemAttr)
          {
            ElementFlag element = ElementFlagUtility.AttributeTypeToElement(attributeType);
            float num;
            finalData.TryGetValue((int) attributeType, out num);
            if ((double) Math.Abs(keyValuePair.Value - num) > 1.0 / 1000.0 && element != ElementFlag.Null)
              list3.Add(keyValuePair.Key);
            else if (element != ElementFlag.Null)
            {
              list1.Add(element);
              list2.Add(keyValuePair.Value);
            }
          }
        }
      }
      foreach (int key in list3)
        modValDic.Remove(key);
      IPool<int>.Release(list3);
      resultElementArray = list1.ToArray();
      resultElementNumbers = list2.ToArray();
      return modValDic.Count > 0;
    }
    catch (Exception ex)
    {
      LogManager.LogError($"处理武器元素融合时发生异常: {ex.Message}\n{ex.StackTrace}");
      return false;
    }
    finally
    {
      if (list1 != null)
        IPool<ElementFlag>.Release(list1);
      if (list2 != null)
        IPool<float>.Release(list2);
    }
  }

  public static bool FightElementAttrCombine(
    ElementFlag[] WeaponElementFlag,
    float[] WeaponElementFlagDmg,
    List<(AttributeType, float)> elementList,
    ref Dictionary<int, float> modValDic)
  {
    ElementFlag[] baseElement = WeaponElementFlag;
    float[] arrayWithCopy = IArrayPool<float>.GetArrayWithCopy(WeaponElementFlagDmg);
    float[] baseElementDmg = arrayWithCopy;
    List<(AttributeType, float)> elementList1 = elementList;
    Dictionary<int, float> weaponModElementAttr = ElementFlagUtility.CalculateWeaponModElementAttr(baseElement, baseElementDmg, elementList1, false);
    IArrayPool<float>.Release(arrayWithCopy);
    // ISSUE: explicit non-virtual call
    if (weaponModElementAttr == null || (weaponModElementAttr.Count) <= 0)
      return false;
    if (modValDic == null)
      modValDic = new Dictionary<int, float>();
    modValDic.Clear();
    float num = 0.0f;
    foreach (KeyValuePair<int, float> keyValuePair in weaponModElementAttr)
    {
      modValDic[keyValuePair.Key] = keyValuePair.Value;
      num += keyValuePair.Value;
    }
    modValDic[383] = num;
    return modValDic.Count > 0;
  }

  public static Dictionary<int, float> CalculateWeaponModElementAttr(
    ElementFlag[] baseElement,
    float[] baseElementDmg,
    List<(AttributeType, float)> elementList,
    bool multCal,
    List<(AttributeType, float)> elementListadd = null)
  {
    if (LinqExtensions.IsNullOrEmpty<ElementFlag>((IList<ElementFlag>) baseElement) || LinqExtensions.IsNullOrEmpty<float>((IList<float>) baseElementDmg))
      return (Dictionary<int, float>) null;
    float baseAttr = ((IEnumerable<float>) baseElementDmg).Sum();
    Dictionary<int, float> weaponModElementAttr = new Dictionary<int, float>();
    if (elementList.Count > 0)
    {
      int[] invalidBaseElement;
      ElementFlagUtility.CombineModSameElement(baseAttr, baseElement, baseElementDmg, ref elementList, out invalidBaseElement, multCal);
      if (elementListadd != null)
        elementList = ElementFlagUtility.MergeElementLists(elementList, elementListadd);
      ElementFlagUtility.CombineCompositeElement(baseElement, baseElementDmg, elementList, invalidBaseElement);
      ElementFlagUtility.CombineSameAttr(ref elementList);
    }
    else if (elementList.Count == 0 && elementListadd != null)
    {
      elementList = elementListadd;
      int[] invalidBaseElement;
      ElementFlagUtility.CombineModSameElement(baseAttr, baseElement, baseElementDmg, ref elementList, out invalidBaseElement, false);
      ElementFlagUtility.CombineCompositeElement(baseElement, baseElementDmg, elementList, invalidBaseElement);
      ElementFlagUtility.CombineSameAttr(ref elementList);
    }
    else
      ElementFlagUtility.CombineCompositeElement(baseElement, baseElementDmg, elementList, (int[]) null);
    foreach ((AttributeType key, float num) in elementList)
      weaponModElementAttr[(int) key] = num;
    return weaponModElementAttr;
  }

  private static List<(AttributeType, float)> MergeElementLists(
    List<(AttributeType, float)> list1,
    List<(AttributeType, float)> list2)
  {
    Dictionary<AttributeType, float> source = new Dictionary<AttributeType, float>();
    foreach ((AttributeType key, float num1) in list1)
    {
      float num2;
      source[key] = source.TryGetValue(key, out num2) ? num2 + num1 : num1;
    }
    foreach ((AttributeType key, float num3) in list2)
    {
      float num4;
      source[key] = source.TryGetValue(key, out num4) ? num4 + num3 : num3;
    }
    return source.Select<KeyValuePair<AttributeType, float>, (AttributeType, float)>((Func<KeyValuePair<AttributeType, float>, (AttributeType, float)>) (kv => (kv.Key, kv.Value))).ToList<(AttributeType, float)>();
  }

  public static bool GetWeaponOriginalElementAttr(
    WeaponSht weaponSht,
    ref Dictionary<int, float> elementAttr)
  {
    if (LinqExtensions.IsNullOrEmpty<ElementFlag>((IList<ElementFlag>) weaponSht.WeaponElementFlag) || LinqExtensions.IsNullOrEmpty<float>((IList<float>) weaponSht.WeaponElementFlagDmg))
      return false;
    if (elementAttr == null)
      elementAttr = new Dictionary<int, float>(ElementFlagUtility.ElementFlagToAttributeType.Count);
    else
      elementAttr.Clear();
    foreach (AttributeType key in ElementFlagUtility.ElementFlagToAttributeType.Values.Distinct<AttributeType>())
      elementAttr[(int) key] = 0.0f;
    int num = Math.Min(weaponSht.WeaponElementFlag.Length, weaponSht.WeaponElementFlagDmg.Length);
    for (int index = 0; index < num; ++index)
    {
      ElementFlag key1 = weaponSht.WeaponElementFlag[index];
      AttributeType key2;
      if (ElementFlagUtility.ElementFlagToAttributeType.TryGetValue(key1, out key2) && key2 != AttributeType.Null)
        elementAttr[(int) key2] = weaponSht.WeaponElementFlagDmg[index];
    }
    return elementAttr.Count > 0;
  }

  private static void CombineModSameElement(
    float baseAttr,
    ElementFlag[] baseElement,
    float[] baseElementDmg,
    ref List<(AttributeType, float)> elementList,
    out int[] invalidBaseElement,
    bool multCal)
  {
    invalidBaseElement = (int[]) null;
    ElementFlagUtility.CombineSameAttr(ref elementList);
    if (multCal)
    {
      for (int index = 0; index < elementList.Count; ++index)
      {
        float num = elementList[index].Item2 * baseAttr;
        elementList[index] = (elementList[index].Item1, num);
      }
    }
    for (int i = 0; i < baseElement.Length; i++)
    {
      if (i < baseElementDmg.Length && (double) baseElementDmg[i] != 0.0)
      {
        float num = baseElementDmg[i];
        int index = elementList.FindIndex((Predicate<(AttributeType, float)>) (x => ElementFlagUtility.AttributeTypeToElement(x.Item1) == baseElement[i]));
        if (index >= 0)
        {
          if (invalidBaseElement == null)
            invalidBaseElement = new int[baseElement.Length];
          elementList[index] = (elementList[index].Item1, elementList[index].Item2 + num);
          invalidBaseElement[i] = 1;
        }
      }
    }
  }

  private static void CombineSameAttr(ref List<(AttributeType, float)> elementList)
  {
    List<int> list = IPool<int>.Get();
    for (int index1 = 0; index1 < elementList.Count; ++index1)
    {
      if (!list.Contains(index1))
      {
        float num = elementList[index1].Item2;
        AttributeType attributeType = elementList[index1].Item1;
        for (int index2 = index1 + 1; index2 < elementList.Count; ++index2)
        {
          if (elementList[index2].Item1 == attributeType)
          {
            num += elementList[index2].Item2;
            list.Add(index2);
          }
        }
        elementList[index1] = (attributeType, num);
      }
    }
    for (int index = elementList.Count - 1; index >= 0; --index)
    {
      if (list.Contains(index))
        elementList.RemoveAt(index);
    }
    IPool<int>.Release(list);
  }

  public static void CombineCompositeElement(List<(AttributeType, float)> modElementList)
  {
    // ISSUE: explicit non-virtual call
    if (modElementList == null || (modElementList.Count) <= 0)
      return;
    List<int> list = IPool<int>.Get();
    for (int index1 = 0; index1 < modElementList.Count; ++index1)
    {
      if (!list.Contains(index1))
      {
        float num1 = modElementList[index1].Item2;
        AttributeType firstType = modElementList[index1].Item1;
        for (int index2 = index1 + 1; index2 < modElementList.Count; ++index2)
        {
          if (!list.Contains(index2))
          {
            float num2 = modElementList[index2].Item2;
            AttributeType secondType = modElementList[index2].Item1;
            ElementFlagUtility.ElementCompositeFlag elementCompositeFlag = ElementFlagUtility.AllCompositeFlags.Find((Predicate<ElementFlagUtility.ElementCompositeFlag>) (x => x.CanComposite(firstType, secondType)));
            if (elementCompositeFlag != null)
            {
              AttributeType attributeType = ElementFlagUtility.ElementToAttributeType(elementCompositeFlag.elementFlag);
              if (attributeType != AttributeType.Null)
              {
                modElementList[index1] = (attributeType, num2 + num1);
                list.Add(index2);
                break;
              }
            }
          }
        }
      }
    }
    for (int index = modElementList.Count - 1; index >= 0; --index)
    {
      if (list.Contains(index))
        modElementList.RemoveAt(index);
    }
    IPool<int>.Release(list);
  }

  public static void CombineCompositeElement(List<(ElementFlag, float)> modElementList)
  {
    // ISSUE: explicit non-virtual call
    if (modElementList == null || (modElementList.Count) <= 0)
      return;
    List<int> list = IPool<int>.Get();
    for (int index1 = 0; index1 < modElementList.Count; ++index1)
    {
      if (!list.Contains(index1))
      {
        float num1 = modElementList[index1].Item2;
        ElementFlag firstType = modElementList[index1].Item1;
        for (int index2 = index1 + 1; index2 < modElementList.Count; ++index2)
        {
          if (!list.Contains(index2))
          {
            float num2 = modElementList[index2].Item2;
            ElementFlag secondType = modElementList[index2].Item1;
            ElementFlagUtility.ElementCompositeFlag elementCompositeFlag = ElementFlagUtility.AllCompositeFlags.Find((Predicate<ElementFlagUtility.ElementCompositeFlag>) (x => x.CanComposite(firstType, secondType)));
            if (elementCompositeFlag != null && elementCompositeFlag.elementFlag != ElementFlag.Null)
            {
              modElementList[index1] = (elementCompositeFlag.elementFlag, num2 + num1);
              list.Add(index2);
              break;
            }
          }
        }
      }
    }
    for (int index = modElementList.Count - 1; index >= 0; --index)
    {
      if (list.Contains(index))
        modElementList.RemoveAt(index);
    }
    IPool<int>.Release(list);
  }

  private static void CombineCompositeElement(
    ElementFlag[] baseElement,
    float[] baseElementDmg,
    List<(AttributeType, float)> modElementList,
    int[] invalidBaseElement)
  {
    ElementFlagUtility.CombineCompositeElement(modElementList);
    for (int index = 0; index < baseElement.Length; ++index)
    {
      if (index < baseElementDmg.Length && (double) baseElementDmg[index] != 0.0)
      {
        AttributeType attributeType1 = ElementFlagUtility.ElementToAttributeType(baseElement[index]);
        if (attributeType1 != AttributeType.Null && (invalidBaseElement == null || invalidBaseElement[index] != 1))
        {
          if (modElementList == null)
            modElementList = new List<(AttributeType, float)>();
          float num1 = baseElementDmg[index];
          if (ElementFlagUtility.IsCompositeElement(baseElement[index]))
          {
            modElementList.Insert(index, (attributeType1, num1));
          }
          else
          {
            ElementFlag compositeFlag;
            int combineIndex;
            if (ElementFlagUtility.GetCompositeElementIndex(modElementList, baseElement[index], out compositeFlag, out combineIndex))
            {
              AttributeType attributeType2 = ElementFlagUtility.ElementToAttributeType(compositeFlag);
              float num2 = num1 + modElementList[combineIndex].Item2;
              modElementList.RemoveAt(combineIndex);
              if (index >= modElementList.Count)
                modElementList.Add((attributeType2, num2));
              else
                modElementList.Insert(index, (attributeType2, num2));
            }
            else if (index >= modElementList.Count)
              modElementList.Add((attributeType1, num1));
            else
              modElementList.Insert(index, (attributeType1, num1));
          }
        }
      }
    }
  }

  public static bool GetCompositeElementIndex(
    List<(AttributeType, float)> modElementList,
    ElementFlag flag1,
    out ElementFlag compositeFlag,
    out int combineIndex)
  {
    compositeFlag = ElementFlag.Null;
    combineIndex = 0;
    if (LinqExtensions.IsNullOrEmpty<(AttributeType, float)>((IList<(AttributeType, float)>) modElementList))
      return false;
    for (int index = 0; index < modElementList.Count; ++index)
    {
      ElementFlag element = ElementFlagUtility.AttributeTypeToElement(modElementList[index].Item1);
      if (element != ElementFlag.Null && !ElementFlagUtility.IsCompositeElement(element))
      {
        ElementFlagUtility.ElementCompositeFlag elementCompositeFlag = ElementFlagUtility.AllCompositeFlags.Find((Predicate<ElementFlagUtility.ElementCompositeFlag>) (x => x.CanComposite(flag1, element)));
        if (elementCompositeFlag != null)
        {
          compositeFlag = elementCompositeFlag.elementFlag;
          combineIndex = index;
          return true;
        }
      }
    }
    return false;
  }

  public static bool IsCompositeElement(ElementFlag element) => element > ElementFlag.ELMT4;

  public static bool GetCompositeElementSource(ElementFlag compositeEl, out int el1, out int el2)
  {
    el1 = el2 = 0;
    ElementFlagUtility.ElementCompositeFlag elementCompositeFlag = ElementFlagUtility.AllCompositeFlags.Find((Predicate<ElementFlagUtility.ElementCompositeFlag>) (x => x.elementFlag == compositeEl));
    if (elementCompositeFlag == null)
      return false;
    el1 = (int) elementCompositeFlag.sourceElement1;
    el2 = (int) elementCompositeFlag.sourceElement2;
    return true;
  }

  public static bool IsElementAttr(AttributeType attributeType)
  {
    return ElementFlagUtility.AttributeTypeToElementFlag.ContainsKey(attributeType);
  }

  public static IEnumerable<AttributeType> GetAllElementAttrType()
  {
    foreach (KeyValuePair<AttributeType, ElementFlag> keyValuePair in ElementFlagUtility.AttributeTypeToElementFlag)
      yield return keyValuePair.Key;
  }

  public class ElementCompositeFlag
  {
    public int sumNum;
    public ElementFlag elementFlag;
    public ElementFlag sourceElement1;
    public ElementFlag sourceElement2;

    public bool CanComposite(ElementFlag flag1, ElementFlag flag2)
    {
      if (flag1 + (int) flag2 != (ElementFlag) this.sumNum)
        return false;
      if (flag1 == this.sourceElement1)
        return true;
      if (flag1 != this.sourceElement2)
        return false;
      return flag2 == this.sourceElement1 || flag2 == this.sourceElement2;
    }

    public bool CanComposite(AttributeType flag1, AttributeType flag2)
    {
      ElementFlag element1 = ElementFlagUtility.AttributeTypeToElement(flag1);
      ElementFlag element2 = ElementFlagUtility.AttributeTypeToElement(flag2);
      if (element1 == ElementFlag.Null || element2 == ElementFlag.Null || element1 + (int) element2 != (ElementFlag) this.sumNum)
        return false;
      if (element1 == this.sourceElement1)
        return true;
      if (element1 != this.sourceElement2)
        return false;
      return element2 == this.sourceElement1 || element2 == this.sourceElement2;
    }
  }
}
