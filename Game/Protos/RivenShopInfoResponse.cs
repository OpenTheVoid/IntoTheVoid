// Decompiled with JetBrains decompiler
// Type: Protos.RivenShopInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RivenShopInfoResponse : 
  IMessage<RivenShopInfoResponse>,
  IMessage,
  IEquatable<RivenShopInfoResponse>,
  IDeepCloneable<RivenShopInfoResponse>
{
  private static readonly MessageParser<RivenShopInfoResponse> _parser = new MessageParser<RivenShopInfoResponse>((Func<RivenShopInfoResponse>) (() => new RivenShopInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IsOpeningFieldNumber = 1;
  private bool isOpening_;
  public const int StartTimestampFieldNumber = 2;
  private long startTimestamp_;
  public const int EndTimestampFieldNumber = 3;
  private long endTimestamp_;
  public const int IsNewRefreshCheckedFieldNumber = 4;
  private bool isNewRefreshChecked_;

  [DebuggerNonUserCode]
  public static MessageParser<RivenShopInfoResponse> Parser => RivenShopInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => EventReflection.Descriptor.MessageTypes[32 /*0x20*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RivenShopInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RivenShopInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public RivenShopInfoResponse(RivenShopInfoResponse other)
    : this()
  {
    this.isOpening_ = other.isOpening_;
    this.startTimestamp_ = other.startTimestamp_;
    this.endTimestamp_ = other.endTimestamp_;
    this.isNewRefreshChecked_ = other.isNewRefreshChecked_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RivenShopInfoResponse Clone() => new RivenShopInfoResponse(this);

  [DebuggerNonUserCode]
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public long StartTimestamp
  {
    get => this.startTimestamp_;
    set => this.startTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long EndTimestamp
  {
    get => this.endTimestamp_;
    set => this.endTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsNewRefreshChecked
  {
    get => this.isNewRefreshChecked_;
    set => this.isNewRefreshChecked_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RivenShopInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(RivenShopInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsOpening == other.IsOpening && this.StartTimestamp == other.StartTimestamp && this.EndTimestamp == other.EndTimestamp && this.IsNewRefreshChecked == other.IsNewRefreshChecked && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    bool flag;
    if (this.IsOpening)
    {
      int num = hashCode1;
      flag = this.IsOpening;
      int hashCode2 = flag.GetHashCode();
      hashCode1 = num ^ hashCode2;
    }
    long num1;
    if (this.StartTimestamp != 0L)
    {
      int num2 = hashCode1;
      num1 = this.StartTimestamp;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode3;
    }
    if (this.EndTimestamp != 0L)
    {
      int num3 = hashCode1;
      num1 = this.EndTimestamp;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode4;
    }
    if (this.IsNewRefreshChecked)
    {
      int num4 = hashCode1;
      flag = this.IsNewRefreshChecked;
      int hashCode5 = flag.GetHashCode();
      hashCode1 = num4 ^ hashCode5;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.IsOpening);
    }
    if (this.StartTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.StartTimestamp);
    }
    if (this.EndTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.EndTimestamp);
    }
    if (this.IsNewRefreshChecked)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.IsNewRefreshChecked);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.IsOpening)
      size += 2;
    if (this.StartTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.StartTimestamp);
    if (this.EndTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.EndTimestamp);
    if (this.IsNewRefreshChecked)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RivenShopInfoResponse other)
  {
    if (other == null)
      return;
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.StartTimestamp != 0L)
      this.StartTimestamp = other.StartTimestamp;
    if (other.EndTimestamp != 0L)
      this.EndTimestamp = other.EndTimestamp;
    if (other.IsNewRefreshChecked)
      this.IsNewRefreshChecked = other.IsNewRefreshChecked;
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
          this.IsOpening = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.StartTimestamp = input.ReadInt64();
          continue;
        case 24:
          this.EndTimestamp = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.IsNewRefreshChecked = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
