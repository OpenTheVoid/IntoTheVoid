// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnumExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Concurrent;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class EnumExtensions
{
  private static readonly ConcurrentDictionary<AnimGraph_StateSelector.CharacterAnimationState, string> s_enumStringValues = new ConcurrentDictionary<AnimGraph_StateSelector.CharacterAnimationState, string>();
  private static readonly ConcurrentDictionary<AnimGraph_AdditiveAnims.AdditiveAnimState, string> s_enumStringValues2 = new ConcurrentDictionary<AnimGraph_AdditiveAnims.AdditiveAnimState, string>();
  private static readonly ConcurrentDictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, string> s_enumStringValues3 = new ConcurrentDictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, string>();
  private static readonly ConcurrentDictionary<PoseState, string> s_enumStringValues4 = new ConcurrentDictionary<PoseState, string>();

  private static string[] GetEnumStrings<T>()
  {
    IList values = (IList) Enum.GetValues(typeof (T));
    string[] enumStrings = new string[values.Count];
    for (int index = 0; index < values.Count; ++index)
      enumStrings[index] = values[index].ToString();
    return enumStrings;
  }

  public static string ToStringCached(
    this AnimGraph_StateSelector.CharacterAnimationState myEnum)
  {
    try
    {
      return EnumExtensions.s_enumStringValues.GetOrAdd(myEnum, (Func<AnimGraph_StateSelector.CharacterAnimationState, string>) (v => v.ToString()));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) (ex?.ToString() + $"{myEnum}"));
      throw;
    }
  }

  public static string ToStringCached(
    this AnimGraph_AdditiveAnims.AdditiveAnimState myEnum)
  {
    try
    {
      return EnumExtensions.s_enumStringValues2.GetOrAdd(myEnum, (Func<AnimGraph_AdditiveAnims.AdditiveAnimState, string>) (v => v.ToString()));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) (ex?.ToString() + $"{myEnum}"));
      throw;
    }
  }

  public static string ToStringCached(
    this AnimGraph_SimpleStateSelector.CharacterCityAnimationState myEnum)
  {
    try
    {
      return EnumExtensions.s_enumStringValues3.GetOrAdd(myEnum, (Func<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, string>) (v => v.ToString()));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) (ex?.ToString() + $"{myEnum}"));
      throw;
    }
  }

  public static string ToStringCached(this PoseState myEnum)
  {
    try
    {
      return EnumExtensions.s_enumStringValues4.GetOrAdd(myEnum, (Func<PoseState, string>) (v => v.ToString()));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) (ex?.ToString() + $"{myEnum}"));
      throw;
    }
  }
}
