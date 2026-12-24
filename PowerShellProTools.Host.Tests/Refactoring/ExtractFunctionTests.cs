using PowerShellProTools.Host.Refactoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;

namespace PowerShellProTools.Host.Tests.Refactoring
{
    public class ExtractFunctionTests
    {
        [Fact]
        public void ShouldExtractFunction()
        {
            var textEditorState = new TextEditorState
            {
                Content = "$Variable = 'test'\r\n$MyOtherVariable = 123\r\nStart-Process $Variable\r\n$MyVariable",
                FileName = "C:\\MyFile.ps1",
                SelectionStart = new TextPosition
                {
                    Line = 2,
                    Character = 0
                },
                SelectionEnd = new TextPosition
                {
                    Line = 2,
                    Character = 23
                }
            };

            var result = RefactorService.Refactor(new RefactorRequest
            {
                EditorState = textEditorState,
                Properties = new List<RefactoringProperty>
                {
                    new RefactoringProperty { Type = RefactorProperty.Name, Value = "Start-Function" }
                },
                Type = RefactorType.ExtractFunction
            });
            Assert.Equal("function Start-Function\r\n{\r\n    param(\r\n        $Variable\r\n    )\r\n\r\n    Start-Process $Variable\r\n}\r\n", result.Last().Content);
            Assert.Equal(TextEditType.Replace, result.Last().Type);
            Assert.Equal("C:\\MyFile.ps1", result.Last().FileName);
            Assert.Equal(2, result.Last().Start.Line);
            Assert.Equal(0, result.Last().Start.Character);
            Assert.Equal(2, result.Last().End.Line);
            Assert.Equal(23, result.Last().End.Character);
        }

        [Fact]
        public void ShouldExtractFunctionWithoutParameters()
        {
            var textEditorState = new TextEditorState
            {
                Content = "$Variable = 'test'\r\nStart-Process\r\n$MyVariable",
                FileName = "C:\\MyFile.ps1",
                SelectionStart = new TextPosition
                {
                    Line = 1,
                    Character = 0
                },
                SelectionEnd = new TextPosition
                {
                    Line = 1,
                    Character = 12
                }
            };

            var result = RefactorService.Refactor(new RefactorRequest
            {
                EditorState = textEditorState,
                Properties = new List<RefactoringProperty>
                {
                    new RefactoringProperty { Type = RefactorProperty.Name, Value = "Start-Function" }
                },
                Type = RefactorType.ExtractFunction
            });
            Assert.Equal("function Start-Function\r\n{\r\n    Start-Process\r\n}\r\n", result.Last().Content);
            Assert.Equal(TextEditType.Replace, result.Last().Type);
            Assert.Equal("C:\\MyFile.ps1", result.Last().FileName);
            Assert.Equal(1, result.Last().Start.Line);
            Assert.Equal(0, result.Last().Start.Character);
            Assert.Equal(1, result.Last().End.Line);
            Assert.Equal(13, result.Last().End.Character);
        }

        [Fact]
        public void ShouldExtractIndentedFunctionWithReadBeforeWriteParameters()
        {
            var content = "    if($ParamSet -eq 'Name') {\r\n" +
                          "        $Filter = \"`$_.DisplayName -like '$CurrentApp'\"\r\n" +
                          "    } elseif($ParamSet -eq 'GUID') {\r\n" +
                          "        # format GUID as brackets w/ hyphens\r\n" +
                          "        $CurrentApp = $CurrentApp.ToString('b')\r\n" +
                          "        $Filter = \"`$_.PSChildName -eq '$($CurrentApp.ToString('b'))'\"\r\n" +
                          "    }\r\n" +
                          "\r\n" +
                          "    if($Version) {\r\n" +
                          "        $Filter += \" -and [version]'$Version' -ge `$_.DisplayVersion\"\r\n" +
                          "    }\r\n" +
                          "\r\n" +
                          "    $Filter += \" -and `$_.UninstallString -ne `$null\"\r\n" +
                          "    $FilterScript = [scriptblock]::Create($Filter)\r\n" +
                          "\r\n" +
                          "    $Results = @(Get-ItemProperty -Path $RegKeys | Where-Object -FilterScript $FilterScript)\r\n" +
                          "\r\n" +
                          "    log \"Found $($Results.Count) applications matching $CurrentApp $Version\"";

            var textEditorState = new TextEditorState
            {
                Content = content,
                FileName = "C:\\MyFile.ps1",
                SelectionStart = new TextPosition
                {
                    Line = 0,
                    Character = 0
                },
                SelectionEnd = new TextPosition
                {
                    Line = 17,
                    Character = 72
                }
            };

            var result = RefactorService.Refactor(new RefactorRequest
            {
                EditorState = textEditorState,
                Properties = new List<RefactoringProperty>
                {
                    new RefactoringProperty { Type = RefactorProperty.Name, Value = "FuncName" }
                },
                Type = RefactorType.ExtractFunction
            });

            // The [version] cast belongs to the generated script. The outer $Version input is untyped.
            var expected = "    function FuncName\r\n" +
                           "    {\r\n" +
                           "        param(\r\n" +
                           "            [string]$ParamSet,\r\n" +
                           "            $CurrentApp,\r\n" +
                           "            $Version,\r\n" +
                           "            [string]$RegKeys\r\n" +
                           "        )\r\n" +
                           "\r\n" +
                           "        if($ParamSet -eq 'Name') {\r\n" +
                           "            $Filter = \"`$_.DisplayName -like '$CurrentApp'\"\r\n" +
                           "        } elseif($ParamSet -eq 'GUID') {\r\n" +
                           "            # format GUID as brackets w/ hyphens\r\n" +
                           "            $CurrentApp = $CurrentApp.ToString('b')\r\n" +
                           "            $Filter = \"`$_.PSChildName -eq '$($CurrentApp.ToString('b'))'\"\r\n" +
                           "        }\r\n" +
                           "\r\n" +
                           "        if($Version) {\r\n" +
                           "            $Filter += \" -and [version]'$Version' -ge `$_.DisplayVersion\"\r\n" +
                           "        }\r\n" +
                           "\r\n" +
                           "        $Filter += \" -and `$_.UninstallString -ne `$null\"\r\n" +
                           "        $FilterScript = [scriptblock]::Create($Filter)\r\n" +
                           "\r\n" +
                           "        $Results = @(Get-ItemProperty -Path $RegKeys | Where-Object -FilterScript $FilterScript)\r\n" +
                           "\r\n" +
                           "        log \"Found $($Results.Count) applications matching $CurrentApp $Version\"\r\n" +
                           "    }\r\n";

            Assert.Equal(expected, result.Last().Content);
            Assert.Equal(TextEditType.Replace, result.Last().Type);
            Assert.Equal("C:\\MyFile.ps1", result.Last().FileName);
            Assert.Equal(0, result.Last().Start.Line);
            Assert.Equal(0, result.Last().Start.Character);
            Assert.Equal(17, result.Last().End.Line);
            Assert.Equal(76, result.Last().End.Character);
            Assert.Equal(0, result.Last().Start.Index);
            Assert.Equal(content.Length, result.Last().End.Index);
        }

        [Fact]
        public void ShouldPreserveDirectCastAndTabIndentation()
        {
            const string before = "Write-Output 'before'\r\n";
            const string line = "\t[version]$x";
            var edit = ExtractLine(before + line + "\r\nWrite-Output 'after'", 1, 1, line.Length);

            Assert.Equal("\tfunction MyFunction\r\n" +
                         "\t{\r\n" +
                         "\t    param(\r\n" +
                         "\t        [version]$x\r\n" +
                         "\t    )\r\n" +
                         "\r\n" +
                         "\t    [version]$x\r\n" +
                         "\t}\r\n", edit.Content);
            Assert.Equal(1, edit.Start.Line);
            Assert.Equal(0, edit.Start.Character);
            Assert.Equal(before.Length, edit.Start.Index);
            Assert.Equal(1, edit.End.Line);
            Assert.Equal(line.Length, edit.End.Character);
            Assert.Equal(before.Length + line.Length, edit.End.Index);
        }

        [Fact]
        public void ShouldLeaveInlinePrefixOutsideReplacement()
        {
            const string prefix = "Write-Output 'before'; ";
            const string content = prefix + "Get-Date";
            var edit = ExtractLine(content, 0, prefix.Length, content.Length);

            Assert.Equal("function MyFunction\r\n{\r\n    Get-Date\r\n}\r\n", edit.Content);
            Assert.Equal(prefix.Length, edit.Start.Character);
            Assert.Equal(prefix.Length, edit.Start.Index);
            Assert.Equal(content.Length, edit.End.Character);
            Assert.Equal(content.Length, edit.End.Index);
        }

        private static TextEdit ExtractLine(string content, int line, int start, int end)
        {
            return Assert.Single(RefactorService.Refactor(new RefactorRequest
            {
                EditorState = new TextEditorState
                {
                    Content = content,
                    FileName = "C:\\MyFile.ps1",
                    SelectionStart = new TextPosition { Line = line, Character = start },
                    SelectionEnd = new TextPosition { Line = line, Character = end }
                },
                Properties = new List<RefactoringProperty>(),
                Type = RefactorType.ExtractFunction
            }));
        }
    }
}
