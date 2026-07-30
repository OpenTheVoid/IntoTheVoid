// Decompiled with JetBrains decompiler
// Type: Protos.S_ExpRateNotify
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_ExpRateNotify : 
  IMessage<S_ExpRateNotify>,
  IMessage,
  IEquatable<S_ExpRateNotify>,
  IDeepCloneable<S_ExpRateNotify>
{
  private static readonly MessageParser<S_ExpRateNotify> _parser = new MessageParser<S_ExpRateNotify>((Func<S_ExpRateNotify>) (() => new S_ExpRateNotify()));
  private UnknownFieldSet _unknownFields;
  public const int RateFieldNumber = 1;
  private float rate_;

  [DebuggerNonUserCode]
  public static MessageParser<S_ExpRateNotify> Parser => S_ExpRateNotify._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[66];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_ExpRateNotify.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_ExpRateNotify()
  {
  }

  [DebuggerNonUserCode]
  public S_ExpRateNotify(S_ExpRateNotify other)
    : this()
  {
    this.rate_ = other.rate_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_ExpRateNotify Clone() => new S_ExpRateNotify(this);

  [DebuggerNonUserCode]
  public float Rate
  {
    get => this.rate_;
    set => this.rate_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_ExpRateNotify);

  [DebuggerNonUserCode]
  public bool Equals(S_ExpRateNotify other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Rate, other.Rate) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if ((double) this.Rate != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Rate);
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if ((double) this.Rate != 0.0)
    {
      output.WriteRawTag((byte) 13);
      output.WriteFloat(this.Rate);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if ((double) this.Rate != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_ExpRateNotify other)
  {
    if (other == null)
      return;
    if ((double) other.Rate != 0.0)
      this.Rate = other.Rate;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 13U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Rate = input.ReadFloat();
    }
  }
}
