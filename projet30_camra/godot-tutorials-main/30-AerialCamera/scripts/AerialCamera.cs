using Godot;

namespace Tutorial30_AerialCamera
{

	public partial class AerialCamera : Node3D
	{
		private const float DragSpeed = 0.01f;

		private Camera3D _cam;

		private float _screenRatio;
		private bool _dragging;
		private bool _draggingLeft;

		private Vector3 _rightVec, _forwardVec;

		public override void _Ready()
		{
			_cam = GetNode<Camera3D>("Camera3D");
			Vector2 screenSize = GetViewport().GetVisibleRect().Size;
			_screenRatio = screenSize.Y / screenSize.X;
			_GetMoveVectors();
		}

		private void _GetMoveVectors() {
			Vector3 offset = _cam.GlobalPosition - GlobalPosition;
			_rightVec = _cam.Transform.Basis.X;
			_forwardVec = new Vector3(offset.X, 0, offset.Z).Normalized();
		}

	

	}

}
