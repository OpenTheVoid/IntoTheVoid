// Decompiled with JetBrains decompiler
// Type: ConsoleProDebug
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public static class ConsoleProDebug
{
  public static void Clear()
  {
  }

  public static void LogToFilter(string inLog, string inFilterName, Object inContext = null)
  {
    Debug.Log((object) $"{inLog}\nCPAPI:{{\"cmd\":\"Filter\" \"name\":\"{inFilterName}\"}}", inContext);
  }

  public static void LogAsType(string inLog, string inTypeName, Object inContext = null)
  {
    Debug.Log((object) $"{inLog}\nCPAPI:{{\"cmd\":\"LogType\" \"name\":\"{inTypeName}\"}}", inContext);
  }

  public static void Watch(string inName, string inValue)
  {
    Debug.Log((object) $"{inName} : {inValue}\nCPAPI:{{\"cmd\":\"Watch\" \"name\":\"{inName}\"}}");
  }

  public static void Search(string inText)
  {
    Debug.Log((object) $"\nCPAPI:{{\"cmd\":\"Search\" \"text\":\"{inText}\"}}");
  }
}
