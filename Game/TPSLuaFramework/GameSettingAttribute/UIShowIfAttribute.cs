// Decompiled with JetBrains decompiler
// Type: TPSLuaFramework.GameSettingAttribute.UIShowIfAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSLuaFramework.GameSettingAttribute;

[LuaCallCSharp(GenFlag.No)]
[AttributeUsage(AttributeTargets.All, Inherited = true, AllowMultiple = true)]
public class UIShowIfAttribute : Attribute
{
  private static DevicePerformanceLevel devicePerformanceLevel = DevicePerformanceUtil.GetDevicePerformanceLevel();
  public object value;
  public object[] values;
  public string fieldName;
  private UIShowIfAttribute.Platform platformValue;
  private UIShowIfAttribute.DeviceComparerData devicePerfComparerData;
  private UIShowIfAttribute.Kind kind;

  public UIShowIfAttribute(string fieldName, object value)
  {
    this.kind = UIShowIfAttribute.Kind.Field;
    this.fieldName = fieldName;
    this.value = value;
  }

  public UIShowIfAttribute(string fieldName, object[] values)
  {
    this.kind = UIShowIfAttribute.Kind.Field;
    this.fieldName = fieldName;
    this.values = values;
  }

  public UIShowIfAttribute(UIShowIfAttribute.Platform platform)
  {
    this.kind = UIShowIfAttribute.Kind.Platform;
    this.platformValue = platform;
  }

  public UIShowIfAttribute(
    UIShowIfAttribute.DevicePerformanceComparer comparer,
    DevicePerformanceLevel targetLvl)
  {
    this.kind = UIShowIfAttribute.Kind.DevicePerfomance;
    this.devicePerfComparerData = new UIShowIfAttribute.DeviceComparerData()
    {
      comparer = comparer,
      targetLvl = targetLvl
    };
  }

  private bool PlatformIsOk()
  {
    if (this.kind == UIShowIfAttribute.Kind.Platform)
    {
      if (this.platformValue == UIShowIfAttribute.Platform.Mobile)
        return Application.isMobilePlatform;
      if (this.platformValue == UIShowIfAttribute.Platform.PC)
        return !Application.isMobilePlatform;
    }
    return true;
  }

  public static bool IsValid(UIShowIfAttribute[] attributes)
  {
    if (attributes == null || attributes.Length == 0)
      return true;
    foreach (UIShowIfAttribute attribute in attributes)
    {
      if (attribute.kind != UIShowIfAttribute.Kind.Field && (!attribute.DevicePerformanceIsOk() || !attribute.PlatformIsOk()))
        return false;
    }
    return true;
  }

  public static bool IsPerformanceValid(UIShowIfAttribute[] attributes)
  {
    if (attributes == null || attributes.Length == 0)
      return true;
    foreach (UIShowIfAttribute attribute in attributes)
    {
      if (attribute.kind != UIShowIfAttribute.Kind.Field && attribute.kind != UIShowIfAttribute.Kind.Platform && !attribute.DevicePerformanceIsOk())
        return false;
    }
    return true;
  }

  public bool DevicePerformanceIsOk()
  {
    if (this.kind == UIShowIfAttribute.Kind.DevicePerfomance)
    {
      if (this.devicePerfComparerData.comparer == UIShowIfAttribute.DevicePerformanceComparer.GT)
        return UIShowIfAttribute.devicePerformanceLevel > this.devicePerfComparerData.targetLvl;
      if (this.devicePerfComparerData.comparer == UIShowIfAttribute.DevicePerformanceComparer.LT)
        return UIShowIfAttribute.devicePerformanceLevel < this.devicePerfComparerData.targetLvl;
      if (this.devicePerfComparerData.comparer == UIShowIfAttribute.DevicePerformanceComparer.GE)
        return UIShowIfAttribute.devicePerformanceLevel >= this.devicePerfComparerData.targetLvl;
      if (this.devicePerfComparerData.comparer == UIShowIfAttribute.DevicePerformanceComparer.LE)
        return UIShowIfAttribute.devicePerformanceLevel <= this.devicePerfComparerData.targetLvl;
      if (this.devicePerfComparerData.comparer == UIShowIfAttribute.DevicePerformanceComparer.EQ)
        return UIShowIfAttribute.devicePerformanceLevel == this.devicePerfComparerData.targetLvl;
    }
    return true;
  }

  public bool IsOk(object a)
  {
    if (this.kind == UIShowIfAttribute.Kind.Field)
      return this.value != null ? a.Equals(this.value) : Array.IndexOf<object>(this.values, a) != -1;
    if (this.kind == UIShowIfAttribute.Kind.Platform)
      return this.PlatformIsOk();
    return this.kind == UIShowIfAttribute.Kind.DevicePerfomance && this.DevicePerformanceIsOk();
  }

  private enum Kind
  {
    None,
    Field,
    Platform,
    DevicePerfomance,
  }

  public enum Platform
  {
    None,
    Mobile,
    PC,
  }

  public enum DevicePerformanceComparer
  {
    None,
    GT,
    LT,
    GE,
    LE,
    EQ,
  }

  private struct DeviceComparerData
  {
    public UIShowIfAttribute.DevicePerformanceComparer comparer;
    public DevicePerformanceLevel targetLvl;
  }
}
