// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ShaderLibrary
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

public static class ShaderLibrary
{
  public static Dictionary<string, Shader> shaderInstances = new Dictionary<string, Shader>();
  public static Shader[] preLoadedShaders;

  public static Shader GetShaderInstance(string shaderName)
  {
    if (ShaderLibrary.shaderInstances.ContainsKey(shaderName))
      return ShaderLibrary.shaderInstances[shaderName];
    Shader shaderInstance = Shader.Find(shaderName);
    if ((Object) shaderInstance != (Object) null)
      ShaderLibrary.shaderInstances.Add(shaderName, shaderInstance);
    return shaderInstance;
  }
}
