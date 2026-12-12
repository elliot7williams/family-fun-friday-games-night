# Checkbox and radio value regression

Build Lea.Engine in Release. Compile EmptyValueRegression.cs as a standalone
.NET Framework console program referencing the built Lea.Engine.dll, with that
DLL beside the resulting executable. Run it with the absolute path to
empty-values.html.

On the base revision, the two explicitly empty values fail while all four
missing/custom cases pass. With the fix, all six pass. This tests parsed form
fields only; it does not qualify the complete Firespider runtime or SDK.
