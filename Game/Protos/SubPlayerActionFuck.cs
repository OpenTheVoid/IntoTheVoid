// Decompiled with JetBrains decompiler
// Type: Protos.SubPlayerActionFuck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SubPlayerActionFuck : 
  IMessage<SubPlayerActionFuck>,
  IMessage,
  IEquatable<SubPlayerActionFuck>,
  IDeepCloneable<SubPlayerActionFuck>
{
  private static readonly MessageParser<SubPlayerActionFuck> _parser = new MessageParser<SubPlayerActionFuck>((Func<SubPlayerActionFuck>) (() => new SubPlayerActionFuck()));
  private UnknownFieldSet _unknownFields;
  public const int KFieldNumber = 1;
  private int k_;
  public const int BFieldNumber = 2;
  private string b_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SubPlayerActionFuck> Parser => SubPlayerActionFuck._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[7];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SubPlayerActionFuck.Descriptor;
  }

  [DebuggerNonUserCode]
  public SubPlayerActionFuck()
  {
  }

  [DebuggerNonUserCode]
  public SubPlayerActionFuck(SubPlayerActionFuck other)
    : this()
  {
    this.k_ = other.k_;
    this.b_ = other.b_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SubPlayerActionFuck Clone() => new SubPlayerActionFuck(this);

  [DebuggerNonUserCode]
  public int K
  {
    get => this.k_;
    set => this.k_ = value;
  }

  [DebuggerNonUserCode]
  public string B
  {
    get => this.b_;
    set => this.b_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SubPlayerActionFuck);

  [DebuggerNonUserCode]
  public bool Equals(SubPlayerActionFuck other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.K == other.K && !(this.B != other.B) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.K != 0)
      hashCode ^= this.K.GetHashCode();
    if (this.B.Length != 0)
      hashCode ^= this.B.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.K != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.K);
    }
    if (this.B.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.B);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.K != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.K);
    if (this.B.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.B);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SubPlayerActionFuck other)
  {
    if (other == null)
      return;
    if (other.K != 0)
      this.K = other.K;
    if (other.B.Length != 0)
      this.B = other.B;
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
          this.K = input.ReadInt32();
          continue;
        case 18:
          this.B = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
