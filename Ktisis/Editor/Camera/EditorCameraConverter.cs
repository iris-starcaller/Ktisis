using Ktisis.Data.Files;
using Ktisis.Editor.Camera.Types;

namespace Ktisis.Editor.Camera;

public class EditorCameraConverter {
	private readonly EditorCamera _camera;

	public EditorCameraConverter(EditorCamera camera) {
		this._camera = camera;
	}

	public unsafe void Apply(CameraFile file) {
		if (!this._camera.IsValid) return;

		var Camera = this._camera.Camera;

		if (!string.IsNullOrWhiteSpace(file.Nickname))
			this._camera.Name = file.Nickname;

		this._camera.SetDelimited(file.IsDelimited);

		if (file.IsNoCollide)
			this._camera.Flags |= CameraFlags.NoCollide;
		else
			this._camera.Flags &= ~CameraFlags.NoCollide;

		this._camera.OrthographicZoom = file.OrthographicZoom;
		this._camera.SetOrthographic(file.IsOrthographic);

		this._camera.IsTracking = false;
		this._camera.FixedPosition = file.FixedPosition;
		this._camera.RelativeOffset = file.RelativeOffset;

		Camera->Angle = file.Angle;
		Camera->Pan = file.Pan;
		Camera->Rotation = file.Rotation;
		Camera->Zoom = file.Zoom;
		this._camera.GameCamera->FoV = file.FoV;
		Camera->Distance = file.Distance;
	}

	public CameraFile? Save() {
		if (!this._camera.IsValid) return null;

		var file = new CameraFile { Nickname = this._camera.Name };
		this.Write(file);
		return file;
	}

	private unsafe void Write(CameraFile file) {
		var Camera = this._camera.Camera;

		file.FixedPosition = this._camera.FixedPosition ?? this._camera.GetPosition() - this._camera.RelativeOffset;
		file.RelativeOffset = this._camera.RelativeOffset;

		file.Angle = Camera->Angle;
		file.Pan = Camera->Pan;

		file.Rotation = Camera->Rotation;
		file.Zoom = Camera->Zoom;
		file.FoV = this._camera.GameCamera->FoV;

		file.Distance = Camera->Distance;

		file.IsNoCollide = this._camera.IsNoCollide;
		file.IsDelimited = this._camera.IsDelimited;
		file.IsOrthographic = this._camera.IsOrthographic;
		file.OrthographicZoom = this._camera.OrthographicZoom;
	}
}
