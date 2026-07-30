// Decompiled with JetBrains decompiler
// Type: CustomAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using UnityEngine;

#nullable disable
public class CustomAttribute : MonoBehaviour
{
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
  public class UISizeAttribute : Attribute
  {
    private int mSizeX;
    private int mSizeY;

    public UISizeAttribute(int xsize, int ysize)
    {
      this.mSizeX = xsize;
      this.mSizeY = ysize;
    }

    public static (int, int) GetSize(object enm)
    {
      MemberInfo[] member = enm.GetType().GetMember(enm.ToString());
      if (member.Length == 0)
        return (1920, 1080);
      return Attribute.GetCustomAttribute(member[0], typeof (CustomAttribute.UISizeAttribute)) is CustomAttribute.UISizeAttribute customAttribute ? (customAttribute.mSizeX, customAttribute.mSizeY) : (1920, 1080);
    }
  }
}
