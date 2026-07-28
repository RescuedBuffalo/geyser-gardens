using System.Text;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

public static class CodexTestRunner
{
    private sealed class Callbacks : ICallbacks
    {
        private readonly string _label;

        public Callbacks(string label)
        {
            _label = label;
        }

        public void RunStarted(ITestAdaptor testsToRun)
        {
            Debug.Log(
                $"[CodexTests] {_label} started: " +
                $"{testsToRun.TestCaseCount} tests.");
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            StringBuilder failures = new StringBuilder();
            AppendFailures(result, failures);
            Debug.Log(
                $"[CodexTests] {_label} finished: " +
                $"{result.PassCount} passed, " +
                $"{result.FailCount} failed, " +
                $"{result.SkipCount} skipped." +
                (failures.Length > 0
                    ? $"\n{failures}"
                    : string.Empty));
        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result)
        {
        }

        private static void AppendFailures(
            ITestResultAdaptor result,
            StringBuilder failures)
        {
            if (result.HasChildren)
            {
                foreach (ITestResultAdaptor child in result.Children)
                {
                    AppendFailures(child, failures);
                }

                return;
            }

            if (result.FailCount <= 0)
            {
                return;
            }

            failures.AppendLine(
                $"FAILED {result.FullName}\n" +
                $"{result.Message}\n{result.StackTrace}");
        }
    }

    private static TestRunnerApi _api;
    private static Callbacks _callbacks;

    public static void ExecuteEditMode()
    {
        Execute(TestMode.EditMode, "EditMode");
    }

    public static void ExecutePlayMode()
    {
        Execute(TestMode.PlayMode, "PlayMode");
    }

    private static void Execute(TestMode mode, string label)
    {
        _api = ScriptableObject.CreateInstance<TestRunnerApi>();
        _callbacks = new Callbacks(label);
        _api.RegisterCallbacks(_callbacks);
        _api.Execute(
            new ExecutionSettings(
                new Filter
                {
                    testMode = mode
                }));
    }
}
