// Decompiled with JetBrains decompiler
// Type: Protos.KickPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class KickPushResponse : 
  IMessage<KickPushResponse>,
  IMessage,
  IEquatable<KickPushResponse>,
  IDeepCloneable<KickPushResponse>
{
  private static readonly MessageParser<KickPushResponse> _parser = new MessageParser<KickPushResponse>((Func<KickPushResponse>) (() => new KickPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ErrFieldNumber = 1;
  private PError err_;

  [DebuggerNonUserCode]
  public static MessageParser<KickPushResponse> Parser => KickPushResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[135];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => KickPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public KickPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public KickPushResponse(KickPushResponse other)
    : this()
  {
    this.err_ = other.err_ != null ? other.err_.Clone() : (PError) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public KickPushResponse Clone() => new KickPushResponse(this);

  [DebuggerNonUserCode]
  public PError Err
  {
    get => this.err_;
    set => this.err_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as KickPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(KickPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Err, (object) other.Err) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.err_ != null)
      hashCode ^= this.Err.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.err_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Err);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.err_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Err);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(KickPushResponse other)
  {
    if (other == null)
      return;
    if (other.err_ != null)
    {
      if (this.err_ == null)
        this.Err = new PError();
      this.Err.MergeFrom(other.Err);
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
        if (this.err_ == null)
          this.Err = new PError();
        input.ReadMessage((IMessage) this.Err);
      }
    }
  }
}
