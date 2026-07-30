// Decompiled with JetBrains decompiler
// Type: Protos.CheatPaymentFinishResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatPaymentFinishResponse : 
  IMessage<CheatPaymentFinishResponse>,
  IMessage,
  IEquatable<CheatPaymentFinishResponse>,
  IDeepCloneable<CheatPaymentFinishResponse>
{
  private static readonly MessageParser<CheatPaymentFinishResponse> _parser = new MessageParser<CheatPaymentFinishResponse>((Func<CheatPaymentFinishResponse>) (() => new CheatPaymentFinishResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatPaymentFinishResponse> Parser
  {
    get => CheatPaymentFinishResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[54];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatPaymentFinishResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatPaymentFinishResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatPaymentFinishResponse(CheatPaymentFinishResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatPaymentFinishResponse Clone() => new CheatPaymentFinishResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatPaymentFinishResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatPaymentFinishResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatPaymentFinishResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.updateInfo_ == null)
          this.UpdateInfo = new UpdateInfo();
        input.ReadMessage((IMessage) this.UpdateInfo);
      }
    }
  }
}
