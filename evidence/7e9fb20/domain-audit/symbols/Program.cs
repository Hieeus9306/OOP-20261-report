using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static System.Console;
using System.Reflection;
var root=Path.GetFullPath(args[0]);
var libs=Path.GetFullPath(args[1]);
var baseRefs=((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Where(p=>!p.Contains("CodeAnalysis") && !p.EndsWith("Audit.dll"))
    .Concat(Directory.GetFiles(libs,"*.dll").Where(p=>Path.GetFileName(p).StartsWith("GoatDuel.") || new[]{"GodotSharp","KeraLua","Microsoft.Data.Sqlite","SQLitePCLRaw.core"}.Contains(Path.GetFileNameWithoutExtension(p))))
    .Distinct().Select(p=>MetadataReference.CreateFromFile(p)).ToArray();
int total=0, missed=0, projects=0;
foreach(var dir in Directory.GetDirectories(root).OrderBy(d=>d)){
 var name=Path.GetFileName(dir);
 var files=Directory.EnumerateFiles(dir,"*.cs",SearchOption.AllDirectories)
   .Where(f=>!f.Split(Path.DirectorySeparatorChar).Any(p=>p is "obj" or "bin" or ".godot")).Order().ToList();
 if(files.Count==0)continue;
 projects++;
 var trees=files.Select(f=>CSharpSyntaxTree.ParseText(File.ReadAllText(f),path:Path.GetRelativePath(root,f))).ToList();
 var usings=CSharpSyntaxTree.ParseText("global using System; global using System.Collections.Generic; global using System.IO; global using System.Linq; global using System.Net.Http; global using System.Threading; global using System.Threading.Tasks;");
 var comp=CSharpCompilation.Create(name,trees.Append(usings),baseRefs.Where(p=>Path.GetFileNameWithoutExtension(p.FilePath)!=name),
  new CSharpCompilationOptions(name.EndsWith(".Console")?OutputKind.ConsoleApplication:OutputKind.DynamicallyLinkedLibrary,concurrentBuild:false,nullableContextOptions:NullableContextOptions.Enable));
 var models=trees.Select(t=>comp.GetSemanticModel(t)).ToList();
 var declarations=new Dictionary<ISymbol,MethodDeclarationSyntax>(SymbolEqualityComparer.Default);
 foreach(var model in models){
   foreach(var m in model.SyntaxTree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Where(n=>n.Modifiers.Any(SyntaxKind.PrivateKeyword)))
     if(model.GetDeclaredSymbol(m) is IMethodSymbol method)declarations[method.OriginalDefinition]=m;
 }
 var names=declarations.Keys.Select(d=>d.Name).ToHashSet();
 var seen=new HashSet<ISymbol>(SymbolEqualityComparer.Default);
 foreach(var model in models){
  foreach(var expr in model.SyntaxTree.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>().Where(t=>names.Contains(t.Identifier.ValueText))){
   if(model.GetSymbolInfo(expr).Symbol is not IMethodSymbol target)continue;
   var id=(target.ReducedFrom??target).OriginalDefinition;
   if(!declarations.TryGetValue(id,out var decl))continue;
   if(decl.SyntaxTree==expr.SyntaxTree && decl.Span.Contains(expr.Span))continue;
   if(expr.Ancestors().OfType<InvocationExpressionSyntax>().Any(i=>i.Expression is IdentifierNameSyntax ident && ident.Identifier.Text=="nameof"))continue;
   seen.Add(id);
  }
 }
 WriteLine($"{name} files={files.Count} private={declarations.Count} referenced={seen.Count}");
 foreach(var (key,m) in declarations.Where(pair=>!seen.Contains(pair.Key)))
   WriteLine($"UNRESOLVED {m.SyntaxTree.FilePath.Replace('\\','/')}:{m.GetLocation().GetLineSpan().StartLinePosition.Line+1} {key.ToDisplayString()}");
 total+=declarations.Count; missed+=declarations.Count-seen.Count;
 GC.Collect(2,GCCollectionMode.Optimized,false);
}
WriteLine($"Roslyn {typeof(CSharpSyntaxTree).Assembly.GetName().Version} projects={projects} private={total} referenced={total-missed} unresolved={missed}");
