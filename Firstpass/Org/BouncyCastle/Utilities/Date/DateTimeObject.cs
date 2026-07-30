// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Date.DateTimeObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Utilities.Date;

public sealed class DateTimeObject
{
  private readonly DateTime dt;

  public DateTimeObject(DateTime dt) => this.dt = dt;

  public DateTime Value => this.dt;

  public override string ToString() => this.dt.ToString();
}
