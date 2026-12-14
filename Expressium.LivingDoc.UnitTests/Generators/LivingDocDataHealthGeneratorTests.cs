using Expressium.LivingDoc.Generators;
using Expressium.LivingDoc.Models;
using System;
using System.Linq;

namespace Expressium.LivingDoc.UnitTests.Generators
{
    internal class LivingDocDataHealthGeneratorTests
    {
        private LivingDocScenario CreateScenarioWithHealth(string name, string health)
        {
            var scenario = new LivingDocScenario { Name = name, Health = health };
            var example = new LivingDocExample();
            example.Steps.Add(new LivingDocStep { Status = LivingDocStatuses.Passed.ToString() });
            scenario.Examples.Add(example);
            return scenario;
        }

        private LivingDocProject CreateProjectWithHealthAndHistory()
        {
            var project = new LivingDocProject();

            project.History.Scenarios.Add(new LivingDocProjectHistoryResults { Date = DateTime.UtcNow.AddDays(-1), Failed = 1 });
            project.History.Scenarios.Add(new LivingDocProjectHistoryResults { Date = DateTime.UtcNow, Passed = 1 });

            var feature = new LivingDocFeature { Name = "Login" };
            var scenario = CreateScenarioWithHealth("Login Scenario", LivingDocHealths.Broken.ToString());

            scenario.Examples[0].History.Add(new LivingDocExampleHistoryResults
            {
                Date = DateTime.UtcNow.AddDays(-1),
                Status = LivingDocStatuses.Failed.ToString()
            });
            scenario.Examples[0].History.Add(new LivingDocExampleHistoryResults
            {
                Date = DateTime.UtcNow,
                Status = LivingDocStatuses.Passed.ToString()
            });

            feature.Scenarios.Add(scenario);
            project.Features.Add(feature);

            return project;
        }

        [Test]
        public void LivingDocDataHealthGenerator_GenerateDataHealthTitle()
        {
            var generator = new LivingDocDataHealthGenerator(new LivingDocProject());
            var listOfLines = generator.GenerateDataHealthTitle();

            Assert.That(listOfLines.Count, Is.EqualTo(5));
            Assert.That(listOfLines[0], Is.EqualTo("<div class='section'>"));
            Assert.That(listOfLines[1], Is.EqualTo("<span class='page-name' data-testid='page-title'>Health</span>"));
            Assert.That(listOfLines[2], Is.EqualTo("</div>"));
            Assert.That(listOfLines[3], Is.EqualTo("<hr>"));
            Assert.That(listOfLines[4], Is.EqualTo("<hr>"));
        }

        [Test]
        public void LivingDocDataHealthGenerator_GenerateDataHealthView_Without_Health()
        {
            var generator = new LivingDocDataHealthGenerator(new LivingDocProject());
            var listOfLines = generator.GenerateDataHealthView();

            Assert.That(listOfLines[0], Is.EqualTo("<!-- Data Health -->"));
            Assert.That(listOfLines[1], Is.EqualTo("<div id='health'>"));
            Assert.That(listOfLines, Does.Not.Contain("<!-- Data Health Overview -->"));
            Assert.That(listOfLines, Does.Not.Contain("<!-- Data Health History Chart -->"));
            Assert.That(listOfLines.Last(), Is.EqualTo("</div>"));
        }

        [Test]
        public void LivingDocDataHealthGenerator_GenerateDataHealthView_With_Health()
        {
            var generator = new LivingDocDataHealthGenerator(CreateProjectWithHealthAndHistory());
            var listOfLines = generator.GenerateDataHealthView();

            Assert.That(listOfLines[0], Is.EqualTo("<!-- Data Health -->"));
            Assert.That(listOfLines[1], Is.EqualTo("<div id='health'>"));
            Assert.That(listOfLines, Does.Contain("<!-- Data Health Overview -->"));
            Assert.That(listOfLines, Does.Contain("<!-- Data Health History Chart -->"));
            Assert.That(listOfLines.Last(), Is.EqualTo("</div>"));
        }

        [Test]
        public void LivingDocDataHealthGenerator_GenerateDataHealthOverview_Counts()
        {
            var project = new LivingDocProject();
            var feature = new LivingDocFeature { Name = "Login" };
            feature.Scenarios.Add(CreateScenarioWithHealth("A", LivingDocHealths.Flaky.ToString()));
            feature.Scenarios.Add(CreateScenarioWithHealth("B", LivingDocHealths.Flaky.ToString()));
            feature.Scenarios.Add(CreateScenarioWithHealth("C", LivingDocHealths.New.ToString()));
            project.Features.Add(feature);

            var generator = new LivingDocDataHealthGenerator(project);
            var listOfLines = generator.GenerateDataHealthOverview();

            Assert.That(listOfLines, Does.Contain("<span class='chart-name' data-testid='health-chart-title'>Scenarios</span>"));
            Assert.That(listOfLines.Count(l => l.StartsWith("<td class='color-health chart-health'>")), Is.EqualTo(Enum.GetValues(typeof(LivingDocHealths)).Length));

            var flakyIndex = listOfLines.IndexOf($"<span class='chart-health-status'>{LivingDocHealths.Flaky}</span><br />");
            var newIndex = listOfLines.IndexOf($"<span class='chart-health-status'>{LivingDocHealths.New}</span><br />");

            Assert.That(listOfLines[flakyIndex - 2], Is.EqualTo("<span class='chart-health-number'>2</span><br />"));
            Assert.That(listOfLines[newIndex - 2], Is.EqualTo("<span class='chart-health-number'>1</span><br />"));
        }

        [Test]
        public void LivingDocDataHealthGenerator_GenerateDataHealthHistory_With_Health_And_History()
        {
            var generator = new LivingDocDataHealthGenerator(CreateProjectWithHealthAndHistory());
            var listOfLines = generator.GenerateDataHealthHistory();

            Assert.That(listOfLines, Does.Contain("<!-- Data Health History Chart -->"));
            Assert.That(listOfLines.Any(l => l.Contains("Login Scenario")), Is.True);
            Assert.That(listOfLines.Any(l => l.Contains("history-failed")), Is.True);
            Assert.That(listOfLines.Any(l => l.Contains("history-passed")), Is.True);
            Assert.That(listOfLines.Any(l => l.Contains("history-skipped") && l.Contains("Broken")), Is.True);
        }

        [Test]
        public void LivingDocDataHealthGenerator_GenerateDataHealthHistory_Without_Health()
        {
            var generator = new LivingDocDataHealthGenerator(new LivingDocProject());

            Assert.That(generator.GenerateDataHealthOverview().Count, Is.EqualTo(0));
            Assert.That(generator.GenerateDataHealthHistory().Count, Is.EqualTo(0));
        }

        [TestCase("Passed", ExpectedResult = "<td class='history-passed'>Passed</td>")]
        [TestCase("Failed", ExpectedResult = "<td class='history-failed'>Failed</td>")]
        [TestCase("Incomplete", ExpectedResult = "<td class='history-incomplete'>Incomplete</td>")]
        [TestCase("Skipped", ExpectedResult = "<td class='history-skipped'>Skipped</td>")]
        [TestCase("Unknown", ExpectedResult = "<td class='history-unknown'></td>")]
        [TestCase(null, ExpectedResult = "<td class='history-unknown'></td>")]
        public string LivingDocDataHealthGenerator_GenerateDataHealthHistoryCell(string status)
        {
            return LivingDocDataHealthGenerator.GenerateDataHealthHistoryCell(status);
        }

        [Test]
        public void LivingDocDataHealthGenerator_AnalyticsScenariosView_No_Longer_Contains_Health()
        {
            var generator = new LivingDocDataAnalyticsGenerator(CreateProjectWithHealthAndHistory());
            var listOfLines = generator.GenerateDataAnalyticsScenariosView();

            Assert.That(listOfLines, Has.None.Contains("analytics-health-panel"));
            Assert.That(listOfLines, Has.None.Contains("History Chart"));
        }

        [Test]
        public void LivingDocDataHealthGenerator_Navigation_With_Health()
        {
            var generator = new LivingDocContentGenerator(CreateProjectWithHealthAndHistory());
            var listOfLines = generator.GenerateNavigation();

            Assert.That(listOfLines.Count, Is.EqualTo(9));
            Assert.That(listOfLines[6], Does.Contain("title='Analytics'"));
            Assert.That(listOfLines[7], Does.Contain("title='Health'"));
            Assert.That(listOfLines[7], Does.Contain("loadHealth()"));
        }

        [Test]
        public void LivingDocDataHealthGenerator_Navigation_Without_Health()
        {
            var generator = new LivingDocContentGenerator(new LivingDocProject());
            var listOfLines = generator.GenerateNavigation();

            Assert.That(listOfLines, Has.None.Contains("loadHealth()"));
        }

        [Test]
        public void LivingDocDataHealthGenerator_DataGenerator_GenerateDataHealth()
        {
            var generator = new LivingDocDataGenerator(new LivingDocProject());
            var listOfLines = generator.GenerateDataHealth();

            Assert.That(listOfLines[0], Is.EqualTo("<!-- Data Health -->"));
            Assert.That(listOfLines[1], Is.EqualTo("<div id='health'>"));
            Assert.That(listOfLines.Last(), Is.EqualTo("</div>"));
        }
    }
}
