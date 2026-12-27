using PowerShellToolsPro.Packager.Config;
using System;
using System.Collections;
using System.IO;
using PowerShellToolsPro.Packager;
using Xunit;

namespace PowerShellToolsPro.Packager.Test
{
    public class ConfigDeserializerTests
    {
        [Fact]
        public void ShouldDeserializeListOfIgnoredModules()
        {
            var pathResolverMock = NSubstitute.Substitute.For<IPathResolver>();
            
            var deserializer = new ConfigDeserializer(pathResolverMock);

            var hashtable = new Hashtable();
            var bundle = new Hashtable();
            hashtable.Add("Bundle", bundle);

            bundle.Add("IgnoredModules", new[] { "1", "2" });

            var config = deserializer.Deserialize(hashtable);

            Assert.Equal(2, config.Bundle.IgnoredModules.Length);
        }

        [Fact]
        public void ShouldDeserializePowerShellArraysOfStrings()
        {
            var deserializer = new ConfigDeserializer(NSubstitute.Substitute.For<IPathResolver>());
            var table = new Hashtable
            {
                ["Package"] = new Hashtable { ["Resources"] = new object[] { "first file.txt", "second.txt" } },
                ["Bundle"] = new Hashtable { ["IgnoredModules"] = new object[] { "First", "Second", "First" } }
            };

            var config = deserializer.Deserialize(table);

            Assert.Equal(new[] { "first file.txt", "second.txt" }, config.Package.Resources);
            Assert.Equal(new[] { "First", "Second", "First" }, config.Bundle.IgnoredModules);
        }

        [Fact]
        public void ShouldRejectNonStringArrayElements()
        {
            var deserializer = new ConfigDeserializer(NSubstitute.Substitute.For<IPathResolver>());
            var table = new Hashtable
            {
                ["Package"] = new Hashtable { ["Resources"] = new object[] { "first.txt", 42 } }
            };

            var error = Assert.Throws<Exception>(() => deserializer.Deserialize(table));

            Assert.Contains("Failed to read 'Resources'", error.Message);
        }

        [Fact]
        public void ShouldDeserializeTimestampServer()
        {
            var pathResolverMock = NSubstitute.Substitute.For<IPathResolver>();

            var deserializer = new ConfigDeserializer(pathResolverMock);

            var hashtable = new Hashtable();
            var package = new Hashtable();
            hashtable.Add("Package", package);

            package.Add("TimestampServer", "http://timestamp.digicert.com");

            var config = deserializer.Deserialize(hashtable);

            Assert.Equal("http://timestamp.digicert.com", config.Package.TimestampServer);
        }

        [Fact]
        public void ShouldResolveRelativeRootAgainstWorkingDirectory()
        {
            var process = new PackageProcess();
            process.Config.Root = @"scripts\entry.ps1";

            new RootPathStage().Execute(process, null);

            Assert.Equal(Path.Combine(Environment.CurrentDirectory, @"scripts\entry.ps1"), process.Config.Root);
        }
    }


}
