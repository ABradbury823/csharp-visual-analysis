# C# Visual Analysis — Architecture Summary

## Project Structure
- **Analyzer** (.NET 9 / .NET Framework 4.8) — Roslyn-based syntax analysis
- **CSharpVisualizerExtension** (.NET Framework 4.8) — VS Extension with WPF UI

## Completed Phases
1. **Phase 1:** Model layer (TypeData, MemberData, RelationshipData)
2. **Phase 2:** Namespace & base type extraction from syntax trees
3. **Phase 3:** Relationship resolution (inheritance, implementation, dependency)
4. **Phase 4:** Service layer integration (ProjectAnalyzerService)
5. **Phase 5:** Canvas-based layout with tiered positioning
6. **Phase 6:** Arrow rendering for relationships

## Key Architecture Decisions
- **Syntax-only analysis** (no SemanticModel) — sufficient for single-project scope
- **RelationshipResolver** is internal to SyntaxAnalyzer, exposed via `ResolveRelationships(AnalysisResult)`
- **Relationships resolved once** after all files analyzed (not per-file)
- **Extractor pattern** for relationship extraction (ClassRelationshipExtractor, StructRelationshipExtractor, InterfaceRelationshipExtractor) inheriting from RelationshipExtractorBase<T>
- **TypeReferenceCollector** — shared static helper for member type scanning
- **TypeNameResolver** — resolves simple/FQN type names, handles generics
- **RelationshipArrow** — static helper drawing directly on parent Canvas (no nested canvases)
- **RelationshipArrowRenderer** — static helper for connection side selection and rendering
- **Dynamic layout** — boxes measured first, then column widths/row heights calculated from content
- **Z-order** via Panel.SetZIndex(-1) on arrows so boxes render on top