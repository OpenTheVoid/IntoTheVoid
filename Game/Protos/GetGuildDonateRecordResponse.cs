// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildDonateRecordResponse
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

public sealed class GetGuildDonateRecordResponse : 
  IMessage<GetGuildDonateRecordResponse>,
  IMessage,
  IEquatable<GetGuildDonateRecordResponse>,
  IDeepCloneable<GetGuildDonateRecordResponse>
{
  private static readonly MessageParser<GetGuildDonateRecordResponse> _parser = new MessageParser<GetGuildDonateRecordResponse>((Func<GetGuildDonateRecordResponse>) (() => new GetGuildDonateRecordResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TargetUIDFieldNumber = 1;
  private string targetUID_ = "";
  public const int DonateItemFieldNumber = 2;
  private static readonly MapField<int, long>.Codec _map_donateItem_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt64(16U /*0x10*/, 0L), 18U);
  private readonly MapField<int, long> donateItem_ = new MapField<int, long>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildDonateRecordResponse> Parser
  {
    get => GetGuildDonateRecordResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GuildReflection.Descriptor.MessageTypes[32 /*0x20*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildDonateRecordResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildDonateRecordResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildDonateRecordResponse(GetGuildDonateRecordResponse other)
    : this()
  {
    this.targetUID_ = other.targetUID_;
    this.donateItem_ = other.donateItem_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildDonateRecordResponse Clone() => new GetGuildDonateRecordResponse(this);

  [DebuggerNonUserCode]
  public string TargetUID
  {
    get => this.targetUID_;
    set => this.targetUID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<int, long> DonateItem => this.donateItem_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildDonateRecordResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildDonateRecordResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.TargetUID != other.TargetUID) && this.DonateItem.Equals(other.DonateItem) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.TargetUID.Length != 0)
      num ^= this.TargetUID.GetHashCode();
    int hashCode = num ^ this.DonateItem.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TargetUID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.TargetUID);
    }
    this.donateItem_.WriteTo(output, GetGuildDonateRecordResponse._map_donateItem_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.TargetUID.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.TargetUID);
    int size = num + this.donateItem_.CalculateSize(GetGuildDonateRecordResponse._map_donateItem_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildDonateRecordResponse other)
  {
    if (other == null)
      return;
    if (other.TargetUID.Length != 0)
      this.TargetUID = other.TargetUID;
    this.donateItem_.Add((IDictionary<int, long>) other.donateItem_);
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
          this.TargetUID = input.ReadString();
          continue;
        case 18:
          this.donateItem_.AddEntriesFrom(input, GetGuildDonateRecordResponse._map_donateItem_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
