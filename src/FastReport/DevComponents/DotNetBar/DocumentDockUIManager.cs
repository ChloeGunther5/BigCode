System.NullReferenceException: 未将对象引用设置到对象的实例。
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.ConditionalExpressionBuilder.ChildInfo.Create(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.ConditionalExpressionBuilder.TryBuild(AnalyzeContext context)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.TryBuildConditionalExpression(AnalyzeContext context)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(CodeNode node)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.AnalyzeRange(CodeNode rootNode, OffsetRange range)
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.AnalyzeAll()
   在 Reflector.Disassembler.TranslatorBase.ExitAnalyzer.Analyze(NewTranslator translator)
   在 Reflector.Disassembler.NewTranslator.TranslateMethodDeclaration(IMethodDeclaration mD, IMethodBody mB)
   在 Reflector.Disassembler.Disassembler.TransformMethodDeclaration(IMethodDeclaration value)
   在 Reflector.CodeModel.Visitor.Transformer.TransformMethodDeclarationCollection(IMethodDeclarationCollection methods)
   在 Reflector.Disassembler.Disassembler.TransformTypeDeclaration(ITypeDeclaration value)
   在 Reflector.Application.Translator.TranslateTypeDeclaration(ITypeDeclaration value, Boolean memberDeclarationList, Boolean methodDeclarationBody)
   在 Reflector.Application.ExportSource.CodeFile.WriteToOutput(ILanguageWriterConfiguration configuration, ILanguage language, ITranslator disassembler)
namespace FastReport.DevComponents.DotNetBar
{
}

