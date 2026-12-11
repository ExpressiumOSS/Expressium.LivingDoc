using System;
using System.IO;

namespace Expressium.LivingDoc.UnitTests.Converters
{
    /// <summary>
    /// Verifies that relative properties and history paths are resolved against the current working directory,
    /// the same base directory ReqnRoll uses for the formatter outputFilePath setting.
    /// Substitution variables and Windows style separators are handled by the ReqnRoll PlugIn before the converter is called.
    /// </summary>
    internal class LivingDocConverterPathsTests
    {
        private string inputFilePath;
        private string relativeDirectoryName;
        private string relativeDirectory;

        [SetUp]
        public void SetUp()
        {
            inputFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Samples", "coffeeshop.ndjson");

            // A folder below the current working directory to exercise relative paths...
            relativeDirectoryName = "LivingDocPathsTests_" + Guid.NewGuid().ToString("N");
            relativeDirectory = Path.Combine(Directory.GetCurrentDirectory(), relativeDirectoryName);
            Directory.CreateDirectory(relativeDirectory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(relativeDirectory))
                Directory.Delete(relativeDirectory, true);
        }

        // Properties...

        [Test]
        public void LivingDocConverter_Convert_WithRelativePropertiesPath_LoadsProperties()
        {
            File.Copy(Path.Combine(Directory.GetCurrentDirectory(), "Samples", "Properties.json"), Path.Combine(relativeDirectory, "Properties.json"));

            var livingDocConverter = new LivingDocConverter();
            var livingDocProject = livingDocConverter.Convert(inputFilePath, "MyProjectTitle", relativeDirectoryName + "/Properties.json");

            Assert.That(livingDocProject.Properties.Sections.Count, Is.EqualTo(2));
            Assert.That(livingDocProject.HasProperties(), Is.True);
        }

        [Test]
        public void LivingDocConverter_Convert_WithPropertiesFileNameOnly_LoadsPropertiesFromCurrentDirectory()
        {
            // The README style "propertiesFilePath": "Properties.json" configuration...
            var fileName = relativeDirectoryName + "_Properties.json";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            File.Copy(Path.Combine(Directory.GetCurrentDirectory(), "Samples", "Properties.json"), filePath);

            try
            {
                var livingDocConverter = new LivingDocConverter();
                var livingDocProject = livingDocConverter.Convert(inputFilePath, "MyProjectTitle", fileName);

                Assert.That(livingDocProject.Properties.Sections.Count, Is.EqualTo(2));
                Assert.That(livingDocProject.HasProperties(), Is.True);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        // History...

        [Test]
        public void LivingDocConverter_MergeHistory_WithRelativeHistoryPath_MergesHistory()
        {
            File.Copy(Path.Combine(Directory.GetCurrentDirectory(), "Samples", "History", "coffeeshop1.ndjson"), Path.Combine(relativeDirectory, "run1.ndjson"));

            var livingDocConverter = new LivingDocConverter();
            var livingDocProject = livingDocConverter.Convert(inputFilePath, "MyProjectTitle");
            livingDocConverter.MergeHistory(livingDocProject, relativeDirectoryName + "/run.ndjson");

            Assert.That(livingDocProject.History.Scenarios.Count, Is.EqualTo(1));
        }

        [Test]
        public void LivingDocConverter_MergeHistory_WithWildcardHistoryPath_MergesHistory()
        {
            // The README style "History/*.ndjson" configuration...
            File.Copy(Path.Combine(Directory.GetCurrentDirectory(), "Samples", "History", "coffeeshop1.ndjson"), Path.Combine(relativeDirectory, "run1.ndjson"));

            var livingDocConverter = new LivingDocConverter();
            var livingDocProject = livingDocConverter.Convert(inputFilePath, "MyProjectTitle");
            livingDocConverter.MergeHistory(livingDocProject, relativeDirectoryName + "/*.ndjson");

            Assert.That(livingDocProject.History.Scenarios.Count, Is.EqualTo(1));
        }
    }
}
