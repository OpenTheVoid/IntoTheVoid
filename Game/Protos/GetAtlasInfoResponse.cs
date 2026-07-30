// Decompiled with JetBrains decompiler
// Type: Protos.GetAtlasInfoResponse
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

public sealed class GetAtlasInfoResponse : 
  IMessage<GetAtlasInfoResponse>,
  IMessage,
  IEquatable<GetAtlasInfoResponse>,
  IDeepCloneable<GetAtlasInfoResponse>
{
  private static readonly MessageParser<GetAtlasInfoResponse> _parser = new MessageParser<GetAtlasInfoResponse>((Func<GetAtlasInfoResponse>) (() => new GetAtlasInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_itemIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> itemIDs_ = new RepeatedField<int>();
  public const int QuestPacksFieldNumber = 2;
  private static readonly FieldCodec<QuestPack> _repeated_questPacks_codec = FieldCodec.ForMessage<QuestPack>(18U, QuestPack.Parser);
  private readonly RepeatedField<QuestPack> questPacks_ = new RepeatedField<QuestPack>();

  [DebuggerNonUserCode]
  public static MessageParser<GetAtlasInfoResponse> Parser => GetAtlasInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[71];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetAtlasInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetAtlasInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetAtlasInfoResponse(GetAtlasInfoResponse other)
    : this()
  {
    this.itemIDs_ = other.itemIDs_.Clone();
    this.questPacks_ = other.questPacks_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetAtlasInfoResponse Clone() => new GetAtlasInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ItemIDs => this.itemIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<QuestPack> QuestPacks => this.questPacks_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetAtlasInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetAtlasInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.itemIDs_.Equals(other.itemIDs_) && this.questPacks_.Equals(other.questPacks_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.itemIDs_.GetHashCode() ^ this.questPacks_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.itemIDs_.WriteTo(output, GetAtlasInfoResponse._repeated_itemIDs_codec);
    this.questPacks_.WriteTo(output, GetAtlasInfoResponse._repeated_questPacks_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.itemIDs_.CalculateSize(GetAtlasInfoResponse._repeated_itemIDs_codec) + this.questPacks_.CalculateSize(GetAtlasInfoResponse._repeated_questPacks_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetAtlasInfoResponse other)
  {
    if (other == null)
      return;
    this.itemIDs_.Add((IEnumerable<int>) other.itemIDs_);
    this.questPacks_.Add((IEnumerable<QuestPack>) other.questPacks_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
        case 10:
          this.itemIDs_.AddEntriesFrom(input, GetAtlasInfoResponse._repeated_itemIDs_codec);
          continue;
        case 18:
          this.questPacks_.AddEntriesFrom(input, GetAtlasInfoResponse._repeated_questPacks_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
