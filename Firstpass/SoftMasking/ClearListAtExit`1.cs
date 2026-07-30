// Decompiled with JetBrains decompiler
// Type: SoftMasking.ClearListAtExit`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SoftMasking;

internal struct ClearListAtExit<T>(List<T> list) : IDisposable
{
  private List<T> _list = list;

  public void Dispose() => this._list.Clear();
}
