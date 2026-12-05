using Newtonsoft.Json;
using UnityEngine;

namespace ImageOverlayRenewal.Core;

public class OverlayData {
    public string Name { get; set; } = "Image";
    public bool PreserveAspectRatio { get; set; } 
    public TileSize Size { get; set; } = TileSize.Overspread;
    public int SideLength { get; set; } = 8640;
    public int PositionX { get; set; }
    public int PositionY { get; set; }
    public float Rotation { get; set; }
    public byte Opacity { get; set; } = 30;
    [JsonIgnore] public Texture2D Texture { get; set; }

    public OverlayData(string name) => Name = name;

    public OverlayData(string name,bool preserveAspectRatio, TileSize size, int sideLength, int positionX, int positionY, float rotation, byte opacity) : this(name) {
        PreserveAspectRatio = preserveAspectRatio;
        Size = size;
        SideLength = sideLength;
        PositionX = positionX;
        PositionY = positionY;
        Rotation = rotation;
        Opacity = opacity;
    }

    public OverlayData(string name, bool preserveAspectRatio, TileSize size, int sideLength, int positionX, int positionY, float rotation, byte opacity, Texture2D texture) : this(name, preserveAspectRatio, size, sideLength, positionX, positionY, rotation, opacity) => Texture = texture;
    public OverlayData(string name, Texture2D texture) : this(name) => Texture = texture;
    public OverlayData() { }

    public override string ToString() => $"Name: {Name}, Size: {Size}, SideLength: {SideLength}, PositionX: {PositionX}, PositionY: {PositionY}, Rotation: {Rotation}, Opacity: {Opacity} {GetTextureFormat()}";

    public void SetDefault() {
        Size = TileSize.Overspread;
        SideLength = 8640;
        PositionX = 0;
        PositionY = 0;
        Rotation = 0;
        Opacity = 30;
        PreserveAspectRatio = false;
    }

    private string GetTextureFormat() => Texture != null ? $"Texture Format: {Texture.format.ToString()}" : string.Empty;
}