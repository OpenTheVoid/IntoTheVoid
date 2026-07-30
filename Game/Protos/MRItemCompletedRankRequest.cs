// Decompiled with JetBrains decompiler
// Type: Protos.MRItemCompletedRankRequest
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

public sealed class MRItemCompletedRankRequest : 
  IMessage<MRItemCompletedRankRequest>,
  IMessage,
  IEquatable<MRItemCompletedRankRequest>,
  IDeepCloneable<MRItemCompletedRankRequest>
{
  private static readonly MessageParser<MRItemCompletedRankRequest> _parser = new MessageParser<MRItemCompletedRankRequest>((Func<MRItemCompletedRankRequest>) (() => new MRItemCompletedRankRequest()));
  private UnknownFieldSet _unknownFields;
  public const int MRItemMapFieldNumber = 1;
  private static readonly MapField<int, MRItemList>.Codec _map_mRItemMap_codec = new MapField<int, MRItemList>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<MRItemList>(18U, MRItemList.Parser), 10U);
  private readonly MapField<int, MRItemList> mRItemMap_ = new MapField<int, MRItemList>();

  [DebuggerNonUserCode]
  public static MessageParser<MRItemCompletedRankRequest> Parser
  {
    get => MRItemCompletedRankRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[114];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MRItemCompletedRankRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public MRItemCompletedRankRequest()
  {
  }

  [DebuggerNonUserCode]
  public MRItemCompletedRankRequest(MRItemCompletedRankRequest other)
    : this()
  {
    this.mRItemMap_ = other.mRItemMap_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MRItemCompletedRankRequest Clone() => new MRItemCompletedRankRequest(this);

  [DebuggerNonUserCode]
  public MapField<int, MRItemList> MRItemMap => this.mRItemMap_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MRItemCompletedRankRequest);

  [DebuggerNonUserCode]
  public bool Equals(MRItemCompletedRankRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MRItemMap.Equals(other.MRItemMap) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.MRItemMap.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.mRItemMap_.WriteTo(output, MRItemCompletedRankRequest._map_mRItemMap_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.mRItemMap_.CalculateSize(MRItemCompletedRankRequest._map_mRItemMap_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MRItemCompletedRankRequest other)
  {
    if (other == null)
      return;
    this.mRItemMap_.Add((IDictionary<int, MRItemList>) other.mRItemMap_);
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
        this.mRItemMap_.AddEntriesFrom(input, MRItemCompletedRankRequest._map_mRItemMap_codec);
    }
  }
}
