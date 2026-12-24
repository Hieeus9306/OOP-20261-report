using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static System.Console;
var root=Path.GetFullPath(args[0]);
var files=Directory.EnumerateFiles(root,"*.cs",SearchOption.AllDirectories).Where(f=>!f.Split(Path.DirectorySeparatorChar).Any(x=>x is "obj" or "bin" or ".godot")).OrderBy(x=>x).ToList();
var trees=files.Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f),path:Path.GetRelativePath(root,f))).ToList();
var nodes=trees.SelectMany(t=>t.GetRoot().DescendantNodes()).ToList();
var methods=nodes.OfType<MethodDeclarationSyntax>().ToList();
var ids=trees.SelectMany(t=>t.GetRoot().DescendantTokens()).Where(t=>t.IsKind(SyntaxKind.IdentifierToken)).GroupBy(t=>t.ValueText).ToDictionary(g=>g.Key,g=>g.Count());
string Loc(SyntaxNode n)=>n.SyntaxTree.FilePath.Replace('\\','/')+":"+(n.GetLocation().GetLineSpan().StartLinePosition.Line+1);
bool Mod(MethodDeclarationSyntax m, SyntaxKind k)=>m.Modifiers.Any(k);
var syntax=trees.SelectMany(t=>t.GetDiagnostics()).Where(d=>d.Severity==DiagnosticSeverity.Error).ToList();
WriteLine($"Roslyn {typeof(CSharpSyntaxTree).Assembly.GetName().Version} files={files.Count} errors={syntax.Count} methods={methods.Count}");
foreach(var d in syntax.Take(5))WriteLine(d);
var fields=nodes.OfType<FieldDeclarationSyntax>().Where(f=>f.Modifiers.Any(SyntaxKind.PrivateKeyword)&&!f.Modifiers.Any(SyntaxKind.ConstKeyword)&&!f.Modifiers.Any(SyntaxKind.StaticKeyword)).SelectMany(f=>f.Declaration.Variables).ToList();
var bad=fields.Where(v=>!Regex.IsMatch(v.Identifier.ValueText,"^_[a-z]")).ToList();
WriteLine($"private nonstatic nonconst fields={fields.Count} outside ^_[a-z]={bad.Count}");
foreach(var x in bad)WriteLine($"FIELD {Loc(x)} {x.Identifier}");
var overrides=methods.Where(m=>Mod(m,SyntaxKind.OverrideKeyword)).ToList();
var empty=overrides.Where(m=>m.Body?.Statements.Count==0).ToList();
WriteLine($"overrides={overrides.Count} empty_braces={empty.Count}");
foreach(var x in empty)WriteLine($"EMPTY {Loc(x)} {x.Identifier}");
var priv=methods.Where(m=>Mod(m,SyntaxKind.PrivateKeyword)).ToList();
var single=priv.Where(m=>ids[m.Identifier.ValueText]==1).ToList();
WriteLine($"private methods={priv.Count} identifier occurs once in src={single.Count}");
foreach(var x in single)WriteLine($"SINGLE {Loc(x)} {x.Identifier}");
var bodies=methods.Select(m=>(method:m, body:((SyntaxNode?)m.Body??m.ExpressionBody)?.DescendantTokens().Select(t=>t.Text).ToList())).Where(x=>x.body is {Count:>=50}).ToList();
var dup=bodies.GroupBy(x=>string.Join('\u001f',x.body!)).Where(gr=>gr.Count()>1).ToList();
WriteLine($"methods >=50 tokens={bodies.Count} groups same token body={dup.Count}");
foreach(var gr in dup)WriteLine($"DUP {gr.First().body!.Count} "+string.Join(" = ",gr.Select(y=>Loc(y.method)+" "+y.method.Identifier)));
foreach(var x in nodes.OfType<ClassDeclarationSyntax>().Where(t=>new[]{"GuiHumanController","ReplayController","AIController","DuelSession"}.Contains(t.Identifier.Text))){
 var ds=x.DescendantNodes().ToList();
 var risky=ds.Where(n=>n is CastExpressionSyntax||n.IsKind(SyntaxKind.AsExpression)||n.IsKind(SyntaxKind.IsExpression)||n is IsPatternExpressionSyntax).ToList();
 WriteLine($"Controller path {x.Identifier} raw is/as/cast={risky.Count} "+string.Join(", ",risky.Select(z=>z.ToString().Replace("\r","").Replace("\n",""))));
}

