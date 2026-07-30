// Decompiled with JetBrains decompiler
// Type: Protos.GuildSueResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildSueResponse : 
  IMessage<GuildSueResponse>,
  IMessage,
  IEquatable<GuildSueResponse>,
  IDeepCloneable<GuildSueResponse>
{
  private static readonly MessageParser<GuildSueResponse> _parser = new MessageParser<GuildSueResponse>((Func<GuildSueResponse>) (() => new GuildSueResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SueTimeFieldNumber = 1;
  private long sueTime_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildSueResponse> Parser => GuildSueResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[52];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildSueResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildSueResponse()
  {
  }

  [DebuggerNonUserCode]
  public GuildSueResponse(GuildSueResponse other)
    : this()
  {
    this.sueTime_ = other.sueTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildSueResponse Clone() => new GuildSueResponse(this);

  [DebuggerNonUserCode]
  public long SueTime
  {
    get => this.sueTime_;
    set => this.sueTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildSueResponse);

  [DebuggerNonUserCode]
  public bool Equals(GuildSueResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SueTime == other.SueTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SueTime != 0L)
      hashCode ^= this.SueTime.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SueTime != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.SueTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SueTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.SueTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildSueResponse other)
  {
    if (other == null)
      return;
    if (other.SueTime != 0L)
      this.SueTime = other.SueTime;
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
        this.SueTime = input.ReadInt64();
    }
  }
}
