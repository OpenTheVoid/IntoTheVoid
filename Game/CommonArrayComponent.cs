// Decompiled with JetBrains decompiler
// Type: CommonArrayComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonArrayComponent : CommonComponentBase
{
  public CommonArrayComponent.IArrayFitter arrayFitter;

  public override void OnAwake(int uid) => this.arrayFitter?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonArrayComponent commonArrayComponent = ReferencePool.Acquire<CommonArrayComponent>();
    commonArrayComponent.arrayFitter = this.arrayFitter?.Copy();
    return (IComponent) commonArrayComponent;
  }

  public override void Clear()
  {
    CommonArrayComponent.IArrayFitter arrayFitter = this.arrayFitter;
    if (arrayFitter == null)
      return;
    ((IReference) arrayFitter).Release();
  }

  public override bool OnEnter()
  {
    CommonArrayComponent.IArrayFitter arrayFitter = this.arrayFitter;
    return arrayFitter != null && arrayFitter.OnEnter();
  }

  public override bool OnExit() => true;

  public interface IArrayFitter : 
    IDynamicParams<CommonArrayComponent.IArrayFitter>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IArrayFitter>,
    IReference,
    IDynamicEditorInit
  {
    bool OnEnter();
  }

  public abstract class ArrayBase<T> : 
    CommonArrayComponent.IArrayFitter,
    IDynamicParams<CommonArrayComponent.IArrayFitter>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IArrayFitter>,
    IReference,
    IDynamicEditorInit
    where T : SharedParams
  {
    public CommonArrayComponent.IInput<T> input;
    public SharedPInt minValueID;
    public T minValue;
    public SharedPInt maxValueID;
    public T maxValue;
    public CommonArrayComponent.IRandom<T> randomID;

    public void SafeSetReferenceID(int uid)
    {
      this.input?.SafeSetReferenceID(uid);
      this.minValueID?.SafeSetReferenceID(uid);
      this.minValue?.SafeSetReferenceID(uid);
      this.maxValueID?.SafeSetReferenceID(uid);
      this.maxValue?.SafeSetReferenceID(uid);
      this.randomID?.SafeSetReferenceID(uid);
    }

    public abstract CommonArrayComponent.IArrayFitter Copy();

    public void Clear()
    {
      CommonArrayComponent.IInput<T> input = this.input;
      if (input != null)
        ((IReference) input).Release();
      SharedPInt minValueId = this.minValueID;
      if (minValueId != null)
        ((IReference) minValueId).Release();
      // ISSUE: variable of a boxed type
      var minValue = (object) this.minValue;
      if (minValue != null)
        ((IReference) (object) (T) minValue).Release();
      SharedPInt maxValueId = this.maxValueID;
      if (maxValueId != null)
        ((IReference) maxValueId).Release();
      // ISSUE: variable of a boxed type
      var maxValue = (object) this.maxValue;
      if (maxValue != null)
        ((IReference) (object) (T) maxValue).Release();
      CommonArrayComponent.IRandom<T> randomId = this.randomID;
      if (randomId == null)
        return;
      ((IReference) randomId).Release();
    }

    public bool OnEnter()
    {
      CommonArrayComponent.IInput<T> input = this.input;
      return input != null && input.OnEnter(this.minValueID, this.minValue, this.maxValueID, this.maxValue, this.randomID);
    }

    public void EditorInit()
    {
    }
  }

  public class IntArray : CommonArrayComponent.ArrayBase<SharedPInt>
  {
    public override CommonArrayComponent.IArrayFitter Copy()
    {
      CommonArrayComponent.IntArray intArray = ReferencePool.Acquire<CommonArrayComponent.IntArray>();
      intArray.input = this.input?.Copy();
      intArray.minValueID = this.minValueID?.Copy();
      intArray.minValue = this.minValue?.Copy();
      intArray.maxValueID = this.maxValueID?.Copy();
      intArray.maxValue = this.maxValue?.Copy();
      intArray.randomID = this.randomID?.Copy();
      return (CommonArrayComponent.IArrayFitter) intArray;
    }
  }

  public class FloatArray : CommonArrayComponent.ArrayBase<SharedPFloat>
  {
    public override CommonArrayComponent.IArrayFitter Copy()
    {
      CommonArrayComponent.FloatArray floatArray = ReferencePool.Acquire<CommonArrayComponent.FloatArray>();
      floatArray.input = this.input?.Copy();
      floatArray.minValueID = this.minValueID?.Copy();
      floatArray.minValue = this.minValue?.Copy();
      floatArray.maxValueID = this.maxValueID?.Copy();
      floatArray.maxValue = this.maxValue?.Copy();
      floatArray.randomID = this.randomID?.Copy();
      return (CommonArrayComponent.IArrayFitter) floatArray;
    }
  }

  public interface IInput<T> : 
    IDynamicParams<CommonArrayComponent.IInput<T>>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IInput<T>>,
    IReference,
    IDynamicEditorInit
  {
    bool OnEnter(
      SharedPInt minValueID,
      T minValue,
      SharedPInt maxValueID,
      T maxValue,
      CommonArrayComponent.IRandom<T> randomID);
  }

  public abstract class InputBase<T> : 
    CommonArrayComponent.IInput<T>,
    IDynamicParams<CommonArrayComponent.IInput<T>>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IInput<T>>,
    IReference,
    IDynamicEditorInit
    where T : SharedParams
  {
    public T[] input;
    public SharedPInt deleteID;
    public CommonArrayComponent.IDeleteByNum<T> deleteNum;

    public abstract bool OnEnter(
      SharedPInt minValueID,
      T minValue,
      SharedPInt maxValueID,
      T maxValue,
      CommonArrayComponent.IRandom<T> randomID);

    public void SafeSetReferenceID(int uid)
    {
      T[] input = this.input;
      if (input != null)
        ((SharedParams[]) input).SafeSetReferenceID(uid);
      this.deleteID?.SafeSetReferenceID(uid);
      this.deleteNum?.SafeSetReferenceID(uid);
    }

    public abstract CommonArrayComponent.IInput<T> Copy();

    public abstract void Clear();
    public void EditorInit()
    {
    }
  }

  public class IntInput : CommonArrayComponent.InputBase<SharedPInt>
  {
    public override bool OnEnter(
      SharedPInt minValueID,
      SharedPInt minValue,
      SharedPInt maxValueID,
      SharedPInt maxValue,
      CommonArrayComponent.IRandom<SharedPInt> randomID)
    {
      SharedPInt[] input = this.input;
      List<SharedPInt> list = input != null ? ((IEnumerable<SharedPInt>) input).ToList<SharedPInt>() : (List<SharedPInt>) null;
      if (LinqExtensions.IsNullOrEmpty<SharedPInt>((IList<SharedPInt>) list))
        return false;
      Dictionary<int, string> dictionary = IDictionaryPool<int, string>.Get();
      for (int index = 0; index < list.Count; ++index)
      {
        if (list[index] != null)
          dictionary.Add(index, list[index].Value.ToString());
      }
      if (this.deleteID != null)
        dictionary.Remove(this.deleteID.Value);
      this.deleteNum?.DeleteByNum(ref dictionary, (float) list.Count);
      if (dictionary.Count == 0)
        return false;
      int maxValue1 = int.MaxValue;
      int key1 = 0;
      int minValue1 = int.MinValue;
      int key2 = 0;
      for (int key3 = 0; key3 < list.Count; ++key3)
      {
        if (dictionary.ContainsKey(key3))
        {
          if (int.Parse(dictionary[key3]) < maxValue1)
          {
            maxValue1 = int.Parse(dictionary[key3]);
            key1 = key3;
          }
          if (int.Parse(dictionary[key3]) > minValue1)
          {
            minValue1 = int.Parse(dictionary[key3]);
            key2 = key3;
          }
        }
      }
      minValueID?.SetValue(key1);
      minValue?.SetValue(int.Parse(dictionary[key1]));
      maxValueID?.SetValue(key2);
      maxValue?.SetValue(int.Parse(dictionary[key2]));
      randomID?.Random(dictionary);
      IDictionaryPool<int, string>.Release(dictionary);
      return true;
    }

    public override CommonArrayComponent.IInput<SharedPInt> Copy()
    {
      CommonArrayComponent.IntInput intInput = ReferencePool.Acquire<CommonArrayComponent.IntInput>();
      SharedPInt[] input = this.input;
      intInput.input = input != null ? input.Copy() : (SharedPInt[]) null;
      intInput.deleteID = this.deleteID?.Copy();
      intInput.deleteNum = this.deleteNum?.Copy();
      return (CommonArrayComponent.IInput<SharedPInt>) intInput;
    }

    public override void Clear()
    {
      SharedPInt[] input = this.input;
      if (input != null)
        input.Release();
      SharedPInt deleteId = this.deleteID;
      if (deleteId != null)
        ((IReference) deleteId).Release();
      CommonArrayComponent.IDeleteByNum<SharedPInt> deleteNum = this.deleteNum;
      if (deleteNum == null)
        return;
      ((IReference) deleteNum).Release();
    }
  }

  public class FloatInput : CommonArrayComponent.InputBase<SharedPFloat>
  {
    public override bool OnEnter(
      SharedPInt minValueID,
      SharedPFloat minValue,
      SharedPInt maxValueID,
      SharedPFloat maxValue,
      CommonArrayComponent.IRandom<SharedPFloat> randomID)
    {
      SharedPFloat[] input = this.input;
      List<SharedPFloat> list = input != null ? ((IEnumerable<SharedPFloat>) input).ToList<SharedPFloat>() : (List<SharedPFloat>) null;
      if (LinqExtensions.IsNullOrEmpty<SharedPFloat>((IList<SharedPFloat>) list))
        return false;
      Dictionary<int, string> dictionary = IDictionaryPool<int, string>.Get();
      for (int index = 0; index < list.Count; ++index)
      {
        if (list[index] != null)
          dictionary.Add(index, list[index].Value.ToString());
      }
      if (this.deleteID != null)
        dictionary.Remove(this.deleteID.Value);
      this.deleteNum?.DeleteByNum(ref dictionary, (float) list.Count);
      if (dictionary.Count == 0)
        return false;
      float maxValue1 = float.MaxValue;
      int key1 = 0;
      float minValue1 = float.MinValue;
      int key2 = 0;
      for (int key3 = 0; key3 < list.Count; ++key3)
      {
        if (dictionary.ContainsKey(key3))
        {
          if ((double) float.Parse(dictionary[key3]) < (double) maxValue1)
          {
            maxValue1 = float.Parse(dictionary[key3]);
            key1 = key3;
          }
          if ((double) float.Parse(dictionary[key3]) > (double) minValue1)
          {
            minValue1 = float.Parse(dictionary[key3]);
            key2 = key3;
          }
        }
      }
      minValueID?.SetValue(key1);
      minValue?.SetValue(float.Parse(dictionary[key1]));
      maxValueID?.SetValue(key2);
      maxValue?.SetValue(float.Parse(dictionary[key2]));
      randomID?.Random(dictionary);
      IDictionaryPool<int, string>.Release(dictionary);
      return true;
    }

    public override CommonArrayComponent.IInput<SharedPFloat> Copy()
    {
      CommonArrayComponent.FloatInput floatInput = ReferencePool.Acquire<CommonArrayComponent.FloatInput>();
      SharedPFloat[] input = this.input;
      floatInput.input = input != null ? input.Copy() : (SharedPFloat[]) null;
      floatInput.deleteID = this.deleteID?.Copy();
      floatInput.deleteNum = this.deleteNum?.Copy();
      return (CommonArrayComponent.IInput<SharedPFloat>) floatInput;
    }

    public override void Clear()
    {
      SharedPFloat[] input = this.input;
      if (input != null)
        input.Release();
      SharedPInt deleteId = this.deleteID;
      if (deleteId != null)
        ((IReference) deleteId).Release();
      CommonArrayComponent.IDeleteByNum<SharedPFloat> deleteNum = this.deleteNum;
      if (deleteNum == null)
        return;
      ((IReference) deleteNum).Release();
    }
  }

  public interface IDeleteByNum<T> : 
    IDynamicParams<CommonArrayComponent.IDeleteByNum<T>>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IDeleteByNum<T>>,
    IReference,
    IDynamicEditorInit
  {
    void DeleteByNum(ref Dictionary<int, string> dictionary, float count);
  }

  public abstract class DeleteByNumBase<T> : 
    CommonArrayComponent.IDeleteByNum<T>,
    IDynamicParams<CommonArrayComponent.IDeleteByNum<T>>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IDeleteByNum<T>>,
    IReference,
    IDynamicEditorInit
    where T : SharedParams
  {
    public T deleteNum;

    public void SafeSetReferenceID(int uid) => this.deleteNum?.SafeSetReferenceID(uid);

    public abstract CommonArrayComponent.IDeleteByNum<T> Copy();

    public void Clear()
    {
      // ISSUE: variable of a boxed type
      var deleteNum = (object) this.deleteNum;
      if (deleteNum == null)
        return;
      ((IReference) (object) (T) deleteNum).Release();
    }

    public abstract void DeleteByNum(ref Dictionary<int, string> dictionary, float count);
    public void EditorInit()
    {
    }
  }

  public class DeleteByInt : CommonArrayComponent.DeleteByNumBase<SharedPInt>
  {
    public override CommonArrayComponent.IDeleteByNum<SharedPInt> Copy()
    {
      CommonArrayComponent.DeleteByInt deleteByInt = ReferencePool.Acquire<CommonArrayComponent.DeleteByInt>();
      deleteByInt.deleteNum = this.deleteNum?.Copy();
      return (CommonArrayComponent.IDeleteByNum<SharedPInt>) deleteByInt;
    }

    public override void DeleteByNum(ref Dictionary<int, string> dictionary, float count)
    {
      if (this.deleteNum == null)
        return;
      for (int key = 0; (double) key < (double) count; ++key)
      {
        if (dictionary.ContainsKey(key) && int.Parse(dictionary[key]) == this.deleteNum.Value)
          dictionary.Remove(key);
      }
    }
  }

  public class DeleteByFloat : CommonArrayComponent.DeleteByNumBase<SharedPFloat>
  {
    public override CommonArrayComponent.IDeleteByNum<SharedPFloat> Copy()
    {
      CommonArrayComponent.DeleteByFloat deleteByFloat = ReferencePool.Acquire<CommonArrayComponent.DeleteByFloat>();
      deleteByFloat.deleteNum = this.deleteNum?.Copy();
      return (CommonArrayComponent.IDeleteByNum<SharedPFloat>) deleteByFloat;
    }

    public override void DeleteByNum(ref Dictionary<int, string> dictionary, float count)
    {
      if (this.deleteNum == null)
        return;
      for (int key = 0; (double) key < (double) count; ++key)
      {
        if (dictionary.ContainsKey(key) && (double) Mathf.Abs(float.Parse(dictionary[key]) - this.deleteNum.Value) < 9.9999997473787516E-05)
          dictionary.Remove(key);
      }
    }
  }

  public interface IRandom<T> : 
    IDynamicParams<CommonArrayComponent.IRandom<T>>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IRandom<T>>,
    IReference,
    IDynamicEditorInit
  {
    void Random(Dictionary<int, string> dictionary);
  }

  public abstract class RandomBase<T> : 
    CommonArrayComponent.IRandom<T>,
    IDynamicParams<CommonArrayComponent.IRandom<T>>,
    IDynamicReference,
    IDynamicCopy<CommonArrayComponent.IRandom<T>>,
    IReference,
    IDynamicEditorInit
    where T : SharedParams
  {
    public SharedPInt randomID;
    public T random;

    public void SafeSetReferenceID(int uid)
    {
      this.randomID?.SafeSetReferenceID(uid);
      this.random?.SafeSetReferenceID(uid);
    }

    public abstract CommonArrayComponent.IRandom<T> Copy();

    public void Clear()
    {
      SharedPInt randomId = this.randomID;
      if (randomId != null)
        ((IReference) randomId).Release();
      // ISSUE: variable of a boxed type
      var random = (object) this.random;
      if (random == null)
        return;
      ((IReference) (object) (T) random).Release();
    }

    public abstract void Random(Dictionary<int, string> dictionary);
    public void EditorInit()
    {
    }
  }

  public class RandomInt : CommonArrayComponent.RandomBase<SharedPInt>
  {
    public override CommonArrayComponent.IRandom<SharedPInt> Copy()
    {
      CommonArrayComponent.RandomInt randomInt = ReferencePool.Acquire<CommonArrayComponent.RandomInt>();
      randomInt.randomID = this.randomID?.Copy();
      randomInt.random = this.random?.Copy();
      return (CommonArrayComponent.IRandom<SharedPInt>) randomInt;
    }

    public override void Random(Dictionary<int, string> dictionary)
    {
      int count = dictionary.Count;
      if (count == 0)
        return;
      int index = UnityEngine.Random.Range(0, count);
      KeyValuePair<int, string> keyValuePair = dictionary.ElementAt<KeyValuePair<int, string>>(index);
      this.randomID?.SetValue(keyValuePair.Key);
      this.random?.SetValue(int.Parse(keyValuePair.Value));
    }
  }

  public class RandomFloat : CommonArrayComponent.RandomBase<SharedPFloat>
  {
    public override CommonArrayComponent.IRandom<SharedPFloat> Copy()
    {
      CommonArrayComponent.RandomFloat randomFloat = ReferencePool.Acquire<CommonArrayComponent.RandomFloat>();
      randomFloat.randomID = this.randomID?.Copy();
      randomFloat.random = this.random?.Copy();
      return (CommonArrayComponent.IRandom<SharedPFloat>) randomFloat;
    }

    public override void Random(Dictionary<int, string> dictionary)
    {
      int count = dictionary.Count;
      if (count == 0)
        return;
      int index = UnityEngine.Random.Range(0, count);
      KeyValuePair<int, string> keyValuePair = dictionary.ElementAt<KeyValuePair<int, string>>(index);
      this.randomID?.SetValue(keyValuePair.Key);
      this.random?.SetValue(float.Parse(keyValuePair.Value));
    }
  }
}
