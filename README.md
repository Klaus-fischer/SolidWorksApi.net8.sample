# Example HowTo run a .net8 dll in solidworks.
### ProjectFile 

The ProjectFile.csproj must contain the following:

```xml
<PropertyGroup>
    <TargetFramework>net8.0-windows</TargetFramework>
    ...
    <EnableComHosting>true</EnableComHosting>
    ...
</PropertyGroup>
```
### HowTo

Write your project as Solidworks require it. Don't forget the `[[Guid("..."), ComVisible(true)]]`

After compiling you get at least two libraries:
* `yourFancyProjectname.dll`
* `yourFanceProjectname.comhost.dll`

The comhost.dll does the magic for COM hosting for you.

This dll must be registered with `regsvr32 "yourFancyProjectname.comhost.dll"` as Admin for sure.

To undo the registration execute: `regsvr32 /U "yourFancyProjectname.comhost.dll"` 

### See

[Install.bat](Bootloader/Install.bat)
[Unistall.bat](Bootloader/Unistall.bat)

### Deployment using WiX Setup

If you use WiX toolset (I use Version 3) you can automate the registration by adding the component like this:

```xml
<File Name="yourFancyProjectname.comhost.dll" SelfRegCost="1"/>
```

You need admin rights for installation, but I think thats clear.
