// Decompiled with JetBrains decompiler
// Type: PixelCrushers.Vector3SerializationSurrogate
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Runtime.Serialization;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public class Vector3SerializationSurrogate : ISerializationSurrogate
{
  public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
  {
    Vector3 vector3 = (Vector3) obj;
    info.AddValue("x", vector3.x);
    info.AddValue("y", vector3.y);
    info.AddValue("z", vector3.z);
  }

  public object SetObjectData(
    object obj,
    SerializationInfo info,
    StreamingContext context,
    ISurrogateSelector selector)
  {
    obj = (object) ((Vector3) obj with
    {
      x = (float) info.GetValue("x", typeof (float)),
      y = (float) info.GetValue("y", typeof (float)),
      z = (float) info.GetValue("z", typeof (float))
    });
    return obj;
  }
}
