// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.SharedVarEditorInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace CODEROR.Scripts.Battle;

public class SharedVarEditorInfo
{
  public string ParamName;
  public int ParamKey;
  public Type ParamType;
  public bool isOperation;

  public Type GetBaseGenericType() => this.ParamType.BaseType.GetGenericArguments()[0];

  public SharedVarEditorInfo()
  {
    this.ParamKey = 0;
    this.ParamName = "Default";
    this.ParamType = (Type) null;
  }

  public SharedVarEditorInfo(int key, string paramName, Type paramType)
  {
    this.ParamKey = key;
    this.ParamName = paramName;
    this.ParamType = paramType;
  }
}
