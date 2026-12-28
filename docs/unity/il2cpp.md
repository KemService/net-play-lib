# IL2CPP and code stripping

The libraries read server JSON by reflection, which the linker cannot see. Stripping would remove members that are
needed at run time.

The package ships a `link.xml` that preserves:

- `NetPlayLibStandard` and `GameRelayClientStandard`
- the parts of `System` and `System.Configuration` that `HttpClient` creates by reflection

Unity does not read a `link.xml` from a package, so `Editor/LinkXmlProcessor.cs` passes it to the linker during the
build. You do not need to do anything.

If you copy the DLLs into `Assets` instead of using the package, also copy `link.xml` into `Assets`.

## Your own types

`link.xml` covers only the library. If you deserialize user data or game data into your own classes, preserve those
classes too, for example with `[UnityEngine.Scripting.Preserve]`.

## WebGL

WebGL is not supported.
