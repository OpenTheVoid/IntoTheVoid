// Decompiled with JetBrains decompiler
// Type: Protos.CarrierManager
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

public sealed class CarrierManager : 
  IMessage<CarrierManager>,
  IMessage,
  IEquatable<CarrierManager>,
  IDeepCloneable<CarrierManager>
{
  private static readonly MessageParser<CarrierManager> _parser = new MessageParser<CarrierManager>((Func<CarrierManager>) (() => new CarrierManager()));
  private UnknownFieldSet _unknownFields;
  public const int ModCarrierListFieldNumber = 1;
  private static readonly FieldCodec<ModCarrier> _repeated_modCarrierList_codec = FieldCodec.ForMessage<ModCarrier>(10U, ModCarrier.Parser);
  private readonly RepeatedField<ModCarrier> modCarrierList_ = new RepeatedField<ModCarrier>();
  public const int ActiveCarrierFieldNumber = 2;
  private int activeCarrier_;

  [DebuggerNonUserCode]
  public static MessageParser<CarrierManager> Parser => CarrierManager._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[104];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CarrierManager.Descriptor;
  }

  [DebuggerNonUserCode]
  public CarrierManager()
  {
  }

  [DebuggerNonUserCode]
  public CarrierManager(CarrierManager other)
    : this()
  {
    this.modCarrierList_ = other.modCarrierList_.Clone();
    this.activeCarrier_ = other.activeCarrier_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CarrierManager Clone() => new CarrierManager(this);

  [DebuggerNonUserCode]
  public RepeatedField<ModCarrier> ModCarrierList => this.modCarrierList_;

  [DebuggerNonUserCode]
  public int ActiveCarrier
  {
    get => this.activeCarrier_;
    set => this.activeCarrier_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CarrierManager);

  [DebuggerNonUserCode]
  public bool Equals(CarrierManager other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.modCarrierList_.Equals(other.modCarrierList_) && this.ActiveCarrier == other.ActiveCarrier && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.modCarrierList_.GetHashCode();
    if (this.ActiveCarrier != 0)
      hashCode ^= this.ActiveCarrier.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.modCarrierList_.WriteTo(output, CarrierManager._repeated_modCarrierList_codec);
    if (this.ActiveCarrier != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ActiveCarrier);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.modCarrierList_.CalculateSize(CarrierManager._repeated_modCarrierList_codec);
    if (this.ActiveCarrier != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ActiveCarrier);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CarrierManager other)
  {
    if (other == null)
      return;
    this.modCarrierList_.Add((IEnumerable<ModCarrier>) other.modCarrierList_);
    if (other.ActiveCarrier != 0)
      this.ActiveCarrier = other.ActiveCarrier;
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
          this.modCarrierList_.AddEntriesFrom(input, CarrierManager._repeated_modCarrierList_codec);
          continue;
        case 16 /*0x10*/:
          this.ActiveCarrier = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
