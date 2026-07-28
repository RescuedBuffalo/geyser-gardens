using System;
using System.Collections;
using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Presentation;
using GeyserGardens.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GeyserGardens.Tests
{
    public sealed class BisonBasinPlayModeTests
    {
        [UnitySetUp]
        public IEnumerator PreserveLegacyCampaignTestEntryPoint()
        {
            yield return null;
            ParkWorld world = FindActiveWorld();
            world?.Simulation.CompleteFirstMeadowForTests();
        }

        private static ParkWorld FindActiveWorld()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            ParkWorld[] worlds =
                Object.FindObjectsByType<ParkWorld>(FindObjectsSortMode.None);
            for (int i = 0; i < worlds.Length; i++)
            {
                if (worlds[i] != null &&
                    worlds[i].gameObject.scene == activeScene)
                {
                    return worlds[i];
                }
            }

            return Object.FindAnyObjectByType<ParkWorld>();
        }

        [UnityTest]
        public IEnumerator BootstrapAndCoreInteractionPath_CreatePlayableWorld()
        {
            yield return null;

            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            Assert.That(world.Simulation, Is.Not.Null);
            Assert.That(world.Art, Is.Not.Null);
            Assert.That(world.Hud, Is.Not.Null);
            Assert.That(world.GameCamera, Is.Not.Null);
            Assert.That(world.GameCamera.orthographic, Is.True);
            world.TogglePause();
            Button rangerButton = FindHudButton(world, "RangerStation Button");
            Assert.That(rangerButton, Is.Not.Null);
            Assert.That(rangerButton.interactable, Is.False);

            GridCoord[] cells =
            {
                new GridCoord(5, 3),
                new GridCoord(1, 0),
                new GridCoord(2, 0),
                new GridCoord(2, 1),
                new GridCoord(2, -1),
                new GridCoord(3, 0),
                new GridCoord(2, 2),
                new GridCoord(5, -7),
                new GridCoord(0, -7),
                new GridCoord(2, -2)
            };
            BuildKind[] kinds =
            {
                BuildKind.ViewingPlatform,
                BuildKind.Pipe,
                BuildKind.Pipe,
                BuildKind.Pipe,
                BuildKind.Pipe,
                BuildKind.ManualVent,
                BuildKind.PowerHub,
                BuildKind.Beacon,
                BuildKind.Beacon,
                BuildKind.BisonWhistle
            };

            for (int i = 0; i < kinds.Length; i++)
            {
                Assert.That(
                    world.TryPlace(kinds[i], cells[i], 0, out string reason),
                    Is.True,
                    $"{kinds[i]} at {cells[i]}: {reason}");
            }

            StructureState vent = world.Simulation.Network.FindAt(new GridCoord(3, 0));
            StructureState whistle =
                world.Simulation.Network.FindAt(new GridCoord(2, -2));
            Assert.That(world.TryInteract(vent.Id, out string ventReason), Is.True, ventReason);
            Assert.That(
                world.TryInteract(whistle.Id, out string whistleReason),
                Is.True,
                whistleReason);

            yield return null;

            Assert.That(world.Simulation.ObjectiveIndex, Is.EqualTo(7));
            Assert.That(world.Simulation.ManualVents, Is.EqualTo(1));
            Assert.That(world.Simulation.Network.HasActiveConnectedWhistle(), Is.True);
            Assert.That(
                Object.FindObjectsByType<StructureView>(FindObjectsSortMode.None).Length,
                Is.EqualTo(kinds.Length));

            world.Simulation.Network.SetPressureForTests(20f);
            world.Simulation.Tick(
                ParkTuning.PerfectViewDwell + 0.1f,
                2,
                true);
            world.Simulation.Tick(
                ParkTuning.PerfectViewCooldown + 0.1f,
                0,
                false);
            world.Simulation.Network.SetPressureForTests(20f);
            world.Simulation.Tick(
                ParkTuning.PerfectViewDwell + 0.1f,
                2,
                true);
            yield return new WaitForSecondsRealtime(0.3f);

            Assert.That(world.Simulation.PerfectViews, Is.EqualTo(2));
            rangerButton = FindHudButton(world, "RangerStation Button");
            Assert.That(rangerButton, Is.Not.Null);
            Assert.That(
                rangerButton.interactable,
                Is.True,
                $"views={world.Simulation.PerfectViews}, " +
                $"cash={world.Simulation.Cash}, " +
                $"label={rangerButton.GetComponentInChildren<Text>().text}");
            Assert.That(
                world.TryPlace(
                    BuildKind.RangerStation,
                    new GridCoord(5, 5),
                    0,
                    out string rangerReason),
                Is.True,
                rangerReason);

            StructureState ranger =
                world.Simulation.Network.FindAt(new GridCoord(5, 5));
            world.Simulation.Network.SetPressureForTests(
                ParkTuning.RangerAutoVentThreshold);
            world.Simulation.Tick(ParkTuning.SimulationStep, 0, false);

            yield return null;

            StructureView rangerView = null;
            StructureView[] structureViews =
                Object.FindObjectsByType<StructureView>(FindObjectsSortMode.None);
            for (int i = 0; i < structureViews.Length; i++)
            {
                if (structureViews[i].StructureId == ranger.Id)
                {
                    rangerView = structureViews[i];
                    break;
                }
            }

            Assert.That(ranger.Active, Is.True);
            Assert.That(world.Simulation.AutomatedVents, Is.EqualTo(1));
            Assert.That(world.Simulation.Network.Pressure, Is.LessThan(50f));
            Assert.That(vent.CooldownRemaining, Is.GreaterThan(0f));
            Assert.That(rangerView, Is.Not.Null);
            Assert.That(
                rangerView.transform.Find("Emergency Radar"),
                Is.Not.Null);
            Light statusLight =
                rangerView.GetComponentInChildren<Light>(includeInactive: true);
            Assert.That(statusLight, Is.Not.Null);
            Assert.That(statusLight.enabled, Is.True);
            Assert.That(structureViews.Length, Is.EqualTo(kinds.Length + 1));
        }

        [UnityTest]
        public IEnumerator RestartScenario_RecreatesCleanSimulation()
        {
            yield return null;

            ParkWorld original = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(original, Is.Not.Null);
            original.TryPlace(
                BuildKind.Pipe,
                new GridCoord(1, 0),
                0,
                out _);
            Assert.That(original.Simulation.Network.Structures.Count, Is.GreaterThan(0));

            original.RestartScenario();
            ParkWorld restarted = null;
            float restartDeadline = Time.realtimeSinceStartup + 3f;
            while (Time.realtimeSinceStartup < restartDeadline)
            {
                yield return null;
                restarted = Object.FindAnyObjectByType<ParkWorld>();
                if (restarted != null &&
                    restarted != original &&
                    restarted.Simulation != null)
                {
                    break;
                }
            }

            Assert.That(restarted, Is.Not.Null);
            Assert.That(restarted, Is.Not.SameAs(original));
            Assert.That(restarted.Simulation.Network.Structures.Count, Is.EqualTo(0));
            Assert.That(restarted.Simulation.Cash, Is.EqualTo(ParkTuning.StartingCash));
            Assert.That(restarted.Simulation.ObjectiveIndex, Is.EqualTo(0));
            Assert.That(restarted.Simulation.FirstMeadow.IsActive, Is.True);
        }

        [UnityTest]
        public IEnumerator FirstMeadowAuthoredArt_TracksRestorationStates()
        {
            yield return null;

            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            FirstMeadowView view =
                Object.FindAnyObjectByType<FirstMeadowView>();
            Assert.That(world, Is.Not.Null);
            Assert.That(view, Is.Not.Null);
            Assert.That(
                FindDescendant(view.transform, "Authored First Meadow Art"),
                Is.Not.Null,
                "The Resources-backed art set should replace the fallback when present.");

            view.Refresh(
                new FirstMeadowSnapshot(
                    true,
                    false,
                    FirstMeadowProjectKind.WakeTheSpring,
                    0.35f,
                    0f,
                    0f,
                    0f,
                    1f),
                0f);
            Assert.That(
                FindDescendant(
                    view.transform,
                    "Authored Spring - Recovering").gameObject.activeSelf,
                Is.True);
            Assert.That(
                FindDescendant(
                    view.transform,
                    "Authored Spring - Dry").gameObject.activeSelf,
                Is.False);

            view.Refresh(
                new FirstMeadowSnapshot(
                    true,
                    false,
                    FirstMeadowProjectKind.RaiseAWindbreak,
                    1f,
                    0.9f,
                    0.9f,
                    0f,
                    1f),
                1f);
            Assert.That(
                FindDescendant(
                    view.transform,
                    "Authored Spring - Restored").gameObject.activeSelf,
                Is.True);
            Assert.That(
                FindDescendant(
                    view.transform,
                    "Healthy Forage 1").gameObject.activeSelf,
                Is.True);
            Assert.That(
                FindDescendant(
                    view.transform,
                    "Authored Restored Windbreak Pine 1").gameObject.activeSelf,
                Is.True);
            Assert.That(
                FindDescendant(
                    view.transform,
                    "Authored Shelter Log 1").gameObject.activeSelf,
                Is.True);

            view.Refresh(world.Simulation.FirstMeadow, Time.unscaledTime);
        }

        [UnityTest]
        public IEnumerator ExpandedCampaignSurface_RendersFacilitiesWildlifeAndJournal()
        {
            yield return null;

            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.TogglePause();

            ParkSaveData funded = world.Simulation.CaptureSave();
            funded.Structures.Clear();
            funded.Cash = 5000;
            funded.Scrap = 50;
            funded.Conservation = 50;
            funded.Prestige = 150;
            funded.PerfectViews = 3;
            funded.FoxViews = 1;
            funded.ElkViews = 1;
            funded.BasinCertified = true;
            funded.ObjectiveIndex = 10;
            funded.ResearchFlags = (int)(
                ResearchUpgrade.FoxCalibration |
                ResearchUpgrade.HabitatScience |
                ResearchUpgrade.ReinforcedHubs |
                ResearchUpgrade.RangerDispatch |
                ResearchUpgrade.FieldOptics);
            funded.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Active = false,
                Phase = (int)FirstReopeningPhase.Complete,
                SurgesResolved = ParkTuning.FirstReopeningSurgeCount
            };
            funded.LivingGeothermal = new LivingGeothermalSaveState();
            funded.ControlledPublicAccess =
                new ControlledPublicAccessSaveState();
            funded.Rewilding = new RewildingSaveState();
            for (int i = 0; i < funded.Parcels.Count; i++)
            {
                funded.Parcels[i].AccessPolicy =
                    (int)ParcelAccessPolicy.Open;
                funded.Parcels[i].Stability = 100f;
                funded.Parcels[i].Habitat = 100f;
                funded.Parcels[i].Disturbance = 0f;
            }

            funded.Pressure = 60f;
            world.Simulation.Restore(funded);

            BuildKind[] kinds =
            {
                BuildKind.PowerHub,
                BuildKind.PowerHub,
                BuildKind.FoxFlute,
                BuildKind.BloomVent,
                BuildKind.SiphonTank,
                BuildKind.ApexReservoir,
                BuildKind.VisitorCenter,
                BuildKind.RestShelter
            };
            GridCoord[] cells =
            {
                new GridCoord(1, 0),
                new GridCoord(1, 1),
                new GridCoord(2, 0),
                new GridCoord(3, 0),
                new GridCoord(4, 0),
                new GridCoord(5, 0),
                new GridCoord(8, 5),
                new GridCoord(6, 6)
            };

            for (int i = 0; i < kinds.Length; i++)
            {
                Assert.That(
                    world.TryPlace(kinds[i], cells[i], 0, out string reason),
                    Is.True,
                    $"{kinds[i]} at {cells[i]}: {reason}");
            }

            yield return null;
            yield return null;

            StructureView[] views =
                Object.FindObjectsByType<StructureView>(FindObjectsSortMode.None);
            Assert.That(views.Length, Is.EqualTo(kinds.Length));
            for (int i = 0; i < kinds.Length; i++)
            {
                bool found = false;
                for (int viewIndex = 0; viewIndex < views.Length; viewIndex++)
                {
                    if (views[viewIndex].Kind == kinds[i])
                    {
                        found = true;
                        break;
                    }
                }

                Assert.That(found, Is.True, $"Missing view for {kinds[i]}");
                Assert.That(
                    FindHudButton(world, $"{kinds[i]} Button"),
                    Is.Not.Null,
                    $"Missing build button for {kinds[i]}");
            }

            WildlifeAgent[] wildlife =
                Object.FindObjectsByType<WildlifeAgent>(FindObjectsSortMode.None);
            Assert.That(wildlife.Length, Is.EqualTo(2));
            Assert.That(world.Simulation.PowerCapacity, Is.EqualTo(12));
            Assert.That(world.Simulation.IsBlackout, Is.False);
            Assert.That(world.Simulation.VisitorCapacity, Is.EqualTo(16));
            Assert.That(
                Object.FindObjectsByType<TouristAgent>(FindObjectsSortMode.None).Length,
                Is.EqualTo(16));

            world.Hud.ToggleJournal();
            yield return null;
            Transform journal = world.Hud.transform.Find(
                "Bison Basin HUD/Field Journal");
            Assert.That(journal, Is.Not.Null);
            Assert.That(journal.gameObject.activeSelf, Is.True);
            Assert.That(
                FindHudButton(world, "HabitatScience Research Button"),
                Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator FreshCampaign_ShowsGuideCoachFocusAndLockedTooltips()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            ParkWorld previousWorld = world;
            world.RestartScenario();
            float restartDeadline = Time.realtimeSinceStartup + 3f;
            do
            {
                yield return null;
                world = Object.FindAnyObjectByType<ParkWorld>();
            }
            while (Time.realtimeSinceStartup < restartDeadline &&
                   (world == null ||
                    world == previousWorld ||
                    world.Simulation == null));
            Assert.That(world, Is.Not.Null);
            Assert.That(world, Is.Not.SameAs(previousWorld));

            Assert.That(world.Hud.IsHelpVisible, Is.False);
            Assert.That(world.IsPaused, Is.False);
            world.Hud.ToggleHelp();
            yield return null;
            Assert.That(world.Hud.IsHelpVisible, Is.True);
            Assert.That(world.IsPaused, Is.True);
            Transform guide = world.Hud.transform.Find(
                "Bison Basin HUD/How To Play");
            Assert.That(guide, Is.Not.Null);
            Assert.That(guide.gameObject.activeSelf, Is.True);

            RectTransform guideCard =
                guide.Find("Field Guide Card") as RectTransform;
            Assert.That(guideCard, Is.Not.Null);
            Assert.That(guideCard.sizeDelta.x, Is.LessThanOrEqualTo(720f));
            Assert.That(guideCard.sizeDelta.y, Is.LessThanOrEqualTo(500f));
            Transform startPage = guideCard.Find("Start Here Page");
            Assert.That(startPage, Is.Not.Null);
            Assert.That(startPage.gameObject.activeSelf, Is.True);
            Assert.That(guideCard.Find("Core Loop Guide"), Is.Null);
            string startupCopy = string.Empty;
            Text[] startupTexts =
                startPage.GetComponentsInChildren<Text>(includeInactive: true);
            for (int i = 0; i < startupTexts.Length; i++)
            {
                startupCopy += startupTexts[i].text;
            }

            Assert.That(startupCopy, Does.Not.Contain("Prismatic Apex"));
            Assert.That(startupCopy, Does.Not.Contain("Elk"));
            Assert.That(startupCopy, Does.Contain("READ THE LAND"));

            Button pressureConcept =
                FindHudButton(world, "Start Pressure Concept");
            Assert.That(pressureConcept, Is.Not.Null);
            Assert.That(
                pressureConcept.GetComponent<UiTooltipTrigger>(),
                Is.Not.Null);
            pressureConcept.onClick.Invoke();
            Transform termsPage = guideCard.Find("Terms Page");
            Assert.That(termsPage.gameObject.activeSelf, Is.True);
            Text conceptDetail =
                FindHudText(world, "Concept Detail Copy");
            Assert.That(conceptDetail.text, Does.Contain("95%"));

            world.Hud.ToggleHelp();
            Assert.That(world.Hud.IsHelpVisible, Is.False);
            Assert.That(world.IsPaused, Is.False);

            Text coachCopy = FindHudText(world, "Objective Hint");
            Assert.That(coachCopy, Is.Not.Null);
            Assert.That(coachCopy.text, Does.Contain("WHY"));
            Assert.That(coachCopy.text, Does.Contain("DO THIS"));

            Button focus = FindHudButton(world, "Tutorial Focus Button");
            Assert.That(focus, Is.Not.Null);
            focus.onClick.Invoke();
            Assert.That(world.ActiveMode, Is.EqualTo(PlacementMode.None));
            Assert.That(world.Simulation.FirstMeadow.IsActive, Is.True);
            Assert.That(world.Simulation.VisitorCapacity, Is.Zero);
            Assert.That(
                world.Simulation.CurrentCoachTutorial.ActionKind,
                Is.EqualTo(TutorialActionKind.FocusFirstMeadow));

            Button apex = FindHudButton(world, "ApexReservoir Button");
            Assert.That(apex, Is.Not.Null);
            Assert.That(apex.interactable, Is.False);
            Assert.That(
                apex.GetComponent<Image>().raycastTarget,
                Is.True);
            UiTooltipTrigger trigger = apex.GetComponent<UiTooltipTrigger>();
            Assert.That(trigger, Is.Not.Null);
            trigger.OnPointerEnter(
                new PointerEventData(EventSystem.current)
                {
                    position = new Vector2(250f, 250f)
                });
            yield return null;

            Assert.That(world.Hud.IsTooltipVisible, Is.True);
            Assert.That(world.Hud.TooltipContent, Does.Contain("Prismatic Apex"));
            Assert.That(world.Hud.TooltipContent, Does.Contain("LOCKED"));
            RectTransform canvas =
                world.Hud.transform.Find("Bison Basin HUD") as RectTransform;
            RectTransform tooltip =
                canvas.Find("UI Tooltip") as RectTransform;
            Assert.That(tooltip, Is.Not.Null);
            Assert.That(tooltip.sizeDelta.x, Is.EqualTo(336f).Within(0.5f));
            Assert.That(tooltip.sizeDelta.y, Is.InRange(64f, 228f));
            Assert.That(tooltip.GetComponent<Canvas>(), Is.Null);
            Assert.That(tooltip.GetComponent<Image>().type, Is.EqualTo(Image.Type.Sliced));
            Assert.That(tooltip.GetComponent<Outline>(), Is.Not.Null);
            Assert.That(tooltip.GetComponent<Shadow>(), Is.Not.Null);
            Text tooltipText =
                tooltip.Find("Tooltip Content").GetComponent<Text>();
            Assert.That(tooltipText.fontSize, Is.EqualTo(14));
            Assert.That(
                tooltipText.preferredHeight,
                Is.LessThanOrEqualTo(
                    tooltipText.rectTransform.rect.height + 0.5f));

            trigger.OnPointerMove(
                new PointerEventData(EventSystem.current)
                {
                    position = new Vector2(Screen.width - 1f, 1f)
                });
            yield return null;
            Bounds tooltipBounds =
                RectTransformUtility.CalculateRelativeRectTransformBounds(
                    canvas,
                    tooltip);
            Assert.That(
                tooltipBounds.min.x,
                Is.GreaterThanOrEqualTo(canvas.rect.xMin + 11.5f));
            Assert.That(
                tooltipBounds.max.x,
                Is.LessThanOrEqualTo(canvas.rect.xMax - 11.5f));
            Assert.That(
                tooltipBounds.min.y,
                Is.GreaterThanOrEqualTo(canvas.rect.yMin + 11.5f));
            Assert.That(
                tooltipBounds.max.y,
                Is.LessThanOrEqualTo(canvas.rect.yMax - 11.5f));

            trigger.OnPointerExit(new PointerEventData(EventSystem.current));
            Assert.That(world.Hud.IsTooltipVisible, Is.False);

            UiTooltipTrigger guideTrigger =
                FindHudButton(world, "Guide Navigation Button")
                    .GetComponent<UiTooltipTrigger>();
            guideTrigger.OnPointerEnter(
                new PointerEventData(EventSystem.current)
                {
                    position = new Vector2(120f, 320f)
                });
            yield return null;
            Assert.That(tooltip.sizeDelta.y, Is.LessThan(110f));
            guideTrigger.OnPointerExit(
                new PointerEventData(EventSystem.current));
        }

        [UnityTest]
        public IEnumerator QuietViewing_MetersAndImmediatelyTrimsPlatformGroup()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            ParkWorld previousWorld = world;
            world.RestartScenario();
            float restartDeadline = Time.realtimeSinceStartup + 3f;
            do
            {
                yield return null;
                world = Object.FindAnyObjectByType<ParkWorld>();
            }
            while (Time.realtimeSinceStartup < restartDeadline &&
                   (world == null ||
                    world == previousWorld ||
                    world.Simulation == null));
            Assert.That(world, Is.Not.Null);
            Assert.That(world, Is.Not.SameAs(previousWorld));
            world.Simulation.CompleteFirstMeadowForTests();
            float visitorDeadline = Time.realtimeSinceStartup + 2f;
            while (Time.realtimeSinceStartup < visitorDeadline &&
                   Object.FindObjectsByType<TouristAgent>(
                       FindObjectsSortMode.None).Length <
                   ParkTuning.OpenPlatformVisitorLimit)
            {
                yield return null;
            }

            world.Hud.CloseModals();

            Assert.That(
                world.TryPlace(
                    BuildKind.ViewingPlatform,
                    new GridCoord(5, 3),
                    0,
                    out string platformReason),
                Is.True,
                platformReason);
            Assert.That(
                world.TryPlace(
                    BuildKind.Beacon,
                    new GridCoord(5, -7),
                    0,
                    out string firstBeaconReason),
                Is.True,
                firstBeaconReason);
            Assert.That(
                world.TryPlace(
                    BuildKind.Beacon,
                    new GridCoord(3, 1),
                    0,
                    out string secondBeaconReason),
                Is.True,
                secondBeaconReason);

            world.TogglePause();
            TouristAgent[] tourists =
                Object.FindObjectsByType<TouristAgent>(FindObjectsSortMode.None);
            Assert.That(tourists.Length, Is.GreaterThanOrEqualTo(
                ParkTuning.OpenPlatformVisitorLimit));
            Vector3 platformPosition = world.GridToWorld(new GridCoord(5, 3));
            Vector3[] waypoints =
            {
                world.GridToWorld(new GridCoord(5, -7)),
                world.GridToWorld(new GridCoord(3, 1))
            };
            for (int i = 0; i < ParkTuning.OpenPlatformVisitorLimit; i++)
            {
                tourists[i].Tick(
                    10f,
                    true,
                    platformPosition,
                    false,
                    waypoints,
                    false);
                tourists[i].Tick(
                    0.1f,
                    true,
                    platformPosition,
                    true,
                    waypoints,
                    false);
            }

            Assert.That(
                world.VisitorsCommittedToPlatform,
                Is.EqualTo(ParkTuning.OpenPlatformVisitorLimit));
            Assert.That(
                world.CalmVisitorsAtPlatform,
                Is.LessThanOrEqualTo(ParkTuning.OpenPlatformVisitorLimit));

            StructureState platform =
                world.Simulation.Network.FindAt(new GridCoord(5, 3));
            Assert.That(
                world.TryInteract(platform.Id, out string quietReason),
                Is.True,
                quietReason);
            yield return null;

            Assert.That(world.Simulation.IsQuietViewing, Is.True);
            Assert.That(
                world.VisitorsCommittedToPlatform,
                Is.LessThanOrEqualTo(ParkTuning.QuietPlatformVisitorLimit));

            world.SetSimulationSpeed(4f);
            float observationEnds = Time.realtimeSinceStartup + 1.5f;
            while (Time.realtimeSinceStartup < observationEnds)
            {
                Assert.That(
                    world.VisitorsCommittedToPlatform,
                    Is.LessThanOrEqualTo(ParkTuning.QuietPlatformVisitorLimit));
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator FirstReopening_BoardCommandsAndClosedParcelGateArePlayable()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            ParkWorld previousWorld = world;
            world.RestartScenario();
            float restartDeadline = Time.realtimeSinceStartup + 3f;
            do
            {
                yield return null;
                world = Object.FindAnyObjectByType<ParkWorld>();
            }
            while (Time.realtimeSinceStartup < restartDeadline &&
                   (world == null ||
                    world == previousWorld ||
                    world.Simulation == null));
            Assert.That(world, Is.Not.Null);
            Assert.That(world, Is.Not.SameAs(previousWorld));
            world.Simulation.CompleteFirstMeadowForTests();
            world.Hud.CloseModals();
            world.TogglePause();

            ParkSaveData reopeningState = world.Simulation.CaptureSave();
            reopeningState.BasinCertified = true;
            reopeningState.ObjectiveIndex = 10;
            reopeningState.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Active = true,
                Phase = (int)FirstReopeningPhase.Commitment,
                NextIncomeTick = 40
            };
            for (int i = 0; i < reopeningState.Parcels.Count; i++)
            {
                ParcelSaveState parcel = reopeningState.Parcels[i];
                if (parcel.ParcelId == ParkContentIds.VisitorRidgeParcel ||
                    parcel.ParcelId == ParkContentIds.QuietMeadowParcel)
                {
                    parcel.AccessPolicy = (int)ParcelAccessPolicy.Closed;
                }
            }

            world.Simulation.Restore(reopeningState);
            Assert.That(
                world.TryPlace(
                    BuildKind.ViewingPlatform,
                    new GridCoord(5, 3),
                    0,
                    out string platformReason),
                Is.True,
                platformReason);
            Assert.That(world.TryGetPlatformPosition(out _), Is.False);

            world.Hud.ToggleStewardshipBoard();
            yield return null;
            Transform board = world.Hud.transform.Find(
                "Bison Basin HUD/Stewardship Board");
            Assert.That(board, Is.Not.Null);
            Assert.That(board.gameObject.activeSelf, Is.True);
            Text boardState = FindHudText(world, "Reopening State");
            Assert.That(boardState, Is.Not.Null);
            Assert.That(boardState.text, Does.Contain("RESTORING FIRST"));

            Button commit = FindHudButton(world, "Quiet Meadow Commitment");
            Assert.That(commit, Is.Not.Null);
            Assert.That(commit.interactable, Is.True);
            commit.onClick.Invoke();
            yield return null;

            Assert.That(
                world.Simulation.FirstReopening.CommittedParcelId,
                Is.EqualTo(ParkContentIds.QuietMeadowParcel));
            Assert.That(
                world.Simulation.Map.GetSnapshot(
                    ParkContentIds.QuietMeadowParcel).AccessPolicy,
                Is.EqualTo(ParcelAccessPolicy.Restricted));
            Assert.That(world.TryGetPlatformPosition(out _), Is.True);

            Button crew = FindHudButton(
                world,
                "RestoreHabitat Crew Task");
            Assert.That(crew, Is.Not.Null);
            Assert.That(crew.interactable, Is.True);
            crew.onClick.Invoke();
            Assert.That(
                world.Simulation.FirstReopening.CrewTask,
                Is.EqualTo(FieldCrewTaskKind.RestoreHabitat));

            Button route = FindHudButton(
                world,
                "ShieldQuietMeadow Surge Route");
            Assert.That(route, Is.Not.Null);
            Assert.That(route.interactable, Is.True);
            route.onClick.Invoke();
            Assert.That(
                world.Simulation.FirstReopening.Route,
                Is.EqualTo(SurgeRoute.ShieldQuietMeadow));

            yield return null;
            RestorationParcelView[] parcelViews =
                Object.FindObjectsByType<RestorationParcelView>(
                    FindObjectsSortMode.None);
            Assert.That(parcelViews.Length, Is.EqualTo(2));
            Assert.That(
                FindHudText(world, "Quiet Meadow Status").text,
                Does.Contain("Visitors: Guided Visits"));
        }

        [UnityTest]
        public IEnumerator V3PriorityRail_ActiveSurgeOverridesLowPressure()
        {
            yield return null;
            ParkWorld world = FindActiveWorld();
            Assert.That(world, Is.Not.Null);
            world.Simulation.CompleteFirstMeadowForTests();
            world.Hud.CloseModals();
            world.SetPaused(true, announce: false);

            ParkSaveData surgeState = world.Simulation.CaptureSave();
            surgeState.BasinCertified = true;
            surgeState.ObjectiveIndex = 10;
            surgeState.Pressure = 35f;
            surgeState.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Active = true,
                Phase = (int)FirstReopeningPhase.SurgeOne,
                CommittedParcelId = ParkContentIds.QuietMeadowParcel,
                PhaseEndsAtTick = surgeState.SimulationTick + 100,
                SurgeRoute = (int)SurgeRoute.Grid,
                NextIncomeTick = surgeState.SimulationTick + 40
            };
            for (int i = 0; i < surgeState.Parcels.Count; i++)
            {
                ParcelSaveState parcel = surgeState.Parcels[i];
                if (parcel.ParcelId == ParkContentIds.QuietMeadowParcel)
                {
                    parcel.AccessPolicy =
                        (int)ParcelAccessPolicy.Restricted;
                }
            }

            world.Simulation.Restore(surgeState);
            world.Hud.CloseModals();
            world.SetPaused(true, announce: false);
            Assert.That(
                world.Simulation.FirstReopening.IsSurgeActive,
                Is.True,
                "The restored simulation should enter the authored surge immediately.");
            yield return new WaitForSecondsRealtime(0.15f);

            Assert.That(world.Simulation.FirstReopening.IsSurgeActive, Is.True);
            Assert.That(
                world.Simulation.Network.Pressure,
                Is.LessThan(55f),
                "The priority assertion must prove surge severity independent of pressure.");
            Assert.That(
                FindHudText(world, "Priority Severity").text,
                Does.Contain("CRITICAL"));
        }

        [UnityTest]
        public IEnumerator V3FirstSlice_ObserveShellAndBuildDrawerUseApprovedContract()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();

            Transform canvas = world.Hud.transform.Find("Bison Basin HUD");
            Assert.That(canvas, Is.Not.Null);
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            Assert.That(scaler, Is.Not.Null);
            Assert.That(
                scaler.uiScaleMode,
                Is.EqualTo(CanvasScaler.ScaleMode.ScaleWithScreenSize));
            Assert.That(
                scaler.referenceResolution,
                Is.EqualTo(new Vector2(1440f, 810f)));
            Assert.That(scaler.matchWidthOrHeight, Is.EqualTo(1f));

            RectTransform topStatus =
                canvas.Find("Top Status Bar") as RectTransform;
            RectTransform leftNavigation =
                canvas.Find("Left Navigation") as RectTransform;
            Assert.That(topStatus, Is.Not.Null);
            Assert.That(topStatus.sizeDelta.y, Is.EqualTo(56f));
            Assert.That(leftNavigation, Is.Not.Null);
            Assert.That(
                leftNavigation.GetComponent<Image>().color.a,
                Is.EqualTo(0f));
            Assert.That(canvas.Find("Priority Rail"), Is.Not.Null);
            RectTransform contextStrip =
                canvas.Find("Tool Help") as RectTransform;
            Assert.That(contextStrip, Is.Not.Null);
            Assert.That(contextStrip.anchorMin.x, Is.EqualTo(0f));
            Assert.That(contextStrip.anchorMax.x, Is.EqualTo(1f));
            Assert.That(contextStrip.sizeDelta.y, Is.EqualTo(48f));
            Assert.That(
                contextStrip.Find("Context Mode Chip/Context Label"),
                Is.Not.Null);
            Assert.That(world.Hud.IsBuildDrawerVisible, Is.False);
            Assert.That(world.Hud.IsSystemMenuVisible, Is.False);

            Text pressure = FindHudText(world, "Pressure Label");
            Text power = FindHudText(world, "Power Status");
            Assert.That(pressure, Is.Not.Null);
            Assert.That(power, Is.Not.Null);
            Assert.That(
                pressure.text,
                Does.Contain($"{world.Simulation.Network.Pressure:0}%"));
            Assert.That(
                power.text,
                Does.Contain(
                    $"{world.Simulation.PowerDemand}/{world.Simulation.PowerCapacity}"));

            world.Hud.ToggleBuildDrawer();
            Assert.That(world.Hud.IsBuildDrawerVisible, Is.True);
            Transform drawer = canvas.Find("Build Palette");
            Assert.That(drawer, Is.Not.Null);
            Assert.That(drawer.gameObject.activeSelf, Is.True);
            Assert.That(drawer.GetComponent<Image>().type, Is.EqualTo(Image.Type.Sliced));
            Assert.That(drawer.GetComponent<Outline>(), Is.Not.Null);
            Assert.That(leftNavigation.gameObject.activeSelf, Is.False);
            Assert.That(drawer.Find("Build Category Tab 0"), Is.Not.Null);
            Assert.That(drawer.Find("Build Category Tab 1"), Is.Not.Null);
            Assert.That(
                drawer.Find("Build Category 0").gameObject.activeSelf,
                Is.True);
            Assert.That(
                drawer.Find("Build Category 1").gameObject.activeSelf,
                Is.False);
            Assert.That(
                FindHudText(world, "Pipe Purpose").text,
                Does.Contain("living steam"));
            RectTransform priorityRail =
                canvas.Find("Priority Rail") as RectTransform;
            Assert.That(priorityRail, Is.Not.Null);
            Assert.That(priorityRail.sizeDelta.y, Is.EqualTo(116f));
            Assert.That(
                priorityRail.Find("Objective Panel").gameObject.activeSelf,
                Is.False);

            Button trailCategory =
                FindHudButton(world, "Build Category Tab 1");
            Assert.That(trailCategory, Is.Not.Null);
            trailCategory.onClick.Invoke();
            Assert.That(
                drawer.Find("Build Category 0").gameObject.activeSelf,
                Is.False);
            Assert.That(
                drawer.Find("Build Category 1").gameObject.activeSelf,
                Is.True);
            Button platform = FindHudButton(world, "ViewingPlatform Button");
            Assert.That(platform, Is.Not.Null);
            Assert.That(platform.interactable, Is.True);
            Assert.That(
                FindHudText(world, "ViewingPlatform Purpose").text,
                Does.Contain("respectful window"));
            platform.onClick.Invoke();
            Assert.That(world.ActiveMode, Is.EqualTo(PlacementMode.Build));
            Assert.That(world.ActiveBuildKind, Is.EqualTo(BuildKind.ViewingPlatform));

            world.Hud.HandleEscape();
            Assert.That(world.ActiveMode, Is.EqualTo(PlacementMode.None));
            Assert.That(world.Hud.IsBuildDrawerVisible, Is.True);
            world.Hud.HandleEscape();
            Assert.That(world.Hud.IsBuildDrawerVisible, Is.False);
            Assert.That(priorityRail.sizeDelta.y, Is.EqualTo(648f));
            Assert.That(leftNavigation.gameObject.activeSelf, Is.True);
            Assert.That(
                priorityRail.Find("Objective Panel").gameObject.activeSelf,
                Is.True);
        }

        [UnityTest]
        public IEnumerator ContinuousYellowstoneMap_ReplacesRegionalIslands()
        {
            yield return null;

            YellowstoneOverworldView view =
                Object.FindAnyObjectByType<YellowstoneOverworldView>();
            Assert.That(view, Is.Not.Null);
            Transform field = FindDescendant(
                view.transform,
                "Yellowstone Continuous Tile Field");
            Transform borders = FindDescendant(
                view.transform,
                "Yellowstone Light Tile Borders");
            Assert.That(field, Is.Not.Null);
            Assert.That(borders, Is.Not.Null);

            Mesh mesh = field.GetComponent<MeshFilter>().sharedMesh;
            Assert.That(mesh, Is.Not.Null);
            Assert.That(mesh.subMeshCount, Is.EqualTo(6));
            Assert.That(mesh.vertexCount, Is.GreaterThan(3000));
            Mesh boundaryMesh =
                borders.GetComponent<MeshFilter>().sharedMesh;
            Assert.That(boundaryMesh, Is.Not.Null);
            Assert.That(boundaryMesh.subMeshCount, Is.EqualTo(3));
            Assert.That(
                boundaryMesh.GetIndexCount(2),
                Is.GreaterThan(0),
                "Water should have a continuous shoreline submesh.");
            Assert.That(
                FindDescendant(view.transform, "First Meadow District Ring"),
                Is.Null);
            Assert.That(
                FindDescendant(view.transform, "Region - Hayden Valley"),
                Is.Null);
        }

        [UnityTest]
        public IEnumerator MapModes_HideBuriedSteamlinesAndExposePollution()
        {
            yield return null;

            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            YellowstoneOverworldView overworld =
                Object.FindAnyObjectByType<YellowstoneOverworldView>();
            Assert.That(world, Is.Not.Null);
            Assert.That(overworld, Is.Not.Null);
            Assert.That(world.MapMode, Is.EqualTo(ParkMapMode.Normal));
            Assert.That(
                world.TryPlace(
                    BuildKind.Pipe,
                    new GridCoord(1, 0),
                    0,
                    out string reason),
                Is.True,
                reason);
            world.CancelTool();
            yield return null;

            StructureView pipe =
                Object.FindAnyObjectByType<StructureView>();
            Assert.That(pipe, Is.Not.Null);
            Assert.That(pipe.Kind, Is.EqualTo(BuildKind.Pipe));
            Assert.That(
                HasEnabledRenderer(pipe.transform),
                Is.False);

            world.CycleMapMode();
            yield return null;
            Assert.That(world.MapMode, Is.EqualTo(ParkMapMode.Steamlines));
            Assert.That(
                HasEnabledRenderer(pipe.transform),
                Is.True);

            world.CycleMapMode();
            yield return null;
            Assert.That(world.MapMode, Is.EqualTo(ParkMapMode.Pollution));
            Assert.That(
                HasEnabledRenderer(pipe.transform),
                Is.False);
            Assert.That(overworld.PollutionOverlay, Is.Not.Null);
            Assert.That(
                overworld.PollutionOverlay
                    .GetComponent<MeshRenderer>().enabled,
                Is.True);
        }

        [UnityTest]
        public IEnumerator MovingWildlife_TravelsSeparatelyFromTileDressing()
        {
            yield return null;

            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            YellowstoneOverworldView view =
                Object.FindAnyObjectByType<YellowstoneOverworldView>();
            Assert.That(world, Is.Not.Null);
            Assert.That(view, Is.Not.Null);
            Assert.That(view.TileDressing, Is.Not.Null);
            Assert.That(view.MovingHerds, Is.Not.Null);
            Assert.That(view.MovingHerds.ActorCount, Is.EqualTo(4));
            Assert.That(
                view.TileDressing.NaturalCandidateCount,
                Is.GreaterThan(100));
            Assert.That(
                view.TileDressing.NaturalDressingCount,
                Is.GreaterThan(0));
            Assert.That(
                view.TileDressing.NaturalDressingCount,
                Is.LessThan(view.TileDressing.NaturalCandidateCount));
            Assert.That(view.TileDressing.BuiltDressingCount, Is.EqualTo(3));
            Assert.That(
                view.TileDressing.CohesiveForestTreeCount,
                Is.GreaterThan(12));
            Assert.That(
                view.TileDressing.CohesiveForestTileCount,
                Is.GreaterThan(1));
            Assert.That(
                view.TileDressing.CohesiveForestBatchCount,
                Is.GreaterThan(0));
            Assert.That(
                FindDescendant(
                    view.TileDressing.transform,
                    "Cohesive Forest Canopy"),
                Is.Not.Null);
            Assert.That(
                view.TileDressing.AuthoredInstanceCount,
                Is.EqualTo(
                    view.TileDressing.NaturalDressingCount +
                    view.TileDressing.BuiltDressingCount));

            YellowstoneMapHerdActor geese =
                view.MovingHerds.Actor(YellowstoneMapHerdKind.CanadaGeese);
            Assert.That(geese, Is.Not.Null);
            Assert.That(geese.VisibleMemberCount, Is.GreaterThanOrEqualTo(7));
            Assert.That(
                geese.transform.IsChildOf(view.TileDressing.transform),
                Is.False);

            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);
            Vector3 startingPosition = geese.transform.position;
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.That(
                Vector3.Distance(startingPosition, geese.transform.position),
                Is.GreaterThan(0.2f));
            Assert.That(geese.IsTravelling, Is.True);

            RepresentativeWildlifeHerd[] localGroups =
                Object.FindObjectsByType<RepresentativeWildlifeHerd>(
                    FindObjectsSortMode.None);
            Assert.That(localGroups.Length, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator NamedCottonwoodHerd_ShowsFamiliesAndConditionOnMap()
        {
            yield return null;

            ParkWorld world = FindActiveWorld();
            YellowstoneOverworldView view =
                Object.FindAnyObjectByType<YellowstoneOverworldView>();
            Assert.That(world, Is.Not.Null);
            Assert.That(view, Is.Not.Null);
            ParkSaveData previous = world.Simulation.CaptureSave();
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);
            yield return new WaitForSecondsRealtime(0.3f);

            YellowstoneMapHerdActor bison =
                view.MovingHerds.Actor(YellowstoneMapHerdKind.Bison);
            Assert.That(bison, Is.Not.Null);
            Assert.That(bison.NamedMemberCount, Is.EqualTo(5));
            Assert.That(
                bison.VisibleMemberCount,
                Is.GreaterThanOrEqualTo(bison.NamedMemberCount));
            Transform juniper =
                bison.NamedMember("cottonwood-juniper");
            Transform pebble =
                bison.NamedMember("cottonwood-pebble");
            Assert.That(juniper, Is.Not.Null);
            Assert.That(pebble, Is.Not.Null);
            Assert.That(
                Vector3.Distance(
                    juniper.localPosition,
                    pebble.localPosition),
                Is.LessThan(3.2f),
                "Pebble should move in Juniper's family pocket.");
            Assert.That(
                pebble.localScale.x,
                Is.LessThan(juniper.localScale.x));

            ParkSaveData ailingState =
                world.Simulation.CaptureSave();
            AnimalLifeSaveState ailingJuniper =
                ailingState.AnimalLives.Animals.Find(
                    animal =>
                        animal.AnimalId == "cottonwood-juniper");
            Assert.That(ailingJuniper, Is.Not.Null);
            ailingJuniper.Health = 40f;
            ailingJuniper.Activity =
                (int)AnimalActivity.SeekingCare;
            ailingJuniper.ActivityUntilTick =
                ailingState.SimulationTick + 100;
            world.Simulation.Restore(ailingState);
            yield return null;

            Assert.That(
                bison.NamedMemberActivity("cottonwood-juniper"),
                Is.EqualTo(AnimalActivity.SeekingCare));
            Transform careMarker =
                FindDescendant(
                    bison.NamedMember("cottonwood-juniper"),
                    "Animal Needs Care");
            Assert.That(careMarker, Is.Not.Null);
            Assert.That(careMarker.gameObject.activeSelf, Is.True);

            world.Simulation.Restore(previous);
            yield return null;
        }

        private static bool HasEnabledRenderer(Transform root)
        {
            Renderer[] renderers =
                root.GetComponentsInChildren<Renderer>(includeInactive: true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].enabled)
                {
                    return true;
                }
            }

            return false;
        }

        [UnityTest]
        public IEnumerator TileDressing_StreamsLocalDetailAndClearsAtlas()
        {
            yield return null;

            ParkWorld world = FindActiveWorld();
            YellowstoneOverworldView view =
                world != null
                    ? world.GetComponentInChildren<YellowstoneOverworldView>()
                    : null;
            IsometricCameraController camera =
                world != null
                    ? world.GameCamera.GetComponent<IsometricCameraController>()
                    : null;
            Assert.That(view, Is.Not.Null);
            Assert.That(camera, Is.Not.Null);
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);
            camera.SetAtlasOpen(false);

            yield return new WaitForSecondsRealtime(0.5f);
            int localNatural = view.TileDressing.NaturalDressingCount;
            int settledRefreshes = view.TileDressing.StreamingRefreshCount;
            Assert.That(localNatural, Is.GreaterThan(0));
            Assert.That(
                localNatural,
                Is.LessThan(view.TileDressing.NaturalCandidateCount));

            yield return new WaitForSecondsRealtime(0.35f);
            Assert.That(
                view.TileDressing.StreamingRefreshCount,
                Is.LessThanOrEqualTo(settledRefreshes + 1));

            camera.SetAtlasOpen(true);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(camera.IsAtlasOpen, Is.True);
            Assert.That(camera.ViewSize, Is.GreaterThanOrEqualTo(110f));
            Assert.That(
                view.TileDressing.NaturalDressingCount,
                Is.Zero);
            Assert.That(
                view.TileDressing.CohesiveForestTreeCount,
                Is.Zero);
            Assert.That(
                view.TileDressing.PooledNaturalCount,
                Is.GreaterThanOrEqualTo(localNatural));
            Assert.That(view.TileDressing.BuiltDressingCount, Is.EqualTo(3));

            camera.SetAtlasOpen(false);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(
                view.TileDressing.NaturalDressingCount,
                Is.GreaterThan(0));
            Assert.That(
                view.TileDressing.CohesiveForestTreeCount,
                Is.GreaterThan(12));
        }

        [UnityTest]
        public IEnumerator V3SystemMenu_PausesAndRestoresPreviousPauseState()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            bool originalPaused = world.IsPaused;
            float originalSpeed = world.SimulationSpeed;
            world.SetSimulationSpeed(4f);

            world.Hud.ToggleSystemMenu();
            Assert.That(world.Hud.IsSystemMenuVisible, Is.True);
            Assert.That(world.Hud.IsModalOpen, Is.True);
            Assert.That(world.Hud.IsWorldInputBlocked, Is.True);
            Assert.That(world.IsPaused, Is.True);
            Transform menu = world.Hud.transform.Find(
                "Bison Basin HUD/System Menu");
            Assert.That(menu, Is.Not.Null);
            Assert.That(menu.gameObject.activeSelf, Is.True);

            Button restart = FindHudButton(world, "Restart");
            Assert.That(restart, Is.Not.Null);
            Assert.That(
                restart.navigation.mode,
                Is.EqualTo(Navigation.Mode.Explicit));
            Assert.That(restart.FindSelectableOnLeft(), Is.SameAs(restart));
            restart.onClick.Invoke();
            Assert.That(world.Hud.IsRestartConfirmationVisible, Is.True);
            Button confirmRestart = FindHudButton(world, "Confirm Restart");
            Assert.That(confirmRestart, Is.Not.Null);
            Assert.That(
                confirmRestart.navigation.mode,
                Is.EqualTo(Navigation.Mode.Explicit));
            Assert.That(
                world.Hud.transform.Find(
                    "Bison Basin HUD/System Menu/Restart Confirmation"),
                Is.Not.Null);
            world.Hud.HandleEscape();
            Assert.That(world.Hud.IsRestartConfirmationVisible, Is.False);
            Assert.That(world.Hud.IsSystemMenuVisible, Is.True);

            world.Hud.HandleEscape();
            Assert.That(world.Hud.IsSystemMenuVisible, Is.False);
            Assert.That(world.IsPaused, Is.False);
            Assert.That(world.SimulationSpeed, Is.EqualTo(4f));

            world.SetPaused(true, announce: false);
            world.Hud.ToggleSystemMenu();
            world.Hud.ToggleSystemMenu();
            Assert.That(world.IsPaused, Is.True);

            world.SetSimulationSpeed(originalSpeed);
            world.SetPaused(originalPaused, announce: false);
        }

        [UnityTest]
        public IEnumerator LivingGeothermalManagement_ExplainsTradeoffsAndExecutesModeChoice()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);

            ParkSaveData operations = world.Simulation.CaptureSave();
            operations.Cash = 1000;
            operations.Scrap = 10;
            operations.BasinCertified = true;
            operations.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Complete = true,
                Phase = (int)FirstReopeningPhase.Complete,
                CommittedParcelId = ParkContentIds.VisitorRidgeParcel,
                SurgesResolved = ParkTuning.FirstReopeningSurgeCount
            };
            operations.LivingYellowstone =
                new LivingYellowstoneSaveState();
            operations.LivingGeothermal = new LivingGeothermalSaveState();
            operations.ControlledPublicAccess =
                new ControlledPublicAccessSaveState();
            operations.Rewilding = new RewildingSaveState();
            world.Simulation.Restore(operations);

            Assert.That(world.Simulation.LivingGeothermal.IsAvailable, Is.True);
            world.Hud.ToggleManagement();
            yield return null;

            Assert.That(world.Hud.IsGeothermalManagementVisible, Is.True);
            Assert.That(world.Hud.IsModalOpen, Is.True);
            Assert.That(world.IsPaused, Is.True);
            Transform panel = world.Hud.transform.Find(
                "Bison Basin HUD/Living Geothermal Operations");
            Assert.That(panel, Is.Not.Null);
            Assert.That(
                panel.Find(
                    "Living Geothermal Operations Card/Visitor Ridge District"),
                Is.Not.Null);
            Assert.That(
                panel.Find(
                    "Living Geothermal Operations Card/Quiet Meadow District"),
                Is.Not.Null);

            Text networkSummary =
                FindHudText(world, "Living Geothermal Network Summary");
            Text ridgeForecast =
                FindHudText(world, "Visitor Ridge Forecast");
            Assert.That(networkSummary, Is.Not.Null);
            Assert.That(networkSummary.text, Does.Contain("BASIN PRESSURE"));
            Assert.That(ridgeForecast, Is.Not.Null);
            Assert.That(ridgeForecast.text, Does.Contain("NO FIELD READING"));

            Button runHot = FindHudButton(world, "Visitor Ridge Run Hot");
            Assert.That(runHot, Is.Not.Null);
            Assert.That(runHot.interactable, Is.True);
            runHot.onClick.Invoke();
            Assert.That(
                world.Simulation.LivingGeothermal.District(
                    ParkContentIds.VisitorRidgeParcel).OperatingMode,
                Is.EqualTo(DistrictOperatingMode.RunHot));

            Button inspect = FindHudButton(world, "Visitor Ridge Inspect");
            Assert.That(inspect, Is.Not.Null);
            Assert.That(inspect.interactable, Is.True);
            inspect.onClick.Invoke();
            Assert.That(
                world.Simulation.LivingGeothermal.CrewTask,
                Is.EqualTo(DistrictCrewTaskKind.Inspection));

            world.Hud.HandleEscape();
            Assert.That(world.Hud.IsGeothermalManagementVisible, Is.False);
            Assert.That(world.IsPaused, Is.False);
        }

        [UnityTest]
        public IEnumerator ControlledPublicAccess_ExplainsRoutesAndExecutesCrisisResponse()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);

            ParkSaveData accessState = world.Simulation.CaptureSave();
            accessState.Cash = 1000;
            accessState.Scrap = 10;
            accessState.BasinCertified = true;
            accessState.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Complete = true,
                Phase = (int)FirstReopeningPhase.Complete,
                CommittedParcelId = ParkContentIds.VisitorRidgeParcel,
                SurgesResolved = ParkTuning.FirstReopeningSurgeCount
            };
            accessState.LivingGeothermal = new LivingGeothermalSaveState
            {
                Initialized = true,
                TutorialFlags =
                    LivingGeothermalSystem.ChoseModeFlag |
                    LivingGeothermalSystem.CompletedInspectionFlag |
                    LivingGeothermalSystem.RespondedToRiskFlag |
                    LivingGeothermalSystem.ChoseAutomationFlag |
                    LivingGeothermalSystem.SustainedOperationsFlag,
                Districts =
                {
                    new GeothermalDistrictSaveState
                    {
                        ParcelId = ParkContentIds.VisitorRidgeParcel,
                        OperatingMode = (int)DistrictOperatingMode.Balanced
                    },
                    new GeothermalDistrictSaveState
                    {
                        ParcelId = ParkContentIds.QuietMeadowParcel,
                        OperatingMode = (int)DistrictOperatingMode.Conservation
                    }
                }
            };
            accessState.LivingYellowstone =
                new LivingYellowstoneSaveState();
            accessState.ControlledPublicAccess =
                new ControlledPublicAccessSaveState();
            accessState.Rewilding = new RewildingSaveState();
            world.Simulation.Restore(accessState);

            Assert.That(
                world.Simulation.ControlledPublicAccess.IsAvailable,
                Is.True);
            world.Hud.ToggleManagement();
            yield return null;

            Assert.That(world.Hud.IsControlledAccessVisible, Is.True);
            Assert.That(world.Hud.IsModalOpen, Is.True);
            Assert.That(world.IsPaused, Is.True);
            Transform panel = world.Hud.transform.Find(
                "Bison Basin HUD/Controlled Public Access");
            Assert.That(panel, Is.Not.Null);
            Assert.That(
                panel.Find(
                    "Controlled Public Access Card/Visitor Ridge Public Route"),
                Is.Not.Null);
            Assert.That(
                panel.Find(
                    "Controlled Public Access Card/Quiet Meadow Public Route"),
                Is.Not.Null);

            Text summary =
                FindHudText(world, "Controlled Public Access Network Summary");
            Text ridgeStatus =
                FindHudText(world, "Visitor Ridge Route Status");
            Assert.That(summary, Is.Not.Null);
            Assert.That(summary.text, Does.Contain("ROUTES OPEN"));
            Assert.That(ridgeStatus, Is.Not.Null);
            Assert.That(ridgeStatus.text, Does.Contain("TRAIL CROWDING"));
            Assert.That(ridgeStatus.text, Does.Contain("SCENIC APPEAL"));
            Assert.That(ridgeStatus.text, Does.Contain("GUEST CARE"));

            Button conservation = FindHudButton(
                world,
                "Quiet Meadow Conservation Pass");
            Assert.That(conservation, Is.Not.Null);
            Assert.That(conservation.interactable, Is.True);
            conservation.onClick.Invoke();
            Assert.That(
                world.Simulation.ControlledPublicAccess.District(
                    ParkContentIds.QuietMeadowParcel).PermitPlan,
                Is.EqualTo(AccessPermitPlan.ConservationPass));

            Button staffing = FindHudButton(
                world,
                "Balanced Access Staffing");
            Assert.That(staffing, Is.Not.Null);
            Assert.That(staffing.interactable, Is.True);
            staffing.onClick.Invoke();
            Assert.That(
                world.Simulation.ControlledPublicAccess.StaffingPriority,
                Is.EqualTo(AccessStaffingPriority.Balanced));

            Button shuttle = FindHudButton(world, "Dispatch Shuttle Wave");
            Assert.That(shuttle, Is.Not.Null);
            Assert.That(shuttle.interactable, Is.True);
            shuttle.onClick.Invoke();
            Assert.That(
                world.Simulation.ControlledPublicAccess.IsShuttleWaveActive,
                Is.True);
            Assert.That(
                world.Simulation.ControlledPublicAccess.AdditionalVisitors,
                Is.EqualTo(ParkTuning.PublicAccessShuttleVisitors));

            Button closure = FindHudButton(world, "Start Emergency Closure");
            Assert.That(closure, Is.Not.Null);
            Assert.That(closure.interactable, Is.True);
            closure.onClick.Invoke();
            Assert.That(
                world.Simulation.ControlledPublicAccess.IsEmergencyClosure,
                Is.True);
            Assert.That(
                world.Simulation.ControlledPublicAccess.District(
                    ParkContentIds.VisitorRidgeParcel).AdmissionCap,
                Is.Zero);
            Assert.That(
                FindHudButton(
                    world,
                    "Open Geothermal Operations From Access"),
                Is.Not.Null);

            world.Hud.HandleEscape();
            Assert.That(world.Hud.IsControlledAccessVisible, Is.False);
            Assert.That(world.IsPaused, Is.False);
        }

        [UnityTest]
        public IEnumerator RewildingManagement_ExplainsEcologyAndStartsSharedCrewSurvey()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);

            ParkSaveData rewildingState = world.Simulation.CaptureSave();
            rewildingState.Cash = 1000;
            rewildingState.Conservation = 20;
            rewildingState.Scrap = 10;
            rewildingState.Pressure = 35f;
            rewildingState.NextIncidentIn = ParkTuning.FirstIncidentDelay;
            rewildingState.BasinCertified = true;
            rewildingState.PerfectViews = 3;
            rewildingState.FoxViews = 1;
            rewildingState.ElkViews = 1;
            rewildingState.ResearchFlags = (int)(
                ResearchUpgrade.HabitatScience |
                ResearchUpgrade.FieldOptics);
            rewildingState.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Complete = true,
                Phase = (int)FirstReopeningPhase.Complete,
                CommittedParcelId = ParkContentIds.VisitorRidgeParcel,
                SurgesResolved = ParkTuning.FirstReopeningSurgeCount
            };
            rewildingState.LivingYellowstone =
                new LivingYellowstoneSaveState();
            rewildingState.LivingGeothermal = new LivingGeothermalSaveState
            {
                Initialized = true,
                TutorialFlags =
                    LivingGeothermalSystem.ChoseModeFlag |
                    LivingGeothermalSystem.CompletedInspectionFlag |
                    LivingGeothermalSystem.RespondedToRiskFlag |
                    LivingGeothermalSystem.ChoseAutomationFlag |
                    LivingGeothermalSystem.SustainedOperationsFlag,
                Districts =
                {
                    new GeothermalDistrictSaveState
                    {
                        ParcelId = ParkContentIds.VisitorRidgeParcel,
                        OperatingMode = (int)DistrictOperatingMode.Balanced
                    },
                    new GeothermalDistrictSaveState
                    {
                        ParcelId = ParkContentIds.QuietMeadowParcel,
                        OperatingMode = (int)DistrictOperatingMode.Conservation
                    }
                }
            };
            rewildingState.ControlledPublicAccess =
                new ControlledPublicAccessSaveState
                {
                    Initialized = true,
                    StaffingPriority =
                        (int)AccessStaffingPriority.Balanced,
                    TutorialFlags =
                        ControlledPublicAccessSystem.ConfiguredPermitsFlag |
                        ControlledPublicAccessSystem.StaffedAccessFlag |
                        ControlledPublicAccessSystem.DispatchedShuttleFlag |
                        ControlledPublicAccessSystem.RecoveredClosureFlag |
                        ControlledPublicAccessSystem.SustainedAccessFlag,
                    OperatingCyclesPaid = 1,
                    ShuttleWavesDispatched = 1,
                    EmergencyClosures = 1,
                    Districts =
                    {
                        new PublicAccessDistrictSaveState
                        {
                            ParcelId = ParkContentIds.VisitorRidgeParcel,
                            PermitPlan =
                                (int)AccessPermitPlan.OpenAdmission,
                            RouteLoad = 35f
                        },
                        new PublicAccessDistrictSaveState
                        {
                            ParcelId = ParkContentIds.QuietMeadowParcel,
                            PermitPlan =
                                (int)AccessPermitPlan.ConservationPass,
                            RouteLoad = 18f
                        }
                    }
                };
            rewildingState.Rewilding = new RewildingSaveState();
            world.Simulation.Restore(rewildingState);

            Assert.That(
                world.Simulation.ControlledPublicAccess.IsTutorialComplete,
                Is.True);
            Assert.That(world.Simulation.Rewilding.IsAvailable, Is.False);
            world.Simulation.Tick(
                ParkTuning.SimulationStep,
                new ParkWorldSnapshot(
                    0,
                    72f,
                    12f,
                    0,
                    false,
                    false,
                    false,
                    0,
                    10));
            Assert.That(world.Simulation.Rewilding.IsAvailable, Is.True);

            // ToggleManagement is the command route used by the M shortcut.
            world.Hud.ToggleManagement();
            yield return null;

            Assert.That(world.Hud.IsRewildingManagementVisible, Is.True);
            Assert.That(world.Hud.IsModalOpen, Is.True);
            Assert.That(world.IsPaused, Is.True);
            Transform panel = world.Hud.transform.Find(
                "Bison Basin HUD/Rewilding Management");
            Assert.That(panel, Is.Not.Null);
            Transform card = panel.Find("Rewilding Management Card");
            Assert.That(card, Is.Not.Null);
            Assert.That(card.Find("Ecology Status Strip"), Is.Not.Null);
            Assert.That(card.Find("Visitor Ridge Habitat Card"), Is.Not.Null);
            Assert.That(card.Find("Quiet Meadow Habitat Card"), Is.Not.Null);
            Assert.That(card.Find("Bison Ecology Card"), Is.Not.Null);
            Assert.That(card.Find("Red Fox Ecology Card"), Is.Not.Null);
            Assert.That(card.Find("Elk Ecology Card"), Is.Not.Null);
            Assert.That(card.Find("Selected Habitat Detail"), Is.Not.Null);
            Assert.That(card.Find("Stewardship Goal Buttons"), Is.Not.Null);
            Assert.That(card.Find("Restoration Project Actions"), Is.Not.Null);

            Text landscape =
                FindHudText(world, "Ecology Landscape Summary");
            Text bison = FindHudText(world, "Bison Ecology Summary");
            Assert.That(landscape, Is.Not.Null);
            Assert.That(landscape.text, Does.Contain("NEXT WILDLIFE CHECK"));
            Assert.That(landscape.text, Does.Contain("RANGER CREW READY"));
            Assert.That(bison, Is.Not.Null);
            Assert.That(bison.text, Does.Contain("BISON"));
            Assert.That(bison.text, Does.Contain("WELLBEING"));

            Button ridge =
                FindHudButton(world, "Visitor Ridge Habitat Card");
            Assert.That(ridge, Is.Not.Null);
            Assert.That(ridge.interactable, Is.True);
            ridge.onClick.Invoke();
            Assert.That(
                FindHudText(world, "Selected Habitat Title").text,
                Is.EqualTo("VISITOR RIDGE"));

            Button refuge = FindHudButton(
                world,
                "Wildlife Refuge Stewardship Goal");
            Assert.That(refuge, Is.Not.Null);
            Assert.That(refuge.interactable, Is.True);
            refuge.onClick.Invoke();
            Assert.That(
                world.Simulation.Rewilding.Parcel(
                    ParkContentIds.VisitorRidgeParcel).StewardshipGoal,
                Is.EqualTo(HabitatStewardshipGoal.ProtectedRefuge));
            Assert.That(
                FindHudText(
                    world,
                    "Selected Stewardship Goal Tradeoff").text,
                Does.Contain("WILDLIFE REFUGE"));

            Button survey =
                FindHudButton(world, "Survey Selected Habitat");
            Assert.That(survey, Is.Not.Null);
            Assert.That(survey.interactable, Is.True);
            survey.onClick.Invoke();
            Assert.That(
                world.Simulation.Rewilding.ActiveProject,
                Is.EqualTo(RestorationProjectKind.HabitatSurvey));
            Assert.That(world.Simulation.Rewilding.IsCrewBusy, Is.True);
            Text activeProject =
                FindHudText(world, "Active Restoration Project");
            Assert.That(activeProject, Is.Not.Null);
            Assert.That(activeProject.text, Does.Contain("READ THE SIGNS"));
            Assert.That(activeProject.text, Does.Contain("VISITOR RIDGE"));

            Button close =
                FindHudButton(world, "Close Rewilding Management");
            Assert.That(close, Is.Not.Null);
            close.onClick.Invoke();
            Assert.That(
                world.Hud.IsRewildingManagementVisible,
                Is.False);
            Assert.That(world.Hud.IsModalOpen, Is.False);
            Assert.That(world.IsPaused, Is.False);
        }

        [UnityTest]
        public IEnumerator AnimalLives_RecordShowsLineageAndRoutesCareCommands()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);
            ParkSaveData previousState = world.Simulation.CaptureSave();

            ParkSaveData state = new ParkSimulation().CaptureSave();
            state.Cash = 300;
            state.Conservation = 3;
            state.FirstMeadow = new FirstMeadowSaveState
            {
                Initialized = true,
                Complete = true,
                SpringProgress = 1f,
                ForageProgress = 1f,
                WindbreakProgress = 1f,
                TrailProgress = 1f
            };
            for (int i = 0; i < state.Parcels.Count; i++)
            {
                state.Parcels[i].Habitat = 100f;
                state.Parcels[i].Stability = 100f;
                state.Parcels[i].Disturbance = 0f;
            }

            ParkEconomy animalEconomy = new ParkEconomy(300);
            animalEconomy.Credit(
                ParkResourceKind.ConservationSparks,
                3,
                EconomyReason.EcologyRestoration,
                ParkContentIds.AnimalLivesProgram);
            AnimalLivesSystem animals =
                new AnimalLivesSystem(animalEconomy);
            animals.Tick(
                0,
                new ParkSimulation().FirstMeadow,
                80f,
                2f,
                18f,
                eruption: false);
            state.AnimalLives = animals.Capture();
            world.Simulation.Restore(state);
            world.Simulation.CompleteFirstMeadowForTests();
            world.Simulation.Tick(
                ParkTuning.SimulationStep,
                new ParkWorldSnapshot(
                    0,
                    72f,
                    12f,
                    0,
                    false,
                    false,
                    false,
                    0,
                    10));

            Button open =
                FindHudButton(world, "Open Herd Record From Rewilding");
            Assert.That(open, Is.Not.Null);
            open.onClick.Invoke();
            yield return null;

            Assert.That(world.Hud.IsAnimalLivesVisible, Is.True);
            Assert.That(world.Hud.IsModalOpen, Is.True);
            Assert.That(world.IsPaused, Is.True);
            Transform panel = world.Hud.transform.Find(
                "Bison Basin HUD/Animal Lives");
            Assert.That(panel, Is.Not.Null);
            Transform card = panel.Find("Animal Lives Card");
            Assert.That(card, Is.Not.Null);
            Assert.That(card.Find("Herd Roster"), Is.Not.Null);
            Assert.That(card.Find("Selected Animal Biography"), Is.Not.Null);
            Assert.That(card.Find("Herd Stewardship"), Is.Not.Null);
            Assert.That(
                FindHudText(world, "Selected Animal Name").text,
                Is.EqualTo("JUNIPER"));
            Assert.That(
                FindHudText(world, "Selected Animal Lineage").text,
                Does.Contain("Recovery herd"));
            Assert.That(
                FindHudText(world, "Animal Lives Range Summary").text,
                Does.Contain("LIVING  5"));
            Assert.That(
                FindHudText(world, "Selected Animal Activity").text,
                Does.Contain("NOW"));
            Assert.That(
                FindHudText(world, "Selected Animal Activity").text,
                Does.Contain("|"));

            Button quiet =
                FindHudButton(world, "Quiet Family Ground Care Plan");
            Assert.That(quiet, Is.Not.Null);
            quiet.onClick.Invoke();
            yield return null;
            Assert.That(
                world.Simulation.AnimalLives.CarePlan,
                Is.EqualTo(HerdCarePlan.QuietFamilyGround));

            Button family =
                FindHudButton(world, "Begin Family Watch");
            Assert.That(family, Is.Not.Null);
            AnimalLivesSnapshot afterPlan =
                world.Simulation.AnimalLives;
            Assert.That(
                family.interactable,
                Is.True,
                $"care={afterPlan.CarePlan}, pregnancy={afterPlan.HasPregnancy}, " +
                $"habitat={afterPlan.HabitatHealth}, pollution={afterPlan.Pollution}, " +
                $"disturbance={afterPlan.Disturbance}");
            family.onClick.Invoke();
            Assert.That(
                world.Simulation.AnimalLives.HasPregnancy,
                Is.True);
            Assert.That(
                world.Simulation.Cash,
                Is.EqualTo(230));
            Assert.That(
                world.Simulation.Conservation,
                Is.EqualTo(2));

            Button close =
                FindHudButton(world, "Close Animal Lives");
            Assert.That(close, Is.Not.Null);
            close.onClick.Invoke();
            Assert.That(world.Hud.IsAnimalLivesVisible, Is.False);
            Assert.That(world.IsPaused, Is.False);
            world.Simulation.Restore(previousState);
            yield return null;
        }

        [UnityTest]
        public IEnumerator OpenParkPlanning_RoadsAndTrailsReplaceAuthoredRoutes()
        {
            yield return null;
            ParkWorld world = FindActiveWorld();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);

            ParkSaveData state = world.Simulation.CaptureSave();
            state.Cash = 1000;
            state.Conservation = 20;
            state.LivingYellowstone ??=
                new LivingYellowstoneSaveState();
            state.LivingYellowstone.OpenPlanningEnabled = true;
            world.Simulation.Restore(state);

            (BuildKind Kind, YellowstoneHexCoordinate Coordinate)[] ways =
            {
                (
                    BuildKind.ParkRoad,
                    new YellowstoneHexCoordinate(5, -11)),
                (
                    BuildKind.ParkRoad,
                    new YellowstoneHexCoordinate(6, -11)),
                (
                    BuildKind.RangerTrail,
                    new YellowstoneHexCoordinate(6, -10)),
                (
                    BuildKind.RangerTrail,
                    new YellowstoneHexCoordinate(7, -10))
            };
            for (int i = 0; i < ways.Length; i++)
            {
                Assert.That(
                    world.TryPlaceOnWorldTile(
                        ways[i].Kind,
                        ways[i].Coordinate,
                        0,
                        out string reason),
                    Is.True,
                    reason);
            }

            yield return null;

            LivingYellowstoneSnapshot open =
                world.Simulation.LivingYellowstone;
            Assert.That(open.OpenPlanningEnabled, Is.True);
            Assert.That(open.ParkRoadTiles, Is.EqualTo(2));
            Assert.That(open.RangerTrailTiles, Is.EqualTo(2));
            Assert.That(open.VisitorThroughput, Is.EqualTo(5));
            Assert.That(open.IsTutorialComplete, Is.True);

            Transform legacyLoop = FindDescendant(
                world.transform,
                "Legacy First Meadow Visitor Loop");
            Assert.That(legacyLoop, Is.Not.Null);
            Assert.That(legacyLoop.gameObject.activeSelf, Is.False);
            Assert.That(
                FindDescendant(
                    world.transform,
                    "South Gate Visitor Entrance"),
                Is.Not.Null);

            int roadViews = 0;
            int trailViews = 0;
            StructureView[] structureViews =
                Object.FindObjectsByType<StructureView>(
                    FindObjectsSortMode.None);
            for (int i = 0; i < structureViews.Length; i++)
            {
                if (structureViews[i].Kind == BuildKind.ParkRoad)
                {
                    roadViews++;
                }
                else if (
                    structureViews[i].Kind ==
                    BuildKind.RangerTrail)
                {
                    trailViews++;
                }
            }

            Assert.That(roadViews, Is.EqualTo(2));
            Assert.That(trailViews, Is.EqualTo(2));

            world.Hud.OpenLivingYellowstone(
                YellowstoneExpansionDirection.None,
                new YellowstoneHexCoordinate(7, -10));
            yield return null;
            Assert.That(world.Hud.IsLivingYellowstoneVisible, Is.True);
            Assert.That(
                FindHudText(
                    world,
                    "Open Park Planning Heading").text,
                Does.Contain("CHOOSE THE WAY IN"));
            Assert.That(
                FindHudText(
                    world,
                    "Visitor Ways Reading").text,
                Does.Contain("SOUTH GATE NETWORK"));
        }

        [UnityTest]
        public IEnumerator LivingYellowstone_MapAndManagementShareOneRange()
        {
            yield return null;
            ParkWorld world = Object.FindAnyObjectByType<ParkWorld>();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);

            ParkSaveData state = world.Simulation.CaptureSave();
            state.Cash = 1000;
            state.Conservation = 20;
            state.Scrap = 10;
            state.LivingYellowstone = new LivingYellowstoneSaveState();
            state.FirstReopening = new FirstReopeningSaveState();
            state.LivingGeothermal = new LivingGeothermalSaveState();
            state.ControlledPublicAccess =
                new ControlledPublicAccessSaveState();
            state.Rewilding = new RewildingSaveState();
            world.Simulation.Restore(state);
            yield return null;

            LivingYellowstoneWorldLayer range =
                Object.FindAnyObjectByType<LivingYellowstoneWorldLayer>();
            Assert.That(range, Is.Not.Null);
            Assert.That(range.gameObject.activeSelf, Is.True);
            Assert.That(
                range.GetComponentsInChildren<LivingYellowstoneTileView>(
                    includeInactive: true).Length,
                Is.EqualTo(25));

            YellowstoneCorridorSiteDefinition first =
                LivingYellowstoneSystem.CandidateSites(
                    YellowstoneExpansionDirection.NorthWildlifeCorridor)[1];
            world.Hud.OpenLivingYellowstone(
                YellowstoneExpansionDirection.NorthWildlifeCorridor,
                first.Coordinate);
            yield return null;

            Assert.That(world.Hud.IsLivingYellowstoneVisible, Is.True);
            Assert.That(world.IsPaused, Is.False);
            Button commit = FindHudButton(
                world,
                "NORTH WILDLIFE CORRIDOR Commit");
            Assert.That(commit, Is.Not.Null);
            Assert.That(commit.interactable, Is.True);
            commit.onClick.Invoke();
            yield return null;

            Assert.That(
                world.Simulation.LivingYellowstone.Direction,
                Is.EqualTo(
                    YellowstoneExpansionDirection.NorthWildlifeCorridor));
            YellowstoneMapHerdLayer herds =
                Object.FindAnyObjectByType<YellowstoneMapHerdLayer>();
            Assert.That(herds, Is.Not.Null);
            Assert.That(
                herds.Actor(YellowstoneMapHerdKind.Bison)
                    .HasPriorityDestination,
                Is.True);
            Button restore = FindHudButton(
                world,
                "RestoreLand Living Yellowstone Work");
            Assert.That(restore, Is.Not.Null);
            Assert.That(restore.interactable, Is.True);
            restore.onClick.Invoke();
            yield return null;

            LivingYellowstoneSnapshot opened =
                world.Simulation.LivingYellowstone;
            Assert.That(
                opened.ActiveWork,
                Is.EqualTo(YellowstoneSiteWorkKind.RestoreLand));
            Assert.That(opened.ActiveCoordinate, Is.EqualTo(first.Coordinate));
            Assert.That(
                range.GetComponentsInChildren<LivingYellowstoneTileView>()
                    .Length,
                Is.EqualTo(6));

            world.Hud.HandleEscape();
            Assert.That(world.Hud.IsLivingYellowstoneVisible, Is.False);
            Assert.That(world.IsPaused, Is.False);
        }

        [UnityTest]
        public IEnumerator ConnectedRegion_SurveyAndPassageAppearInWorldAndHud()
        {
            yield return null;
            ParkWorld world = FindActiveWorld();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.SetPaused(false, announce: false);

            ParkSaveData state = world.Simulation.CaptureSave();
            state.Cash = 1800;
            state.Conservation = 12;
            state.Scrap = 10;
            FirstMeadowSystem meadow = new FirstMeadowSystem();
            meadow.CompleteForExistingCampaign();
            state.FirstMeadow = meadow.Capture();
            state.LivingYellowstone =
                CreateOpeningRangeAtFarTrail();
            world.Simulation.Restore(state);
            yield return null;

            world.Hud.OpenLivingYellowstone(
                YellowstoneExpansionDirection
                    .NorthWildlifeCorridor,
                LivingYellowstoneSystem.CandidateSites(
                    YellowstoneExpansionDirection
                        .NorthWildlifeCorridor)[1].Coordinate);
            yield return null;

            Button survey = FindHudButton(
                world,
                "Survey Canyon Country");
            Assert.That(survey, Is.Not.Null);
            Assert.That(survey.gameObject.activeSelf, Is.True);
            Assert.That(survey.interactable, Is.True);
            survey.onClick.Invoke();
            yield return null;

            Assert.That(
                world.Simulation.LivingYellowstone
                    .CanyonCountrySurveyed,
                Is.True);
            Assert.That(
                world.Simulation.LivingYellowstone
                    .CanyonCountryLand,
                Is.EqualTo(26));
            Button scenic = FindHudButton(
                world,
                "Choose Scenic Rim");
            Assert.That(scenic, Is.Not.Null);
            Assert.That(scenic.gameObject.activeSelf, Is.True);
            Assert.That(scenic.interactable, Is.True);
            scenic.onClick.Invoke();
            yield return null;

            LivingYellowstoneSnapshot opened =
                world.Simulation.LivingYellowstone;
            Assert.That(
                opened.RegionalApproach,
                Is.EqualTo(
                    YellowstoneRegionalApproach.ScenicRim));
            Assert.That(opened.ManagedSites, Is.GreaterThan(26));
            Button canyonTab = FindHudButton(
                world,
                "Canyon Country Sites Tab");
            Assert.That(canyonTab, Is.Not.Null);
            Assert.That(canyonTab.gameObject.activeSelf, Is.True);
            Text regionalSummary = FindHudText(
                world,
                "Beyond Hayden Summary");
            Assert.That(regionalSummary, Is.Not.Null);
            Assert.That(
                regionalSummary.text,
                Does.Contain("SCENIC RIM"));

            LivingYellowstoneWorldLayer range =
                Object.FindAnyObjectByType<
                    LivingYellowstoneWorldLayer>();
            Assert.That(range, Is.Not.Null);
            LivingYellowstoneTileView[] activeSites =
                range.GetComponentsInChildren<
                    LivingYellowstoneTileView>();
            Assert.That(activeSites.Length, Is.EqualTo(12));
            Assert.That(
                Array.Exists(
                    activeSites,
                    site =>
                        site.RegionalApproach ==
                            YellowstoneRegionalApproach.ScenicRim &&
                        site.PathIndex ==
                            ConnectedRegionCatalog
                                .RegionalPathStartIndex),
                Is.True);
        }

        [UnityTest]
        public IEnumerator WorldHexConstruction_SnapsOccupiesAndChangesLand()
        {
            yield return null;
            ParkWorld world = FindActiveWorld();
            Assert.That(world, Is.Not.Null);
            world.Hud.CloseModals();
            world.Simulation.Restore(new ParkSimulation().CaptureSave());
            YellowstoneHexCoordinate coordinate =
                new YellowstoneHexCoordinate(1, 0);

            Assert.That(
                world.TryPlaceOnWorldTile(
                    BuildKind.Pipe,
                    coordinate,
                    0,
                    out string pipeReason),
                Is.True,
                pipeReason);
            Assert.That(
                world.TryPlaceOnWorldTile(
                    BuildKind.PowerHub,
                    coordinate,
                    1,
                    out string hubReason),
                Is.True,
                hubReason);
            yield return null;

            StructureState hub =
                world.Simulation.Network.FindSurfaceAtWorldTile(coordinate);
            Assert.That(hub, Is.Not.Null);
            Assert.That(hub.Kind, Is.EqualTo(BuildKind.PowerHub));
            Assert.That(
                world.TryGetStructurePosition(
                    hub.Id,
                    out Vector3 hubPosition),
                Is.True);
            Assert.That(
                Vector3.Distance(
                    hubPosition,
                    world.YellowstoneTileToWorld(coordinate)),
                Is.LessThan(0.001f));
            Assert.That(
                world.Simulation.Network
                    .FindBuriedAtWorldTile(coordinate),
                Is.Not.Null);
            Assert.That(
                world.CanPlaceOnWorldTile(
                    BuildKind.ManualVent,
                    coordinate,
                    out string occupiedReason),
                Is.False);
            Assert.That(occupiedReason, Does.Contain("primary use"));

            YellowstoneTileDressingLayer dressing =
                Object.FindAnyObjectByType<YellowstoneTileDressingLayer>();
            Assert.That(dressing, Is.Not.Null);
            Assert.That(
                dressing.TryGetTileState(
                    coordinate,
                    out YellowstoneTilePresentationState presentationState,
                    out YellowstoneBuiltTileKind builtKind),
                Is.True);
            Assert.That(
                presentationState,
                Is.EqualTo(YellowstoneTilePresentationState.Built));
            Assert.That(
                builtKind,
                Is.EqualTo(
                    YellowstoneBuiltTileKind.InfrastructureFootprint));
        }

        private static LivingYellowstoneSaveState
            CreateOpeningRangeAtFarTrail()
        {
            ParkEconomy economy = new ParkEconomy(0);
            economy.Restore(2400, 20, 0);
            LivingYellowstoneSystem system =
                new LivingYellowstoneSystem(economy);
            Assert.That(
                system.TryCommit(
                    YellowstoneExpansionDirection
                        .NorthWildlifeCorridor,
                    isAvailable: true,
                    out string commitReason),
                Is.True,
                commitReason);
            long tick = 0;
            IReadOnlyList<YellowstoneCorridorSiteDefinition> sites =
                LivingYellowstoneSystem.CandidateSites(
                    YellowstoneExpansionDirection
                        .NorthWildlifeCorridor);
            for (int i = 1; i < sites.Count; i++)
            {
                CompleteLivingYellowstoneWork(
                    system,
                    sites[i].Coordinate,
                    YellowstoneSiteWorkKind.RestoreLand,
                    ref tick);
                CompleteLivingYellowstoneWork(
                    system,
                    sites[i].Coordinate,
                    YellowstoneSiteWorkKind.LayRangerTrail,
                    ref tick);
            }

            CompleteLivingYellowstoneWork(
                system,
                sites[1].Coordinate,
                YellowstoneSiteWorkKind.BuildQuietShelter,
                ref tick);
            Assert.That(
                system.TrySetAccess(
                    YellowstoneCorridorAccess.RangerGuided,
                    isAvailable: true,
                    out string accessReason),
                Is.True,
                accessReason);
            return system.Capture();
        }

        private static void CompleteLivingYellowstoneWork(
            LivingYellowstoneSystem system,
            YellowstoneHexCoordinate coordinate,
            YellowstoneSiteWorkKind work,
            ref long tick)
        {
            Assert.That(
                system.TryStartWork(
                    coordinate,
                    work,
                    isAvailable: true,
                    sharedCrewAvailable: true,
                    tick,
                    out string reason),
                Is.True,
                reason);
            LivingYellowstoneTickResult result = default;
            for (int i = 0; i < 240 && !result.WorkCompleted; i++)
            {
                tick++;
                result = system.Tick(
                    ParkTuning.SimulationStep,
                    tick,
                    isAvailable: true);
            }

            Assert.That(result.WorkCompleted, Is.True);
        }

        private static Button FindHudButton(ParkWorld world, string name)
        {
            Button[] buttons =
                world.Hud.GetComponentsInChildren<Button>(includeInactive: true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].name == name)
                {
                    return buttons[i];
                }
            }

            return null;
        }

        private static Transform FindDescendant(Transform root, string name)
        {
            Transform[] transforms =
                root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < transforms.Length; i++)
            {
                if (transforms[i].name == name)
                {
                    return transforms[i];
                }
            }

            return null;
        }

        private static Text FindHudText(ParkWorld world, string name)
        {
            Text[] texts =
                world.Hud.GetComponentsInChildren<Text>(includeInactive: true);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i].name == name)
                {
                    return texts[i];
                }
            }

            return null;
        }
    }
}
