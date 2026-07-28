using GeyserGardens.Core;
using GeyserGardens.Runtime;

namespace GeyserGardens.Presentation.UI
{
    internal readonly struct ParkHudPresentationSnapshot
    {
        public ParkHudPresentationSnapshot(ParkWorld world)
        {
            ParkSimulation simulation = world.Simulation;
            Pressure = simulation.Network.Pressure;
            PressureBand = simulation.Network.Band;
            PowerDemand = simulation.PowerDemand;
            PowerCapacity = simulation.PowerCapacity;
            IsBlackout = simulation.IsBlackout;
            Cash = simulation.Cash;
            Sparks = simulation.Conservation;
            Scrap = simulation.Scrap;
            Prestige = simulation.Prestige;
            ParkRating = simulation.ParkRating;
            DayNumber = world.DayNumber;
            DayPhase = world.DayPhase;
            Weather = world.WeatherName;
            IsPaused = world.IsPaused;
            SimulationSpeed = world.SimulationSpeed;
            Tutorial = simulation.CurrentCoachTutorial;
            FirstMeadow = simulation.FirstMeadow;
            LivingYellowstone = simulation.LivingYellowstone;
            FirstReopening = simulation.FirstReopening;
            LivingGeothermal = simulation.LivingGeothermal;
            ControlledPublicAccess = simulation.ControlledPublicAccess;
            Rewilding = simulation.Rewilding;
            AnimalLives = simulation.AnimalLives;
            ActiveIncident = simulation.ActiveIncident;
            IsVictory = simulation.IsVictory;
            ActiveMode = world.ActiveMode;
            ActiveBuildKind = world.ActiveBuildKind;
            VisitorSatisfaction = world.VisitorSatisfaction;
            PanickingVisitors = world.PanickingVisitors;
        }

        public float Pressure { get; }
        public PressureBand PressureBand { get; }
        public int PowerDemand { get; }
        public int PowerCapacity { get; }
        public int PowerReserve => PowerCapacity - PowerDemand;
        public bool IsBlackout { get; }
        public int Cash { get; }
        public int Sparks { get; }
        public int Scrap { get; }
        public int Prestige { get; }
        public int ParkRating { get; }
        public int DayNumber { get; }
        public string DayPhase { get; }
        public string Weather { get; }
        public bool IsPaused { get; }
        public float SimulationSpeed { get; }
        public TutorialStepInfo Tutorial { get; }
        public FirstMeadowSnapshot FirstMeadow { get; }
        public LivingYellowstoneSnapshot LivingYellowstone { get; }
        public FirstReopeningSnapshot FirstReopening { get; }
        public LivingGeothermalSnapshot LivingGeothermal { get; }
        public ControlledPublicAccessSnapshot ControlledPublicAccess { get; }
        public RewildingSnapshot Rewilding { get; }
        public AnimalLivesSnapshot AnimalLives { get; }
        public IncidentInfo ActiveIncident { get; }
        public bool IsVictory { get; }
        public PlacementMode ActiveMode { get; }
        public BuildKind ActiveBuildKind { get; }
        public float VisitorSatisfaction { get; }
        public int PanickingVisitors { get; }
    }
}
