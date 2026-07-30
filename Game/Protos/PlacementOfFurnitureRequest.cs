// Decompiled with JetBrains decompiler
// Type: Protos.PlacementOfFurnitureRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PlacementOfFurnitureRequest : 
  IMessage<PlacementOfFurnitureRequest>,
  IMessage,
  IEquatable<PlacementOfFurnitureRequest>,
  IDeepCloneable<PlacementOfFurnitureRequest>
{
  private static readonly MessageParser<PlacementOfFurnitureRequest> _parser = new MessageParser<PlacementOfFurnitureRequest>((Func<PlacementOfFurnitureRequest>) (() => new PlacementOfFurnitureRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private int type_;
  public const int FurnitureFieldNumber = 2;
  private FurnitureItem furniture_;

  [DebuggerNonUserCode]
  public static MessageParser<PlacementOfFurnitureRequest> Parser
  {
    get => PlacementOfFurnitureRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FurnitureReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlacementOfFurnitureRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlacementOfFurnitureRequest()
  {
  }

  [DebuggerNonUserCode]
  public PlacementOfFurnitureRequest(PlacementOfFurnitureRequest other)
    : this()
  {
    this.type_ = other.type_;
    this.furniture_ = other.furniture_ != null ? other.furniture_.Clone() : (FurnitureItem) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlacementOfFurnitureRequest Clone() => new PlacementOfFurnitureRequest(this);

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public FurnitureItem Furniture
  {
    get => this.furniture_;
    set => this.furniture_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlacementOfFurnitureRequest);

  [DebuggerNonUserCode]
  public bool Equals(PlacementOfFurnitureRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && object.Equals((object) this.Furniture, (object) other.Furniture) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != 0)
      hashCode ^= this.Type.GetHashCode();
    if (this.furniture_ != null)
      hashCode ^= this.Furniture.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Type);
    }
    if (this.furniture_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Furniture);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.furniture_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Furniture);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlacementOfFurnitureRequest other)
  {
    if (other == null)
      return;
    if (other.Type != 0)
      this.Type = other.Type;
    if (other.furniture_ != null)
    {
      if (this.furniture_ == null)
        this.Furniture = new FurnitureItem();
      this.Furniture.MergeFrom(other.Furniture);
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
          this.Type = input.ReadInt32();
          continue;
        case 18:
          if (this.furniture_ == null)
            this.Furniture = new FurnitureItem();
          input.ReadMessage((IMessage) this.Furniture);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
