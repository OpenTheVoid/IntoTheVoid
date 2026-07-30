// Decompiled with JetBrains decompiler
// Type: Protos.EntryResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EntryResponse : 
  IMessage<EntryResponse>,
  IMessage,
  IEquatable<EntryResponse>,
  IDeepCloneable<EntryResponse>
{
  private static readonly MessageParser<EntryResponse> _parser = new MessageParser<EntryResponse>((Func<EntryResponse>) (() => new EntryResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UnixFieldNumber = 1;
  private long unix_;

  [DebuggerNonUserCode]
  public static MessageParser<EntryResponse> Parser => EntryResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EntryResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EntryResponse()
  {
  }

  [DebuggerNonUserCode]
  public EntryResponse(EntryResponse other)
    : this()
  {
    this.unix_ = other.unix_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EntryResponse Clone() => new EntryResponse(this);

  [DebuggerNonUserCode]
  public long Unix
  {
    get => this.unix_;
    set => this.unix_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EntryResponse);

  [DebuggerNonUserCode]
  public bool Equals(EntryResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Unix == other.Unix && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Unix != 0L)
      hashCode ^= this.Unix.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Unix != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.Unix);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Unix != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Unix);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EntryResponse other)
  {
    if (other == null)
      return;
    if (other.Unix != 0L)
      this.Unix = other.Unix;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Unix = input.ReadInt64();
    }
  }
}
