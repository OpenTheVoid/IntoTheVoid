// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.StreamOverflowException
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO;

[Serializable]
public class StreamOverflowException : IOException
{
  public StreamOverflowException()
  {
  }

  public StreamOverflowException(string message)
    : base(message)
  {
  }

  public StreamOverflowException(string message, Exception exception)
    : base(message, exception)
  {
  }
}
