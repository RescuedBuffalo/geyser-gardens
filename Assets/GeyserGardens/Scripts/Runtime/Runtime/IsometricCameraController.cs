using System;
using GeyserGardens.Core;
using GeyserGardens.Presentation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace GeyserGardens.Runtime
{
    public sealed class IsometricCameraController : MonoBehaviour
    {
        private Camera _camera;
        private Func<bool> _isInputBlocked;
        private Vector3 _focus;
        private float _yaw = 45f;
        private float _targetYaw = 45f;
        private float _orthographicSize = 42f;
        private Vector3 _localFocus;
        private float _localOrthographicSize = 42f;

        public bool IsAtlasOpen { get; private set; }
        public Vector3 WorldFocus => _focus;
        public float ViewSize =>
            _camera != null ? _camera.orthographicSize : _orthographicSize;

        public void Initialize(Camera targetCamera)
        {
            Initialize(targetCamera, null);
        }

        public void Initialize(
            Camera targetCamera,
            Func<bool> isInputBlocked)
        {
            _camera = targetCamera;
            _isInputBlocked = isInputBlocked;
            _camera.orthographic = true;
            _camera.orthographicSize = _orthographicSize;
            _camera.nearClipPlane = 0.1f;
            _camera.farClipPlane = 1000f;
            _focus = new Vector3(0f, 0f, 0f);
            ApplyTransform(immediate: true);
        }

        public void FocusOn(
            Vector3 worldPosition,
            float orthographicSize = 42f)
        {
            IsAtlasOpen = false;
            _focus = ClampFocus(worldPosition);
            _orthographicSize = Mathf.Clamp(orthographicSize, 6f, 110f);
        }

        public void ToggleAtlas()
        {
            SetAtlasOpen(!IsAtlasOpen);
        }

        public void SetAtlasOpen(bool open)
        {
            if (open == IsAtlasOpen)
            {
                RefreshTileStreaming();
                return;
            }

            if (open)
            {
                _localFocus = _focus;
                _localOrthographicSize = _orthographicSize;
                IsAtlasOpen = true;
                _focus = new Vector3(0f, 0f, -4f);
                _orthographicSize = 176f;
            }
            else
            {
                IsAtlasOpen = false;
                _focus = _localFocus;
                _orthographicSize = _localOrthographicSize;
            }

            if (_camera != null)
            {
                _camera.orthographicSize = _orthographicSize;
                ApplyTransform(immediate: true);
                RefreshTileStreaming();
            }
        }

        private void RefreshTileStreaming()
        {
            YellowstoneTileDressingLayer[] layers =
                FindObjectsByType<YellowstoneTileDressingLayer>(
                    FindObjectsInactive.Exclude,
                    FindObjectsSortMode.None);
            for (int i = 0; i < layers.Length; i++)
            {
                YellowstoneTileDressingLayer layer = layers[i];
                if (layer != null &&
                    layer.gameObject.scene == gameObject.scene)
                {
                    layer.BindCamera(_camera);
                }
            }
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                return;
            }

            if (_isInputBlocked != null && _isInputBlocked())
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            float deltaTime = Time.unscaledDeltaTime;

            Vector2 move = Vector2.zero;
            if (keyboard != null && !IsAtlasOpen)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                {
                    move.y += 1f;
                }

                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                {
                    move.y -= 1f;
                }

                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                {
                    move.x += 1f;
                }

                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                {
                    move.x -= 1f;
                }

                if (keyboard.qKey.wasPressedThisFrame)
                {
                    _targetYaw -= 90f;
                }

                if (keyboard.eKey.wasPressedThisFrame)
                {
                    _targetYaw += 90f;
                }
            }

            bool pointerOverUi = EventSystem.current != null &&
                                 EventSystem.current.IsPointerOverGameObject();
            if (mouse != null && !IsAtlasOpen)
            {
                if (mouse.middleButton.isPressed && !pointerOverUi)
                {
                    Vector2 mouseDelta = mouse.delta.ReadValue();
                    move += new Vector2(-mouseDelta.x, -mouseDelta.y) * 0.035f;
                }

                if (!pointerOverUi)
                {
                    float scroll = mouse.scroll.ReadValue().y;
                    if (Mathf.Abs(scroll) > 0.01f)
                    {
                        _orthographicSize = Mathf.Clamp(
                            _orthographicSize *
                            Mathf.Exp(-scroll * 0.0015f),
                            6f,
                            110f);
                    }
                }
            }

            if (move.sqrMagnitude > 0.001f)
            {
                if (move.sqrMagnitude > 1f)
                {
                    move.Normalize();
                }

                Quaternion yawRotation = Quaternion.Euler(0f, _yaw, 0f);
                Vector3 forward = yawRotation * Vector3.forward;
                Vector3 right = yawRotation * Vector3.right;
                float panSpeed = Mathf.Lerp(
                    8f,
                    82f,
                    Mathf.InverseLerp(6f, 110f, _orthographicSize));
                _focus += (forward * move.y + right * move.x) * panSpeed * deltaTime;
                _focus = ClampFocus(_focus);
            }

            _yaw = Mathf.LerpAngle(_yaw, _targetYaw, 1f - Mathf.Exp(-8f * deltaTime));
            _camera.orthographicSize = Mathf.Lerp(
                _camera.orthographicSize,
                _orthographicSize,
                1f - Mathf.Exp(-14f * deltaTime));
            ApplyTransform(immediate: false);
        }

        private void ApplyTransform(bool immediate)
        {
            float yaw = immediate ? _targetYaw : _yaw;
            Quaternion rotation = Quaternion.Euler(55f, yaw, 0f);
            float distance = Mathf.Max(
                34f,
                _camera != null ? _camera.orthographicSize * 1.65f : 34f);
            transform.rotation = rotation;
            transform.position = _focus - rotation * Vector3.forward * distance;
        }

        private static Vector3 ClampFocus(Vector3 focus)
        {
            focus.x = Mathf.Clamp(
                focus.x,
                -YellowstoneWorldLayout.WorldHalfWidth + 10f,
                YellowstoneWorldLayout.WorldHalfWidth - 10f);
            focus.y = 0f;
            focus.z = Mathf.Clamp(
                focus.z,
                -YellowstoneWorldLayout.WorldHalfHeight + 10f,
                YellowstoneWorldLayout.WorldHalfHeight - 10f);
            return focus;
        }
    }
}
