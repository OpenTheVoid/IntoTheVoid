// Decompiled with JetBrains decompiler
// Type: Protos.AlertEventInfoResponse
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

public sealed class AlertEventInfoResponse : 
  IMessage<AlertEventInfoResponse>,
  IMessage,
  IEquatable<AlertEventInfoResponse>,
  IDeepCloneable<AlertEventInfoResponse>
{
  private static readonly MessageParser<AlertEventInfoResponse> _parser = new MessageParser<AlertEventInfoResponse>((Func<AlertEventInfoResponse>) (() => new AlertEventInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfosFieldNumber = 1;
  private static readonly FieldCodec<AlertEventInfo> _repeated_infos_codec = FieldCodec.ForMessage<AlertEventInfo>(10U, AlertEventInfo.Parser);
  private readonly RepeatedField<AlertEventInfo> infos_ = new RepeatedField<AlertEventInfo>();
  public const int NewRefreshListFieldNumber = 2;
  private static readonly MapField<string, bool>.Codec _map_newRefreshList_codec = new MapField<string, bool>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForBool(16U /*0x10*/, false), 18U);
  private readonly MapField<string, bool> newRefreshList_ = new MapField<string, bool>();

  [DebuggerNonUserCode]
  public static MessageParser<AlertEventInfoResponse> Parser => AlertEventInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[242];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AlertEventInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AlertEventInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public AlertEventInfoResponse(AlertEventInfoResponse other)
    : this()
  {
    this.infos_ = other.infos_.Clone();
    this.newRefreshList_ = other.newRefreshList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AlertEventInfoResponse Clone() => new AlertEventInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<AlertEventInfo> Infos => this.infos_;

  [DebuggerNonUserCode]
  public MapField<string, bool> NewRefreshList => this.newRefreshList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AlertEventInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(AlertEventInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.infos_.Equals(other.infos_) && this.NewRefreshList.Equals(other.NewRefreshList) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.infos_.GetHashCode() ^ this.NewRefreshList.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.infos_.WriteTo(output, AlertEventInfoResponse._repeated_infos_codec);
    this.newRefreshList_.WriteTo(output, AlertEventInfoResponse._map_newRefreshList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.infos_.CalculateSize(AlertEventInfoResponse._repeated_infos_codec) + this.newRefreshList_.CalculateSize(AlertEventInfoResponse._map_newRefreshList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AlertEventInfoResponse other)
  {
    if (other == null)
      return;
    this.infos_.Add((IEnumerable<AlertEventInfo>) other.infos_);
    this.newRefreshList_.Add((IDictionary<string, bool>) other.newRefreshList_);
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
          this.infos_.AddEntriesFrom(input, AlertEventInfoResponse._repeated_infos_codec);
          continue;
        case 18:
          this.newRefreshList_.AddEntriesFrom(input, AlertEventInfoResponse._map_newRefreshList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
