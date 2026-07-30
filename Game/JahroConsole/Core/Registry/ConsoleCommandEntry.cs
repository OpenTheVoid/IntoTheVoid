// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.ConsoleCommandEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using System.Text;

#nullable disable
namespace JahroConsole.Core.Registry;

internal class ConsoleCommandEntry
{
  internal Action<bool> FavoritesStateChanged;
  internal Action OnExecuted;

  internal string Name { get; private set; }

  internal string Description { get; private set; }

  internal MethodInfo MethodInfo { get; private set; }

  internal string SimpleName { get; private set; }

  internal bool Favorite { get; private set; }

  internal bool Custom { get; private set; }

  internal object[] LatestParams { get; set; }

  internal ConsoleCommandEntry(JahroCommandAttribute attribute)
  {
    this.Name = attribute.MethodName.Trim();
    this.Description = attribute.MethodDescription.Trim();
  }

  internal void SetMethodInfo(MethodInfo methodInfo)
  {
    this.MethodInfo = methodInfo;
    this.SimpleName = this.GetSimpleName();
    this.LatestParams = this.GetParametersDefaultValues();
  }

  internal void SetFavorite(bool favorite)
  {
    if (this.Favorite != favorite)
      this.FavoritesStateChanged(favorite);
    this.Favorite = favorite;
  }

  internal void SetFavorite(bool favorite, bool notify)
  {
    if (this.Favorite != favorite & notify)
      this.FavoritesStateChanged(favorite);
    this.Favorite = favorite;
  }

  internal void Executed(object[] parameters)
  {
    this.LatestParams = parameters;
    this.OnExecuted();
  }

  internal string GetSimpleName()
  {
    string simpleName = this.Name;
    foreach (ParameterInfo parameter in this.MethodInfo.GetParameters())
      simpleName = $"{simpleName}|{parameter.ParameterType.Name}";
    return simpleName;
  }

  internal string GetReadableParameters()
  {
    StringBuilder stringBuilder = new StringBuilder();
    ParameterInfo[] parameters = this.MethodInfo.GetParameters();
    if (parameters.Length == 0)
      return string.Empty;
    stringBuilder.Append("(");
    for (int index = 0; index < parameters.Length; ++index)
    {
      stringBuilder.Append(parameters[index].ParameterType.Name.ToLower());
      if (index + 1 < parameters.Length)
        stringBuilder.Append(",");
    }
    stringBuilder.Append(")");
    return stringBuilder.ToString();
  }

  private object[] GetParametersDefaultValues()
  {
    ParameterInfo[] parameters = this.MethodInfo.GetParameters();
    if (parameters.Length == 0)
      return (object[]) null;
    object[] parametersDefaultValues = new object[parameters.Length];
    for (int index = 0; index < parameters.Length; ++index)
    {
      ParameterInfo parameterInfo = parameters[index];
      if (parameterInfo.HasDefaultValue)
        parametersDefaultValues[index] = parameterInfo.DefaultValue;
    }
    return parametersDefaultValues;
  }
}
