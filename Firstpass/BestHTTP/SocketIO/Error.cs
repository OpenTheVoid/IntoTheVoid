// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Error
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.SocketIO;

public sealed class Error
{
  public SocketIOErrors Code { get; private set; }

  public string Message { get; private set; }

  public Error(SocketIOErrors code, string msg)
  {
    this.Code = code;
    this.Message = msg;
  }

  public override string ToString() => $"Code: {this.Code.ToString()} Message: \"{this.Message}\"";
}
