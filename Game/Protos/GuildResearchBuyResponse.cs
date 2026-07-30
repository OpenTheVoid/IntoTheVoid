// Decompiled with JetBrains decompiler
// Type: Protos.GuildResearchBuyResponse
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

public sealed class GuildResearchBuyResponse : 
  IMessage<GuildResearchBuyResponse>,
  IMessage,
  IEquatable<GuildResearchBuyResponse>,
  IDeepCloneable<GuildResearchBuyResponse>
{
  private static readonly MessageParser<GuildResearchBuyResponse> _parser = new MessageParser<GuildResearchBuyResponse>((Func<GuildResearchBuyResponse>) (() => new GuildResearchBuyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int BuyCountFieldNumber = 2;
  private static readonly MapField<int, int>.Codec _map_buyCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<int, int> buyCount_ = new MapField<int, int>();
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildResearchBuyResponse> Parser => GuildResearchBuyResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[58];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildResearchBuyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildResearchBuyResponse()
  {
  }

  [DebuggerNonUserCode]
  public GuildResearchBuyResponse(GuildResearchBuyResponse other)
    : this()
  {
    this.id_ = other.id_;
    this.buyCount_ = other.buyCount_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildResearchBuyResponse Clone() => new GuildResearchBuyResponse(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> BuyCount => this.buyCount_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildResearchBuyResponse);

  [DebuggerNonUserCode]
  public bool Equals(GuildResearchBuyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.BuyCount.Equals(other.BuyCount) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Id != 0)
      num ^= this.Id.GetHashCode();
    int hashCode = num ^ this.BuyCount.GetHashCode();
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
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Id);
    }
    this.buyCount_.WriteTo(output, GuildResearchBuyResponse._map_buyCount_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Id != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Id);
    int size = num + this.buyCount_.CalculateSize(GuildResearchBuyResponse._map_buyCount_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildResearchBuyResponse other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    this.buyCount_.Add((IDictionary<int, int>) other.buyCount_);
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
      switch (num)
      {
        case 8:
          this.Id = input.ReadInt32();
          continue;
        case 18:
          this.buyCount_.AddEntriesFrom(input, GuildResearchBuyResponse._map_buyCount_codec);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
