// Decompiled with JetBrains decompiler
// Type: BestHTTP.Extensions.ExceptionHelper
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace BestHTTP.Extensions;

public static class ExceptionHelper
{
  public static Exception ServerClosedTCPStream()
  {
    return new Exception("TCP Stream closed unexpectedly by the remote server");
  }
}
