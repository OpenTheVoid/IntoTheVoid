// Decompiled with JetBrains decompiler
// Type: Protos.CS_EndlessChoose
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_EndlessChoose : 
  IMessage<CS_EndlessChoose>,
  IMessage,
  IEquatable<CS_EndlessChoose>,
  IDeepCloneable<CS_EndlessChoose>
{
  private static readonly MessageParser<CS_EndlessChoose> _parser = new MessageParser<CS_EndlessChoose>((Func<CS_EndlessChoose>) (() => new CS_EndlessChoose()));
  private UnknownFieldSet _unknownFields;
  public const int ChooseFieldNumber = 1;
  private int choose_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_EndlessChoose> Parser => CS_EndlessChoose._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[34];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_EndlessChoose.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_EndlessChoose()
  {
  }

  [DebuggerNonUserCode]
  public CS_EndlessChoose(CS_EndlessChoose other)
    : this()
  {
    this.choose_ = other.choose_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_EndlessChoose Clone() => new CS_EndlessChoose(this);

  [DebuggerNonUserCode]
  public int Choose
  {
    get => this.choose_;
    set => this.choose_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_EndlessChoose);

  [DebuggerNonUserCode]
  public bool Equals(CS_EndlessChoose other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Choose == other.Choose && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Choose != 0)
      hashCode ^= this.Choose.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Choose != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Choose);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Choose != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Choose);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_EndlessChoose other)
  {
    if (other == null)
      return;
    if (other.Choose != 0)
      this.Choose = other.Choose;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Choose = input.ReadInt32();
    }
  }
}
