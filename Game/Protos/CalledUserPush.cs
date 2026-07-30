// Decompiled with JetBrains decompiler
// Type: Protos.CalledUserPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CalledUserPush : 
  IMessage<CalledUserPush>,
  IMessage,
  IEquatable<CalledUserPush>,
  IDeepCloneable<CalledUserPush>
{
  private static readonly MessageParser<CalledUserPush> _parser = new MessageParser<CalledUserPush>((Func<CalledUserPush>) (() => new CalledUserPush()));
  private UnknownFieldSet _unknownFields;
  public const int CalledUIDFieldNumber = 1;
  private string calledUID_ = "";
  public const int NewAmountFieldNumber = 2;
  private int newAmount_;

  [DebuggerNonUserCode]
  public static MessageParser<CalledUserPush> Parser => CalledUserPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CalledUserPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public CalledUserPush()
  {
  }

  [DebuggerNonUserCode]
  public CalledUserPush(CalledUserPush other)
    : this()
  {
    this.calledUID_ = other.calledUID_;
    this.newAmount_ = other.newAmount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CalledUserPush Clone() => new CalledUserPush(this);

  [DebuggerNonUserCode]
  public string CalledUID
  {
    get => this.calledUID_;
    set => this.calledUID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int NewAmount
  {
    get => this.newAmount_;
    set => this.newAmount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CalledUserPush);

  [DebuggerNonUserCode]
  public bool Equals(CalledUserPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.CalledUID != other.CalledUID) && this.NewAmount == other.NewAmount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.CalledUID.Length != 0)
      hashCode ^= this.CalledUID.GetHashCode();
    if (this.NewAmount != 0)
      hashCode ^= this.NewAmount.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CalledUID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.CalledUID);
    }
    if (this.NewAmount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.NewAmount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CalledUID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.CalledUID);
    if (this.NewAmount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NewAmount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CalledUserPush other)
  {
    if (other == null)
      return;
    if (other.CalledUID.Length != 0)
      this.CalledUID = other.CalledUID;
    if (other.NewAmount != 0)
      this.NewAmount = other.NewAmount;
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
          this.CalledUID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.NewAmount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
