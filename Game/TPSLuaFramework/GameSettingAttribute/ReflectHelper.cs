// Decompiled with JetBrains decompiler
// Type: TPSLuaFramework.GameSettingAttribute.ReflectHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Reflection;
using XLua;

#nullable disable
namespace TPSLuaFramework.GameSettingAttribute;

[LuaCallCSharp(GenFlag.No)]
public static class ReflectHelper
{
  public static FieldInfo[] GetFields(object setting)
  {
    return setting.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
  }
}
