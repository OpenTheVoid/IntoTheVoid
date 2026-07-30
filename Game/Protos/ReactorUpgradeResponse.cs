// Decompiled with JetBrains decompiler
// Type: Protos.ReactorUpgradeResponse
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

public sealed class ReactorUpgradeResponse : 
  IMessage<ReactorUpgradeResponse>,
  IMessage,
  IEquatable<ReactorUpgradeResponse>,
  IDeepCloneable<ReactorUpgradeResponse>
{
  private static readonly MessageParser<ReactorUpgradeResponse> _parser = new MessageParser<ReactorUpgradeResponse>((Func<ReactorUpgradeResponse>) (() => new ReactorUpgradeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RankFieldNumber = 1;
  private int rank_;
  public const int ProductionsFieldNumber = 2;
  private static readonly FieldCodec<ProductionInfo> _repeated_productions_codec = FieldCodec.ForMessage<ProductionInfo>(18U, ProductionInfo.Parser);
  private readonly RepeatedField<ProductionInfo> productions_ = new RepeatedField<ProductionInfo>();
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ReactorUpgradeResponse> Parser => ReactorUpgradeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReactorReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReactorUpgradeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReactorUpgradeResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReactorUpgradeResponse(ReactorUpgradeResponse other)
    : this()
  {
    this.rank_ = other.rank_;
    this.productions_ = other.productions_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReactorUpgradeResponse Clone() => new ReactorUpgradeResponse(this);

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ProductionInfo> Productions => this.productions_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReactorUpgradeResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReactorUpgradeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Rank == other.Rank && this.productions_.Equals(other.productions_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Rank != 0)
      num ^= this.Rank.GetHashCode();
    int hashCode = num ^ this.productions_.GetHashCode();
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
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Rank);
    }
    this.productions_.WriteTo(output, ReactorUpgradeResponse._repeated_productions_codec);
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
    if (this.Rank != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    int size = num + this.productions_.CalculateSize(ReactorUpgradeResponse._repeated_productions_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReactorUpgradeResponse other)
  {
    if (other == null)
      return;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    this.productions_.Add((IEnumerable<ProductionInfo>) other.productions_);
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
          this.Rank = input.ReadInt32();
          continue;
        case 18:
          this.productions_.AddEntriesFrom(input, ReactorUpgradeResponse._repeated_productions_codec);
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
