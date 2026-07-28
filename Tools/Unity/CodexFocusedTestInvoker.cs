using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class CodexFocusedTestInvoker
{
    public static void ExecuteOpenParkPlanning()
    {
        const string typeName =
            "GeyserGardens.Tests.OpenParkPlanningTests";
        Type testType = AppDomain.CurrentDomain
            .GetAssemblies()
            .Select(assembly => assembly.GetType(typeName))
            .FirstOrDefault(type => type != null);
        if (testType == null)
        {
            throw new InvalidOperationException(
                $"Could not load {typeName}.");
        }

        string[] methods =
        {
            "VisitorWays_GrowFromSouthGateAndOpenTheLand",
            "RoadTraffic_PollutesTheRoadsideWhileTrailsStayLighter",
            "StrongThermalLand_CanBeginALocalSteamNetwork",
            "LivingHerdSave_MigratesIntoOpenParkPlanning"
        };
        List<string> failures = new List<string>();
        for (int i = 0; i < methods.Length; i++)
        {
            object instance = Activator.CreateInstance(testType);
            MethodInfo method = testType.GetMethod(
                methods[i],
                BindingFlags.Public | BindingFlags.Instance);
            if (method == null)
            {
                failures.Add($"{methods[i]}: method not found");
                continue;
            }

            try
            {
                method.Invoke(instance, null);
            }
            catch (TargetInvocationException exception)
            {
                Exception cause =
                    exception.InnerException ?? exception;
                failures.Add(
                    $"{methods[i]}: {cause.Message}\n" +
                    cause.StackTrace);
            }
        }

        if (failures.Count > 0)
        {
            throw new Exception(
                "Open Park Planning focused failures:\n" +
                string.Join("\n", failures));
        }

        Debug.Log(
            "[CodexFocusedTests] Open Park Planning: " +
            $"{methods.Length} passed, 0 failed.");
    }
}
