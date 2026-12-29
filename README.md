# UX/UI branch


## MyHarness.slnx 
= A solution is a file that lists projects that belong together, so you can open and build them all at once
## MyHarness.Core
= code that other projects use and that can't run by itself
## MyHarness.Cli
= program that runs in the terminal
## MyHarness.App
= avalonian desktop app. MVVM is a way of keeping how the screen looks separate from the logic behind it.

## Artifacts 
= here we store all our output and eveything so that it doesnt flood our git

## Directiry.Build.props

=Directory.Build.props, a settings file that applies to every project in the folder. The option sends all build output to one artifacts folder.





## Building the start  :
dotnet new sln -n MyHarness
dotnet new classlib -n MyHarness.Core
dotnet new console -n MyHarness.Cli
dotnet new avalonia.mvvm -n MyHarness.App

make the Avalonia app use .NET 11 like the others
sed -i '' 's|<TargetFramework>.*</TargetFramework>|<TargetFramework>net11.0</TargetFramework>|' MyHarness.App/MyHarness.App.csproj

dotnet sln add MyHarness.Core MyHarness.Cli MyHarness.App
dotnet add MyHarness.Cli reference MyHarness.Core
dotnet add MyHarness.App reference MyHarness.Core








