# Building the package

For maintainers, or if you change the library source. You need the .NET SDK.

From the repository root:

```powershell
.\src\Unity\build.ps1
```

The script builds `src/DotNet/NetPlayLibStandard/NetPlayLibStandard.slnx` in Release and copies into
`com.kemservice.netplaylib/Runtime/Plugins`:

- `NetPlayLibStandard.dll` and its `.xml` documentation
- `GameRelayClientStandard.dll` and its `.xml`
- `System.Threading.Channels.dll`

`Newtonsoft.Json` is not copied: the package depends on `com.unity.nuget.newtonsoft-json`.

Commit the updated DLLs: projects that install from the git URL get what is committed.

The netstandard2.1 sources are separate from the .NET 10 sources in `src/DotNet/NetPlayLib`. A change to one does not
change the other.
