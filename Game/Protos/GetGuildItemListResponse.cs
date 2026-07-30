// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildItemListResponse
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

public sealed class GetGuildItemListResponse : 
  IMessage<GetGuildItemListResponse>,
  IMessage,
  IEquatable<GetGuildItemListResponse>,
  IDeepCloneable<GetGuildItemListResponse>
{
  private static readonly MessageParser<GetGuildItemListResponse> _parser = new MessageParser<GetGuildItemListResponse>((Func<GetGuildItemListResponse>) (() => new GetGuildItemListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int GuildItemListFieldNumber = 1;
  private static readonly FieldCodec<GuildItem> _repeated_guildItemList_codec = FieldCodec.ForMessage<GuildItem>(10U, GuildItem.Parser);
  private readonly RepeatedField<GuildItem> guildItemList_ = new RepeatedField<GuildItem>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildItemListResponse> Parser => GetGuildItemListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[28];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildItemListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildItemListResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildItemListResponse(GetGuildItemListResponse other)
    : this()
  {
    this.guildItemList_ = other.guildItemList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildItemListResponse Clone() => new GetGuildItemListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<GuildItem> GuildItemList => this.guildItemList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildItemListResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildItemListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.guildItemList_.Equals(other.guildItemList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.guildItemList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.guildItemList_.WriteTo(output, GetGuildItemListResponse._repeated_guildItemList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.guildItemList_.CalculateSize(GetGuildItemListResponse._repeated_guildItemList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildItemListResponse other)
  {
    if (other == null)
      return;
    this.guildItemList_.Add((IEnumerable<GuildItem>) other.guildItemList_);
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
        this.guildItemList_.AddEntriesFrom(input, GetGuildItemListResponse._repeated_guildItemList_codec);
    }
  }
}
