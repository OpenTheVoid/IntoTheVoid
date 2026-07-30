// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildRecordResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetGuildRecordResponse : 
  IMessage<GetGuildRecordResponse>,
  IMessage,
  IEquatable<GetGuildRecordResponse>,
  IDeepCloneable<GetGuildRecordResponse>
{
  private static readonly MessageParser<GetGuildRecordResponse> _parser = new MessageParser<GetGuildRecordResponse>((Func<GetGuildRecordResponse>) (() => new GetGuildRecordResponse()));
  private UnknownFieldSet _unknownFields;
  public const int GuildRecordListFieldNumber = 1;
  private static readonly FieldCodec<GuildRecord> _repeated_guildRecordList_codec = FieldCodec.ForMessage<GuildRecord>(10U, GuildRecord.Parser);
  private readonly RepeatedField<GuildRecord> guildRecordList_ = new RepeatedField<GuildRecord>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildRecordResponse> Parser => GetGuildRecordResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[23];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildRecordResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildRecordResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildRecordResponse(GetGuildRecordResponse other)
    : this()
  {
    this.guildRecordList_ = other.guildRecordList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildRecordResponse Clone() => new GetGuildRecordResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<GuildRecord> GuildRecordList => this.guildRecordList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildRecordResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildRecordResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.guildRecordList_.Equals(other.guildRecordList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.guildRecordList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.guildRecordList_.WriteTo(output, GetGuildRecordResponse._repeated_guildRecordList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.guildRecordList_.CalculateSize(GetGuildRecordResponse._repeated_guildRecordList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildRecordResponse other)
  {
    if (other == null)
      return;
    this.guildRecordList_.Add((IEnumerable<GuildRecord>) other.guildRecordList_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.guildRecordList_.AddEntriesFrom(input, GetGuildRecordResponse._repeated_guildRecordList_codec);
    }
  }
}
