// Decompiled with JetBrains decompiler
// Type: Protos.ReactorInfoResponse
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

public sealed class ReactorInfoResponse : 
  IMessage<ReactorInfoResponse>,
  IMessage,
  IEquatable<ReactorInfoResponse>,
  IDeepCloneable<ReactorInfoResponse>
{
  private static readonly MessageParser<ReactorInfoResponse> _parser = new MessageParser<ReactorInfoResponse>((Func<ReactorInfoResponse>) (() => new ReactorInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RankFieldNumber = 1;
  private int rank_;
  public const int ProductionsFieldNumber = 2;
  private static readonly FieldCodec<ProductionInfo> _repeated_productions_codec = FieldCodec.ForMessage<ProductionInfo>(18U, ProductionInfo.Parser);
  private readonly RepeatedField<ProductionInfo> productions_ = new RepeatedField<ProductionInfo>();
  public const int LoadModInfoFieldNumber = 3;
  private static readonly FieldCodec<Protos.LoadModInfo> _repeated_loadModInfo_codec = FieldCodec.ForMessage<Protos.LoadModInfo>(26U, Protos.LoadModInfo.Parser);
  private readonly RepeatedField<Protos.LoadModInfo> loadModInfo_ = new RepeatedField<Protos.LoadModInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<ReactorInfoResponse> Parser => ReactorInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReactorReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReactorInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReactorInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReactorInfoResponse(ReactorInfoResponse other)
    : this()
  {
    this.rank_ = other.rank_;
    this.productions_ = other.productions_.Clone();
    this.loadModInfo_ = other.loadModInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReactorInfoResponse Clone() => new ReactorInfoResponse(this);

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ProductionInfo> Productions => this.productions_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.LoadModInfo> LoadModInfo => this.loadModInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReactorInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReactorInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Rank == other.Rank && this.productions_.Equals(other.productions_) && this.loadModInfo_.Equals(other.loadModInfo_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Rank != 0)
      num ^= this.Rank.GetHashCode();
    int hashCode = num ^ this.productions_.GetHashCode() ^ this.loadModInfo_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Rank);
    }
    this.productions_.WriteTo(output, ReactorInfoResponse._repeated_productions_codec);
    this.loadModInfo_.WriteTo(output, ReactorInfoResponse._repeated_loadModInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Rank != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    int size = num + this.productions_.CalculateSize(ReactorInfoResponse._repeated_productions_codec) + this.loadModInfo_.CalculateSize(ReactorInfoResponse._repeated_loadModInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReactorInfoResponse other)
  {
    if (other == null)
      return;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    this.productions_.Add((IEnumerable<ProductionInfo>) other.productions_);
    this.loadModInfo_.Add((IEnumerable<Protos.LoadModInfo>) other.loadModInfo_);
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
          this.Rank = input.ReadInt32();
          continue;
        case 18:
          this.productions_.AddEntriesFrom(input, ReactorInfoResponse._repeated_productions_codec);
          continue;
        case 26:
          this.loadModInfo_.AddEntriesFrom(input, ReactorInfoResponse._repeated_loadModInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
