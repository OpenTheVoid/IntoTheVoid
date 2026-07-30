// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildResearchInfoResponse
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

public sealed class GetGuildResearchInfoResponse : 
  IMessage<GetGuildResearchInfoResponse>,
  IMessage,
  IEquatable<GetGuildResearchInfoResponse>,
  IDeepCloneable<GetGuildResearchInfoResponse>
{
  private static readonly MessageParser<GetGuildResearchInfoResponse> _parser = new MessageParser<GetGuildResearchInfoResponse>((Func<GetGuildResearchInfoResponse>) (() => new GetGuildResearchInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfoListFieldNumber = 1;
  private static readonly FieldCodec<GuildResearchInfo> _repeated_infoList_codec = FieldCodec.ForMessage<GuildResearchInfo>(10U, GuildResearchInfo.Parser);
  private readonly RepeatedField<GuildResearchInfo> infoList_ = new RepeatedField<GuildResearchInfo>();
  public const int BuyCountFieldNumber = 2;
  private static readonly MapField<int, int>.Codec _map_buyCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<int, int> buyCount_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildResearchInfoResponse> Parser
  {
    get => GetGuildResearchInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[54];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildResearchInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildResearchInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildResearchInfoResponse(GetGuildResearchInfoResponse other)
    : this()
  {
    this.infoList_ = other.infoList_.Clone();
    this.buyCount_ = other.buyCount_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildResearchInfoResponse Clone() => new GetGuildResearchInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<GuildResearchInfo> InfoList => this.infoList_;

  [DebuggerNonUserCode]
  public MapField<int, int> BuyCount => this.buyCount_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildResearchInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildResearchInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.infoList_.Equals(other.infoList_) && this.BuyCount.Equals(other.BuyCount) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.infoList_.GetHashCode() ^ this.BuyCount.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.infoList_.WriteTo(output, GetGuildResearchInfoResponse._repeated_infoList_codec);
    this.buyCount_.WriteTo(output, GetGuildResearchInfoResponse._map_buyCount_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.infoList_.CalculateSize(GetGuildResearchInfoResponse._repeated_infoList_codec) + this.buyCount_.CalculateSize(GetGuildResearchInfoResponse._map_buyCount_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildResearchInfoResponse other)
  {
    if (other == null)
      return;
    this.infoList_.Add((IEnumerable<GuildResearchInfo>) other.infoList_);
    this.buyCount_.Add((IDictionary<int, int>) other.buyCount_);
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
        case 10:
          this.infoList_.AddEntriesFrom(input, GetGuildResearchInfoResponse._repeated_infoList_codec);
          continue;
        case 18:
          this.buyCount_.AddEntriesFrom(input, GetGuildResearchInfoResponse._map_buyCount_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
