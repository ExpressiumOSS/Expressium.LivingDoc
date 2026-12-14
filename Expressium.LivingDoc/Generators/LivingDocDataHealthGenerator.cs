using Expressium.LivingDoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Expressium.LivingDoc.Generators
{
    internal class LivingDocDataHealthGenerator
    {
        private LivingDocProject project;

        internal LivingDocDataHealthGenerator(LivingDocProject project)
        {
            this.project = project;
        }

        internal List<string> GenerateDataHealthView()
        {
            var listOfLines = new List<string>();

            listOfLines.Add("<!-- Data Health -->");
            listOfLines.Add("<div id='health'>");

            listOfLines.AddRange(GenerateDataHealthTitle());
            listOfLines.AddRange(GenerateDataHealthOverview());
            listOfLines.AddRange(GenerateDataHealthHistory());

            listOfLines.Add("</div>");

            return listOfLines;
        }

        internal List<string> GenerateDataHealthTitle()
        {
            var listOfLines = new List<string>();

            listOfLines.Add("<div class='section'>");
            listOfLines.Add("<span class='page-name' data-testid='page-title'>Health</span>");
            listOfLines.Add("</div>");

            listOfLines.Add("<hr>");
            listOfLines.Add("<hr>");

            return listOfLines;
        }

        internal List<string> GenerateDataHealthOverview()
        {
            var listOfLines = new List<string>();

            if (!project.HasHealth())
                return listOfLines;

            var title = "Scenarios";

            listOfLines.Add("<!-- Data Health Overview -->");
            listOfLines.Add("<div class='section analytics-health-panel'>");
            listOfLines.Add($"<span class='chart-name' data-testid='health-chart-title'>{title}</span>");
            listOfLines.Add("<div class='section chart-outline'>");

            listOfLines.Add("<table class='align-center'>");
            listOfLines.Add("<tr>");

            foreach (var health in Enum.GetValues(typeof(LivingDocHealths)))
            {
                var status = health.ToString();

                var count = project.Features.SelectMany(feature => feature.Scenarios).Count(scenario => scenario.Health == status);
                var symbol = LivingDocDataUtilitiesGenerator.GetHealtSymbol(status);

                listOfLines.Add("<td class='color-health chart-health'>");
                listOfLines.Add($"<span class='chart-health-number'>{count}</span><br />");
                listOfLines.Add($"<span class='chart-health-percentage {symbol}'></span><br />");
                listOfLines.Add($"<span class='chart-health-status'>{status}</span><br />");
                listOfLines.Add("<div class='chart-health-bar bgcolor-health'></div>");
                listOfLines.Add("</td>");
            }

            listOfLines.Add("</tr>");
            listOfLines.Add("</table>");

            listOfLines.Add("</div>");
            listOfLines.Add("</div>");

            return listOfLines;
        }

        internal List<string> GenerateDataHealthHistory()
        {
            var listOfLines = new List<string>();

            if (!project.HasHealth())
                return listOfLines;

            listOfLines.Add("<hr>");

            listOfLines.Add("<!-- Data Health History Chart -->");
            listOfLines.Add("<div class='section analytics-history'>");
            listOfLines.Add("<span class='chart-name'>History</span>");
            listOfLines.Add("<div class='section'>");

            listOfLines.Add("<table class='analytics-list'>");
            listOfLines.Add("<thead>");
            listOfLines.Add("<tr>");
            listOfLines.Add("<th>Name</th>");

            var listOfDates = project.History.Scenarios.Select(x => x.GetDate()).Distinct().ToList();

            for (int i = 1; i < listOfDates.Count + 1; i++)
            {
                var name = "Unknown";

                if (i == listOfDates.Count - 3)
                    name = "Oldest";
                else if (i == listOfDates.Count - 2)
                    name = "Earlier";
                else if (i == listOfDates.Count - 1)
                    name = "Previous";
                else if (i == listOfDates.Count)
                    name = "Latest";

                listOfLines.Add($"<th class='align-center'>{name}</th>");
            }

            listOfLines.Add($"<th class='align-center'>Health</th>");

            listOfLines.Add("</tr>");
            listOfLines.Add("</thead>");
            listOfLines.Add("<tbody>");

            foreach (var status in Enum.GetValues(typeof(LivingDocHealths)))
            {
                foreach (var feature in project.Features)
                {
                    foreach (var scenario in feature.Scenarios)
                    {
                        if (scenario.HasHealth() && scenario.Health == status.ToString())
                        {
                            foreach (var example in scenario.Examples)
                            {
                                listOfLines.Add($"<tr data-role='scenario' data-featureid='{feature.Id}' data-scenarioid='{scenario.Id}' onclick=\"loadScenario(this);\">");
                                listOfLines.Add($"<td><a href='#'>{scenario.Name}</a></td>");

                                foreach (var date in listOfDates)
                                {
                                    var hasHistory = false;
                                    foreach (var history in example.History)
                                    {
                                        if (history.GetDate() == date)
                                        {
                                            listOfLines.Add(GenerateDataHealthHistoryCell(history.Status));
                                            hasHistory = true;
                                        }
                                    }

                                    if (!hasHistory)
                                        listOfLines.Add($"<td class='history-unknown'></td>");
                                }

                                listOfLines.Add($"<td class='history-skipped'>{scenario.Health}</td>");
                                listOfLines.Add("</tr>");
                            }
                        }
                    }
                }
            }

            listOfLines.Add("</tbody>");
            listOfLines.Add("</table>");
            listOfLines.Add("</div>");
            listOfLines.Add("</div>");

            return listOfLines;
        }

        internal static string GenerateDataHealthHistoryCell(string status)
        {
            if (status == LivingDocStatuses.Failed.ToString())
                return "<td class='history-failed'>Failed</td>";
            else if (status == LivingDocStatuses.Passed.ToString())
                return "<td class='history-passed'>Passed</td>";
            else if (status == LivingDocStatuses.Incomplete.ToString())
                return "<td class='history-incomplete'>Incomplete</td>";
            else if (status == LivingDocStatuses.Skipped.ToString())
                return "<td class='history-skipped'>Skipped</td>";
            else
                return "<td class='history-unknown'></td>";
        }
    }
}
