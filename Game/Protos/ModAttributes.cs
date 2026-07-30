// Decompiled with JetBrains decompiler
// Type: Protos.ModAttributes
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

public sealed class ModAttributes : 
  IMessage<ModAttributes>,
  IMessage,
  IEquatable<ModAttributes>,
  IDeepCloneable<ModAttributes>
{
  private static readonly MessageParser<ModAttributes> _parser = new MessageParser<ModAttributes>((Func<ModAttributes>) (() => new ModAttributes()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentAttributesFieldNumber = 1;
  private static readonly MapField<int, float>.Codec _map_currentAttributes_codec = new MapField<int, float>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForFloat(21U, 0.0f), 10U);
  private readonly MapField<int, float> currentAttributes_ = new MapField<int, float>();
  public const int NewAttributesFieldNumber = 2;
  private static readonly MapField<int, float>.Codec _map_newAttributes_codec = new MapField<int, float>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForFloat(21U, 0.0f), 18U);
  private readonly MapField<int, float> newAttributes_ = new MapField<int, float>();
  public const int RivenTypeFieldNumber = 3;
  private int rivenType_;
  public const int MRLimitFieldNumber = 4;
  private int mRLimit_;
  public const int CastCountFieldNumber = 5;
  private int castCount_;

  [DebuggerNonUserCode]
  public static MessageParser<ModAttributes> Parser => ModAttributes._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[44];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModAttributes.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModAttributes()
  {
  }

  [DebuggerNonUserCode]
  public ModAttributes(ModAttributes other)
    : this()
  {
    this.currentAttributes_ = other.currentAttributes_.Clone();
    this.newAttributes_ = other.newAttributes_.Clone();
    this.rivenType_ = other.rivenType_;
    this.mRLimit_ = other.mRLimit_;
    this.castCount_ = other.castCount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModAttributes Clone() => new ModAttributes(this);

  [DebuggerNonUserCode]
  public MapField<int, float> CurrentAttributes => this.currentAttributes_;

  [DebuggerNonUserCode]
  public MapField<int, float> NewAttributes => this.newAttributes_;

  [DebuggerNonUserCode]
  public int RivenType
  {
    get => this.rivenType_;
    set => this.rivenType_ = value;
  }

  [DebuggerNonUserCode]
  public int MRLimit
  {
    get => this.mRLimit_;
    set => this.mRLimit_ = value;
  }

  [DebuggerNonUserCode]
  public int CastCount
  {
    get => this.castCount_;
    set => this.castCount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModAttributes);

  [DebuggerNonUserCode]
  public bool Equals(ModAttributes other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrentAttributes.Equals(other.CurrentAttributes) && this.NewAttributes.Equals(other.NewAttributes) && this.RivenType == other.RivenType && this.MRLimit == other.MRLimit && this.CastCount == other.CastCount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.CurrentAttributes.GetHashCode() ^ this.NewAttributes.GetHashCode();
    if (this.RivenType != 0)
      hashCode ^= this.RivenType.GetHashCode();
    if (this.MRLimit != 0)
      hashCode ^= this.MRLimit.GetHashCode();
    if (this.CastCount != 0)
      hashCode ^= this.CastCount.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.currentAttributes_.WriteTo(output, ModAttributes._map_currentAttributes_codec);
    this.newAttributes_.WriteTo(output, ModAttributes._map_newAttributes_codec);
    if (this.RivenType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.RivenType);
    }
    if (this.MRLimit != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.MRLimit);
    }
    if (this.CastCount != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.CastCount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.currentAttributes_.CalculateSize(ModAttributes._map_currentAttributes_codec) + this.newAttributes_.CalculateSize(ModAttributes._map_newAttributes_codec);
    if (this.RivenType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RivenType);
    if (this.MRLimit != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MRLimit);
    if (this.CastCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CastCount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModAttributes other)
  {
    if (other == null)
      return;
    this.currentAttributes_.Add((IDictionary<int, float>) other.currentAttributes_);
    this.newAttributes_.Add((IDictionary<int, float>) other.newAttributes_);
    if (other.RivenType != 0)
      this.RivenType = other.RivenType;
    if (other.MRLimit != 0)
      this.MRLimit = other.MRLimit;
    if (other.CastCount != 0)
      this.CastCount = other.CastCount;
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
          this.currentAttributes_.AddEntriesFrom(input, ModAttributes._map_currentAttributes_codec);
          continue;
        case 18:
          this.newAttributes_.AddEntriesFrom(input, ModAttributes._map_newAttributes_codec);
          continue;
        case 24:
          this.RivenType = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.MRLimit = input.ReadInt32();
          continue;
        case 40:
          this.CastCount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
