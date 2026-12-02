using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Expressium.LivingDoc.Models
{
    public class LivingDocProject
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Duration { get; set; }

        public string ProtocolVersion { get; set; }
        public string ImplementationName { get; set; }
        public string ImplementationVersion { get; set; }
        public string RuntimeName { get; set; }
        public string RuntimeVersion { get; set; }
        public string OsName { get; set; }
        public string OsVersion { get; set; }
        public string CpuName { get; set; }

        public List<LivingDocFeature> Features { get; set; }
        public LivingDocProjectHistory History { get; set; }
        public LivingDocProperties Properties { get; set; }

        internal bool ExperimentFilterFlag { get; set; }
        internal bool ExperimentGridFlag { get; set; }
        internal bool ExperimentHealthFlag { get; set; }
        internal bool ExperimentHistoryFlag { get; set; }
        internal bool ExperimentStylesFlag { get; set; }

        public LivingDocProject()
        {
            Features = new List<LivingDocFeature>();
            History = new LivingDocProjectHistory();
            Properties = new LivingDocProperties();

            ExperimentFilterFlag = false;  // Additional filter visualization...
            ExperimentGridFlag = false;    // Additional grid visualization...
            ExperimentHealthFlag = false;  // Additional health visualization...
            ExperimentHistoryFlag = false; // Additional history visualization...
            ExperimentStylesFlag = false;  // Additional styles visualization...
        }

        internal string GetApplicationName()
        {
            return "Expressium LivingDoc";
        }

        internal string GetApplicationVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version?.ToString();
        }

        public string GetDate()
        {
            return Date.FormatAsString();
        }

        public string GetDuration()
        {
            return Duration.FormatAsString();
        }

        public int GetNumberOfFeatures()
        {
            return Features.Count;
        }

        public int GetNumberOfScenarios()
        {
            return Features.Sum(feature => feature.GetNumberOfScenarios());
        }

        public int GetNumberOfRules()
        {
            return Features.Sum(feature => feature.GetNumberOfRules());
        }

        public int GetNumberOfSteps()
        {
            return Features.Sum(feature => feature.GetNumberOfSteps());
        }

        public int GetNumberOfPassedFeatures()
        {
            return Features.Count(feature => feature.IsPassed());
        }

        public int GetNumberOfIncompleteFeatures()
        {
            return Features.Count(feature => feature.IsIncomplete());
        }

        public int GetNumberOfFailedFeatures()
        {
            return Features.Count(feature => feature.IsFailed());
        }

        public int GetNumberOfSkippedFeatures()
        {
            return Features.Count(feature => feature.IsSkipped());
        }

        public int GetNumberOfPassedScenarios()
        {
            return Features.Sum(feature => feature.GetNumberOfPassedScenarios());
        }

        public int GetNumberOfIncompleteScenarios()
        {
            return Features.Sum(feature => feature.GetNumberOfIncompleteScenarios());
        }

        public int GetNumberOfFailedScenarios()
        {
            return Features.Sum(feature => feature.GetNumberOfFailedScenarios());
        }

        public int GetNumberOfSkippedScenarios()
        {
            return Features.Sum(feature => feature.GetNumberOfSkippedScenarios());
        }

        public int GetNumberOfPassedSteps()
        {
            return Features.Sum(feature => feature.GetNumberOfPassedSteps());
        }

        public int GetNumberOfIncompleteSteps()
        {
            return Features.Sum(feature => feature.GetNumberOfIncompleteSteps());
        }

        public int GetNumberOfFailedSteps()
        {
            return Features.Sum(feature => feature.GetNumberOfFailedSteps());
        }

        public int GetNumberOfSkippedSteps()
        {
            return Features.Sum(feature => feature.GetNumberOfSkippedSteps());
        }

        public bool HasHistory()
        {
            if (History.Features.Count() > 1)
                return true;

            if (History.Scenarios.Count() > 1)
                return true;

            if (History.Steps.Count() > 1)
                return true;

            return false;
        }

        public bool HasHealth()
        {
            return Features.Any(feature => feature.Scenarios.Any(scenario => scenario.Health != null));
        }

        public bool HasProperties()
        {
            return Properties.Sections.Any(section => section.Properties.Count > 0);
        }

        public List<string> GetFolders()
        {
            var folders = new HashSet<string>();

            foreach (var folder in Features.Select(feature => feature.GetFolder()).Where(f => !string.IsNullOrWhiteSpace(f)))
            {
                folders.Add(folder);

                var tokens = folder.Split('\\');
                for (int i = 1; i < tokens.Length; i++)
                    folders.Add(string.Join("\\", tokens.Take(i)));
            }

            var listOfFolders = folders.OrderBy(f => f).Cast<string>().ToList();
            listOfFolders.Add(null);

            return listOfFolders;
        }

        public void Merge(LivingDocProject project)
        {
            foreach (var feature in project.Features)
            {
                if (!Features.Any(x => x.Name == feature.Name))
                    Features.Add(LivingDocExtensions.DeepClone(feature));
            }

            Duration += project.Duration;
        }

        public void MergeHistory(LivingDocProject livingDocProject)
        {
            if (this.History.Features.Any(d => d.Date == livingDocProject.Date) ||
                 this.History.Scenarios.Any(d => d.Date == livingDocProject.Date) ||
                 this.History.Steps.Any(d => d.Date == livingDocProject.Date))
                return;

            MergeProjectHistoryResults(livingDocProject);
            MergeExampleHistoryResults(livingDocProject);

            MergeScenarioHistoryHealth();
        }

        internal void MergeProjectHistoryResults(LivingDocProject livingDocProject)
        {
            this.History.Features.Add(new LivingDocProjectHistoryResults
            {
                Date = livingDocProject.Date,
                Passed = livingDocProject.GetNumberOfPassedFeatures(),
                Incomplete = livingDocProject.GetNumberOfIncompleteFeatures(),
                Failed = livingDocProject.GetNumberOfFailedFeatures(),
                Skipped = livingDocProject.GetNumberOfSkippedFeatures()
            });

            this.History.Scenarios.Add(new LivingDocProjectHistoryResults
            {
                Date = livingDocProject.Date,
                Passed = livingDocProject.GetNumberOfPassedScenarios(),
                Incomplete = livingDocProject.GetNumberOfIncompleteScenarios(),
                Failed = livingDocProject.GetNumberOfFailedScenarios(),
                Skipped = livingDocProject.GetNumberOfSkippedScenarios()
            });

            this.History.Steps.Add(new LivingDocProjectHistoryResults
            {
                Date = livingDocProject.Date,
                Passed = livingDocProject.GetNumberOfPassedSteps(),
                Incomplete = livingDocProject.GetNumberOfIncompleteSteps(),
                Failed = livingDocProject.GetNumberOfFailedSteps(),
                Skipped = livingDocProject.GetNumberOfSkippedSteps()
            });
        }

        internal void MergeExampleHistoryResults(LivingDocProject livingDocProject)
        {
            foreach (var feature in Features)
            {
                var matchingFeature = livingDocProject.Features.FirstOrDefault(x => x.Name == feature.Name);
                if (matchingFeature != null)
                {
                    foreach (var scenario in feature.Scenarios)
                    {
                        var matchingScenario = matchingFeature.Scenarios.FirstOrDefault(x => x.Name == scenario.Name);
                        if (matchingScenario != null)
                        {
                            var indexId = 0;
                            foreach (var example in scenario.Examples)
                            {
                                if (matchingScenario.Examples.Count > indexId)
                                {
                                    example.History.Add(new LivingDocExampleHistoryResults
                                    {
                                        Date = livingDocProject.Date,
                                        Status = matchingScenario.Examples[indexId].GetStatus()
                                    });
                                }

                                indexId++;
                            }
                        }
                    }
                }
            }
        }

        internal void MergeScenarioHistoryHealth()
        {
            var numberOfTestRuns = History.Scenarios.Count;

            foreach (var feature in Features)
            {
                foreach (var scenario in feature.Scenarios)
                {
                    scenario.Health = null;

                    foreach (var example in scenario.Examples)
                    {
                        if (numberOfTestRuns > 1 && example.History.Count == 1)
                        {
                            scenario.Health = LivingDocHealths.New.ToString();
                            continue;
                        }

                        var numberOfHistories = example.History.Count;
                        if (numberOfHistories < 2)
                            continue;

                        if (scenario.Health != null && scenario.Health != LivingDocHealths.Fixed.ToString())
                            continue;

                        var oldest = numberOfHistories >= 4 ? example.History[numberOfHistories - 4].Status : null;
                        var earlier = numberOfHistories >= 3 ? example.History[numberOfHistories - 3].Status : null;
                        var previous = example.History[numberOfHistories - 2].Status;
                        var latest = example.History[numberOfHistories - 1].Status;

                        var passed = LivingDocStatuses.Passed.ToString();
                        var failed = LivingDocStatuses.Failed.ToString();
                        var incomplete = LivingDocStatuses.Incomplete.ToString();
                        var skipped = LivingDocStatuses.Skipped.ToString();

                        var activeStatuses = new[] { oldest, earlier, previous, latest }
                            .Where(s => s != null && s != skipped && s != incomplete)
                            .ToList();

                        // Flaky Pattern...
                        if ((latest == failed || (latest == passed && previous == failed)) &&
                            activeStatuses.Take(activeStatuses.Count - 1).Contains(passed) &&
                            activeStatuses.Take(activeStatuses.Count - 1).Contains(failed))
                        {
                            scenario.Health = LivingDocHealths.Flaky.ToString();
                            continue;
                        }

                        // Regressed Pattern...
                        if (latest == failed && previous == passed)
                            scenario.Health = LivingDocHealths.Regressed.ToString();

                        // Broken Pattern...
                        else if (latest == failed && (previous == skipped || previous == incomplete || previous == failed))
                            scenario.Health = LivingDocHealths.Broken.ToString();

                        // Fixed Pattern...
                        else if (latest == passed && previous != passed)
                            scenario.Health = LivingDocHealths.Fixed.ToString();

                        // Invalid Pattern...
                        else if (latest == incomplete)
                            scenario.Health = LivingDocHealths.Invalid.ToString();
                    }
                }
            }
        }
    }
}
