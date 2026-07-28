using GeyserGardens.Core;
using GeyserGardens.Presentation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace GeyserGardens.Runtime
{
    public sealed class ParkInputController : MonoBehaviour
    {
        private ParkWorld _world;
        private Camera _camera;
        private GameObject _ghost;
        private YellowstoneHexCoordinate _hoveredTile;
        private bool _hoverValid;
        private int _rotationQuarterTurns;

        public void Initialize(ParkWorld world, Camera targetCamera)
        {
            _world = world;
            _camera = targetCamera;
            _ghost = world.Art.CreatePlacementGhost(world.transform);
        }

        private void Update()
        {
            if (_world == null)
            {
                return;
            }

            if (HandleSimulationHotkeys())
            {
                _ghost.SetActive(false);
                _world.Hud.ClearPlacementPreview();
                return;
            }

            if (_world.Hud != null && _world.Hud.IsModalOpen)
            {
                _ghost.SetActive(false);
                _world.Hud.ClearPlacementPreview();
                return;
            }

            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            if (mouse == null)
            {
                return;
            }

            if (mouse.rightButton.wasPressedThisFrame)
            {
                if (_world.ActiveMode == PlacementMode.None &&
                    _world.Hud.IsBuildDrawerVisible)
                {
                    _world.Hud.ToggleBuildDrawer();
                }
                else
                {
                    _world.CancelTool();
                }
            }

            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                _rotationQuarterTurns = (_rotationQuarterTurns + 1) % 4;
            }

            bool pointerOverUi = EventSystem.current != null &&
                                 EventSystem.current.IsPointerOverGameObject();
            if (_world.ActiveMode == PlacementMode.Build && !pointerOverUi)
            {
                UpdatePlacementGhost(mouse.position.ReadValue());
            }
            else
            {
                _ghost.SetActive(false);
                _world.Hud.ClearPlacementPreview();
            }

            if (!mouse.leftButton.wasPressedThisFrame || pointerOverUi)
            {
                return;
            }

            if (_world.ActiveMode == PlacementMode.Build)
            {
                string placeReason = _hoverValid
                    ? string.Empty
                    : "That ground cannot hold this project.";
                if (_hoverValid &&
                    _world.TryPlaceOnWorldTile(
                        _world.ActiveBuildKind,
                        _hoveredTile,
                        _rotationQuarterTurns,
                        out placeReason))
                {
                    _world.Hud.ShowNotice(
                        $"Placed {ParkTuning.DisplayName(_world.ActiveBuildKind)}.",
                        new Color(0.2f, 1f, 0.65f),
                        1.5f);
                }
                else if (!string.IsNullOrEmpty(placeReason))
                {
                    _world.Hud.ShowNotice(placeReason, new Color(1f, 0.35f, 0.2f), 2.2f);
                }

                return;
            }

            TryInteractWithStructure(mouse.position.ReadValue());
        }

        private bool HandleSimulationHotkeys()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                _world.Hud.HandleEscape();
                return true;
            }

            if (_world.Hud.IsModalOpen)
            {
                return true;
            }

            if (keyboard.tabKey.wasPressedThisFrame)
            {
                _world.ToggleParkAtlas();
                return true;
            }

            if (keyboard.vKey.wasPressedThisFrame)
            {
                _world.CycleMapMode();
                return true;
            }

            if (keyboard.fKey.wasPressedThisFrame)
            {
                _world.FocusFirstMeadow();
                return true;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                _world.TogglePause();
                return true;
            }

            if (keyboard.cKey.wasPressedThisFrame)
            {
                _world.Hud.ToggleJournal();
                return true;
            }

            if (keyboard.bKey.wasPressedThisFrame)
            {
                if (_world.Simulation.FirstMeadow.IsActive)
                {
                    _world.FocusFirstMeadow();
                    _world.Hud.ShowNotice(
                        "Randy opens the construction yard after Buffalo Plains is safe for Juniper's herd.",
                        new Color(0.95f, 0.72f, 0.28f),
                        3.5f);
                    return true;
                }

                _world.Hud.ToggleBuildDrawer();
                return true;
            }

            if (keyboard.mKey.wasPressedThisFrame)
            {
                _world.Hud.ToggleManagement();
                return true;
            }

            if (keyboard.hKey.wasPressedThisFrame)
            {
                _world.Hud.ToggleHelp();
                return true;
            }

            if (keyboard.digit1Key.wasPressedThisFrame)
            {
                _world.SetSimulationSpeed(1f);
                return true;
            }

            if (keyboard.digit2Key.wasPressedThisFrame)
            {
                _world.SetSimulationSpeed(2f);
                return true;
            }

            if (keyboard.digit3Key.wasPressedThisFrame)
            {
                _world.SetSimulationSpeed(4f);
                return true;
            }

            return false;
        }

        private void UpdatePlacementGhost(Vector2 screenPosition)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            Plane buildPlane = new Plane(Vector3.up, Vector3.zero);
            if (!buildPlane.Raycast(ray, out float distance))
            {
                _ghost.SetActive(false);
                _world.Hud.ClearPlacementPreview();
                return;
            }

            Vector3 point = ray.GetPoint(distance);
            _hoveredTile = _world.WorldToYellowstoneTile(point);
            Vector3 snapped = _world.YellowstoneTileToWorld(_hoveredTile);
            _ghost.transform.position = snapped + Vector3.up * 0.3f;
            _ghost.transform.rotation = Quaternion.Euler(0f, _rotationQuarterTurns * 90f, 0f);
            _hoverValid = _world.CanPlaceOnWorldTile(
                _world.ActiveBuildKind,
                _hoveredTile,
                out string reason);
            _world.Hud.SetPlacementPreview(
                _hoveredTile,
                _rotationQuarterTurns,
                _hoverValid,
                _hoverValid
                    ? _world.WorldPlacementForecast(
                        _world.ActiveBuildKind,
                        _hoveredTile)
                    : reason);
            _world.Art.SetGhostValidity(_ghost, _hoverValid);
            _ghost.SetActive(true);
        }

        private void TryInteractWithStructure(Vector2 screenPosition)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            bool hasHit =
                Physics.Raycast(ray, out RaycastHit hit, 1000f);

            LivingYellowstoneTileView livingSite =
                hasHit
                    ? hit.collider.GetComponentInParent<
                        LivingYellowstoneTileView>()
                    : null;
            if (livingSite != null &&
                _world.Simulation.LivingYellowstone.IsAvailable)
            {
                _world.OpenLivingYellowstoneSite(
                    livingSite.Direction,
                    livingSite.Coordinate);
                return;
            }

            if (_world.IsParkAtlasOpen)
            {
                return;
            }

            FirstMeadowSiteView meadowSite =
                hasHit
                    ? hit.collider.GetComponentInParent<
                        FirstMeadowSiteView>()
                    : null;
            if (meadowSite != null &&
                _world.Simulation.FirstMeadow.IsActive)
            {
                if (!_world.TryStartFirstMeadowProject(
                        meadowSite.Project,
                        out string meadowReason) &&
                    !string.IsNullOrEmpty(meadowReason))
                {
                    _world.Hud.ShowNotice(
                        meadowReason,
                        new Color(0.95f, 0.58f, 0.24f),
                        3.5f);
                }

                return;
            }

            StructureView view = hasHit
                ? hit.collider.GetComponentInParent<StructureView>()
                : null;
            if (view == null)
            {
                if (_world.ActiveMode == PlacementMode.None &&
                    _world.Simulation.LivingYellowstone.IsAvailable)
                {
                    Plane landPlane =
                        new Plane(Vector3.up, Vector3.zero);
                    Vector3 point = hasHit
                        ? hit.point
                        : landPlane.Raycast(ray, out float distance)
                            ? ray.GetPoint(distance)
                            : Vector3.zero;
                    YellowstoneHexCoordinate coordinate =
                        _world.WorldToYellowstoneTile(point);
                    if (YellowstoneContinuousMap.TryGetTile(
                            coordinate,
                            out YellowstoneWorldTile tile) &&
                        tile.Biome != YellowstoneTileBiome.Lake)
                    {
                        _world.OpenLivingYellowstoneSite(
                            YellowstoneExpansionDirection.None,
                            coordinate);
                    }
                }

                return;
            }

            string reason;
            bool succeeded;
            switch (_world.ActiveMode)
            {
                case PlacementMode.Demolish:
                    succeeded = _world.TryDemolish(view.StructureId, out reason);
                    break;
                case PlacementMode.Repair:
                    succeeded = _world.TryRepair(view.StructureId, out reason);
                    break;
                default:
                    succeeded = _world.TryInteract(view.StructureId, out reason);
                    break;
            }

            if (!succeeded && !string.IsNullOrEmpty(reason))
            {
                _world.Hud.ShowNotice(reason, new Color(1f, 0.42f, 0.18f), 2.3f);
            }
        }
    }
}
