// Decompiled with JetBrains decompiler
// Type: Protos.PurchaseModResponse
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

public sealed class PurchaseModResponse : 
  IMessage<PurchaseModResponse>,
  IMessage,
  IEquatable<PurchaseModResponse>,
  IDeepCloneable<PurchaseModResponse>
{
  private static readonly MessageParser<PurchaseModResponse> _parser = new MessageParser<PurchaseModResponse>((Func<PurchaseModResponse>) (() => new PurchaseModResponse()));
  private UnknownFieldSet _unknownFields;
  public const int DelModSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_delModSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> delModSeqIDs_ = new RepeatedField<int>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int LowCountFieldNumber = 3;
  private int lowCount_;
  public const int MidCountFieldNumber = 4;
  private int midCount_;
  public const int HighCountFieldNumber = 5;
  private int highCount_;

  [DebuggerNonUserCode]
  public static MessageParser<PurchaseModResponse> Parser => PurchaseModResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[50];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PurchaseModResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PurchaseModResponse()
  {
  }

  [DebuggerNonUserCode]
  public PurchaseModResponse(PurchaseModResponse other)
    : this()
  {
    this.delModSeqIDs_ = other.delModSeqIDs_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.lowCount_ = other.lowCount_;
    this.midCount_ = other.midCount_;
    this.highCount_ = other.highCount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PurchaseModResponse Clone() => new PurchaseModResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> DelModSeqIDs => this.delModSeqIDs_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int LowCount
  {
    get => this.lowCount_;
    set => this.lowCount_ = value;
  }

  [DebuggerNonUserCode]
  public int MidCount
  {
    get => this.midCount_;
    set => this.midCount_ = value;
  }

  [DebuggerNonUserCode]
  public int HighCount
  {
    get => this.highCount_;
    set => this.highCount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PurchaseModResponse);

  [DebuggerNonUserCode]
  public bool Equals(PurchaseModResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.delModSeqIDs_.Equals(other.delModSeqIDs_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.LowCount == other.LowCount && this.MidCount == other.MidCount && this.HighCount == other.HighCount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.delModSeqIDs_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.LowCount != 0)
      hashCode ^= this.LowCount.GetHashCode();
    if (this.MidCount != 0)
      hashCode ^= this.MidCount.GetHashCode();
    if (this.HighCount != 0)
      hashCode ^= this.HighCount.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.delModSeqIDs_.WriteTo(output, PurchaseModResponse._repeated_delModSeqIDs_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.LowCount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LowCount);
    }
    if (this.MidCount != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.MidCount);
    }
    if (this.HighCount != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.HighCount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.delModSeqIDs_.CalculateSize(PurchaseModResponse._repeated_delModSeqIDs_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.LowCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LowCount);
    if (this.MidCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MidCount);
    if (this.HighCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.HighCount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PurchaseModResponse other)
  {
    if (other == null)
      return;
    this.delModSeqIDs_.Add((IEnumerable<int>) other.delModSeqIDs_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.LowCount != 0)
      this.LowCount = other.LowCount;
    if (other.MidCount != 0)
      this.MidCount = other.MidCount;
    if (other.HighCount != 0)
      this.HighCount = other.HighCount;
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
          this.delModSeqIDs_.AddEntriesFrom(input, PurchaseModResponse._repeated_delModSeqIDs_codec);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 24:
          this.LowCount = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.MidCount = input.ReadInt32();
          continue;
        case 40:
          this.HighCount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
