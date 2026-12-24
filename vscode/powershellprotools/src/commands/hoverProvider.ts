import * as vscode from 'vscode';
import { Container } from '../container';
import { TextEditorState } from '../types';

export class PowerShellHoverProvider {
    constructor() {
        vscode.languages.registerHoverProvider('powershell', {
            async provideHover(document, position, token) {
                if (document.lineAt(position.line).isEmptyOrWhitespace) return null;

                var editorState = new TextEditorState();
                editorState.content = document.getText()
                editorState.fileName = document.fileName
                editorState.documentEnd = {
                    Character: document.lineAt(document.lineCount - 1).range.end.character,
                    Line: document.lineCount - 1
                }

                editorState.selectionStart = {
                    Line: position.line,
                    Character: position.character
                };

                editorState.selectionEnd = editorState.selectionStart;

                const hover = await Container.PowerShellService.GetHover(editorState);
                const hovers = hover?.Markdown?.split('/n');
                if (!hovers?.some(text => text.trim())) return null;

                var ms = new vscode.MarkdownString('', true);
                ms.isTrusted = true;
                for(let textHover of hovers)
                {
                    ms.appendMarkdown(textHover);
                    ms.appendText("\r\n");
                }
                return new vscode.Hover(ms);
            }
        });
    }
}