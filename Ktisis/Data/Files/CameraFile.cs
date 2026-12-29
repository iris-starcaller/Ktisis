using System.Numerics;

namespace Ktisis.Data.Files;

public class CameraFile : JsonFile {
	public new string FileExtension { get; set; } = ".ktcamera";
	public new string TypeName { get; set; } = "Ktisis Camera";
	public const int CurrentVersion = 1;
	public new int FileVersion { get; set; } = CurrentVersion;

	public string Nickname { get; set; }

	public Vector3? FixedPosition { get; set; }
	public Vector3 RelativeOffset { get; set; }

	public Vector2 Angle { get; set; }
	public Vector2 Pan { get; set; }

	public float Rotation { get; set; }
	public float Zoom { get; set; }
	public float FoV { get; set; }

	public float Distance { get; set; }

	public bool IsNoCollide { get; set; }
	public bool IsDelimited { get; set; }
	public bool IsOrthographic { get; set; }
	public float OrthographicZoom { get; set; }
}
