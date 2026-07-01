# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [Acme.App.csproj](#acmeappcsproj)
  - [D:\Software\Acme-WinUI\src\Acme.App.Maui\Acme.App.Maui.csproj](#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj)
  - [D:\Software\Acme-WinUI\src\Acme.App.Wpf\Acme.App.Wpf.csproj](#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj)
  - [D:\Software\Acme-WinUI\src\Acme.Core\Acme.Core.csproj](#d:softwareacme-winuisrcacmecoreacmecorecsproj)
  - [D:\Software\Acme-WinUI\src\Acme.Infrastructure\Acme.Infrastructure.csproj](#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj)
  - [D:\Software\Acme-WinUI\tests\Acme.Core.Tests\Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 6 | All require upgrade |
| Total NuGet Packages | 21 | 4 need upgrade |
| Total Code Files | 44 |  |
| Total Code Files with Incidents | 32 |  |
| Total Lines of Code | 1175 |  |
| Total Number of Issues | 180 |  |
| Estimated LOC to modify | 170+ | at least 14.5% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [Acme.App.csproj](#acmeappcsproj) | net8.0-windows10.0.26100.0 | 🟢 Low | 1 | 8 | 0 | 8+ | WinForms, Sdk Style = True |
| [D:\Software\Acme-WinUI\src\Acme.App.Maui\Acme.App.Maui.csproj](#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj) | net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0 | 🟢 Low | 0 | 88 | 0 | 88+ | DotNetCoreApp, Sdk Style = True |
| [D:\Software\Acme-WinUI\src\Acme.App.Wpf\Acme.App.Wpf.csproj](#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj) | net8.0-windows | 🟡 Medium | 2 | 73 | 0 | 73+ | Wpf, Sdk Style = True |
| [D:\Software\Acme-WinUI\src\Acme.Core\Acme.Core.csproj](#d:softwareacme-winuisrcacmecoreacmecorecsproj) | net8.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [D:\Software\Acme-WinUI\src\Acme.Infrastructure\Acme.Infrastructure.csproj](#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj) | net8.0 | 🟢 Low | 0 | 1 | 0 | 1+ | ClassLibrary, Sdk Style = True |
| [D:\Software\Acme-WinUI\tests\Acme.Core.Tests\Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj) | net8.0-windows10.0.26100.0 | 🟢 Low | 1 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 17 | 81.0% |
| ⚠️ Incompatible | 4 | 19.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***21*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 66 | High - Require code changes |
| 🟡 Source Incompatible | 90 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 14 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1254 |  |
| ***Total APIs Analyzed*** | ***1424*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| AutoMapper | 16.1.1 |  | [Acme.Infrastructure.csproj](#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj) | ✅Compatible |
| BusyIndicators | 2.1.3 |  | [Acme.App.Wpf.csproj](#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj) | ⚠️NuGet package is incompatible |
| CommunityToolkit.Diagnostics | 8.4.2 |  | [Acme.Core.csproj](#d:softwareacme-winuisrcacmecoreacmecorecsproj)<br/>[Acme.Infrastructure.csproj](#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj) | ✅Compatible |
| CommunityToolkit.Mvvm | 8.4.2 |  | [Acme.App.csproj](#acmeappcsproj)<br/>[Acme.Core.csproj](#d:softwareacme-winuisrcacmecoreacmecorecsproj) | ✅Compatible |
| coverlet.collector | 10.0.1 |  | [Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 10.0.9 |  | [Acme.App.csproj](#acmeappcsproj)<br/>[Acme.App.Wpf.csproj](#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.9 |  | [Acme.Core.csproj](#d:softwareacme-winuisrcacmecoreacmecorecsproj)<br/>[Acme.Infrastructure.csproj](#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Http | 10.0.9 |  | [Acme.Infrastructure.csproj](#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 10.0.9 |  | [Acme.Core.csproj](#d:softwareacme-winuisrcacmecoreacmecorecsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Debug | 10.0.9 |  | [Acme.App.csproj](#acmeappcsproj)<br/>[Acme.App.Maui.csproj](#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj)<br/>[Acme.App.Wpf.csproj](#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj)<br/>[Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj) | ✅Compatible |
| Microsoft.Maui.Controls | 10.0.80 |  | [Acme.App.Maui.csproj](#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj) | ✅Compatible |
| Microsoft.Maui.Controls.Compatibility | 10.0.80 |  | [Acme.App.Maui.csproj](#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj) | ✅Compatible |
| Microsoft.NET.Test.Sdk | 18.7.0 |  | [Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj) | ✅Compatible |
| Microsoft.Windows.SDK.BuildTools | 10.0.28000.2270 |  | [Acme.App.csproj](#acmeappcsproj) | ✅Compatible |
| Microsoft.WindowsAppSDK | 2.2.0 |  | [Acme.App.csproj](#acmeappcsproj) | ✅Compatible |
| Microsoft.Xaml.Behaviors.WinUI.Managed | 3.0.1 |  | [Acme.App.csproj](#acmeappcsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Xaml.Behaviors.Wpf | 1.1.142 | 1.1.39 | [Acme.App.Wpf.csproj](#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj) | ⚠️NuGet package is incompatible |
| Moq | 4.20.72 |  | [Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj) | ✅Compatible |
| Newtonsoft.Json | 13.0.4 |  | [Acme.Infrastructure.csproj](#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj) | ✅Compatible |
| xunit | 2.9.3 |  | [Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj) | ⚠️NuGet package is deprecated |
| xunit.runner.visualstudio | 3.1.5 |  | [Acme.Core.Tests.csproj](#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| WPF (Windows Presentation Foundation) | 18 | 10.6% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:Microsoft.Maui.Controls.BindingMode | 20 | 11.8% | Source Incompatible |
| T:System.Uri | 8 | 4.7% | Behavioral Change |
| T:System.Windows.Visibility | 8 | 4.7% | Binary Incompatible |
| T:System.Windows.Window | 6 | 3.5% | Binary Incompatible |
| T:Microsoft.Maui.Controls.Xaml.Extensions | 5 | 2.9% | Source Incompatible |
| T:Microsoft.Maui.Hosting.MauiApp | 5 | 2.9% | Source Incompatible |
| M:System.Uri.#ctor(System.String) | 4 | 2.4% | Behavioral Change |
| M:Microsoft.Maui.Controls.ResourceDictionary.#ctor | 4 | 2.4% | Source Incompatible |
| P:System.Windows.FrameworkElement.DataContext | 4 | 2.4% | Binary Incompatible |
| F:Microsoft.Maui.Controls.BindingMode.TwoWay | 3 | 1.8% | Source Incompatible |
| F:Microsoft.Maui.Controls.BindingMode.OneWayToSource | 3 | 1.8% | Source Incompatible |
| T:Microsoft.Maui.Controls.Page | 3 | 1.8% | Source Incompatible |
| P:Microsoft.Maui.Controls.Application.MainPage | 3 | 1.8% | Source Incompatible |
| T:Microsoft.Maui.Controls.Application | 3 | 1.8% | Source Incompatible |
| M:Microsoft.Maui.Controls.Application.#ctor | 3 | 1.8% | Source Incompatible |
| T:Microsoft.Maui.Hosting.MauiAppBuilder | 3 | 1.8% | Source Incompatible |
| T:System.Windows.Application | 3 | 1.8% | Binary Incompatible |
| T:System.Windows.Data.IValueConverter | 3 | 1.8% | Binary Incompatible |
| M:System.TimeSpan.FromSeconds(System.Double) | 2 | 1.2% | Source Incompatible |
| F:Microsoft.Maui.Controls.BindingMode.Default | 2 | 1.2% | Source Incompatible |
| P:Microsoft.Maui.Controls.BindableProperty.DefaultBindingMode | 2 | 1.2% | Source Incompatible |
| T:Microsoft.Maui.Controls.ResourceDictionary | 2 | 1.2% | Source Incompatible |
| M:Microsoft.Maui.Controls.Shell.#ctor | 2 | 1.2% | Source Incompatible |
| E:Microsoft.Maui.Controls.VisualElement.Loaded | 2 | 1.2% | Source Incompatible |
| M:Microsoft.Maui.Controls.ContentPage.#ctor | 2 | 1.2% | Source Incompatible |
| P:Microsoft.Maui.Hosting.MauiAppBuilder.Services | 2 | 1.2% | Source Incompatible |
| T:Microsoft.Maui.Hosting.FontCollectionExtensions | 2 | 1.2% | Source Incompatible |
| T:Microsoft.Maui.Hosting.IFontCollection | 2 | 1.2% | Source Incompatible |
| M:Microsoft.Maui.Hosting.FontCollectionExtensions.AddFont(Microsoft.Maui.Hosting.IFontCollection,System.String,System.String) | 2 | 1.2% | Source Incompatible |
| T:System.Windows.Controls.ListView | 2 | 1.2% | Binary Incompatible |
| M:System.Windows.Application.LoadComponent(System.Object,System.Uri) | 2 | 1.2% | Binary Incompatible |
| M:System.Uri.#ctor(System.String,System.UriKind) | 2 | 1.2% | Behavioral Change |
| M:System.Windows.Controls.Page.#ctor | 2 | 1.2% | Binary Incompatible |
| F:System.Windows.Visibility.Visible | 2 | 1.2% | Binary Incompatible |
| F:System.Windows.Visibility.Collapsed | 2 | 1.2% | Binary Incompatible |
| T:System.Windows.DependencyProperty | 2 | 1.2% | Binary Incompatible |
| F:System.Windows.DependencyProperty.UnsetValue | 2 | 1.2% | Binary Incompatible |
| T:System.Windows.StartupEventHandler | 2 | 1.2% | Binary Incompatible |
| T:System.Windows.StartupEventArgs | 2 | 1.2% | Binary Incompatible |
| P:System.Windows.Application.MainWindow | 2 | 1.2% | Binary Incompatible |
| P:System.Windows.Controls.ContentControl.Content | 2 | 1.2% | Binary Incompatible |
| M:System.Windows.Application.#ctor | 2 | 1.2% | Binary Incompatible |
| T:Microsoft.Maui.Controls.BindableProperty | 1 | 0.6% | Source Incompatible |
| M:Microsoft.Maui.Controls.Page.DisplayAlert(System.String,System.String,System.String) | 1 | 0.6% | Source Incompatible |
| P:Microsoft.Maui.Controls.Application.Current | 1 | 0.6% | Source Incompatible |
| T:Microsoft.Maui.Controls.Shell | 1 | 0.6% | Source Incompatible |
| P:Microsoft.Maui.Controls.BindableObject.BindingContext | 1 | 0.6% | Source Incompatible |
| T:Microsoft.Maui.Controls.ContentPage | 1 | 0.6% | Source Incompatible |
| M:Microsoft.Maui.Hosting.MauiAppBuilder.Build | 1 | 0.6% | Source Incompatible |
| P:Microsoft.Maui.Hosting.MauiAppBuilder.Logging | 1 | 0.6% | Source Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Acme.App.csproj</b><br/><small>net8.0-windows10.0.26100.0</small>"]
    P2["<b>📦&nbsp;Acme.Core.csproj</b><br/><small>net8.0</small>"]
    P3["<b>📦&nbsp;Acme.Infrastructure.csproj</b><br/><small>net8.0</small>"]
    P4["<b>📦&nbsp;Acme.Core.Tests.csproj</b><br/><small>net8.0-windows10.0.26100.0</small>"]
    P5["<b>📦&nbsp;Acme.App.Wpf.csproj</b><br/><small>net8.0-windows</small>"]
    P6["<b>📦&nbsp;Acme.App.Maui.csproj</b><br/><small>net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0</small>"]
    P1 --> P3
    P3 --> P2
    P4 --> P2
    P5 --> P3
    P6 --> P3
    click P1 "#acmeappcsproj"
    click P2 "#d:softwareacme-winuisrcacmecoreacmecorecsproj"
    click P3 "#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj"
    click P4 "#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj"
    click P5 "#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj"
    click P6 "#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj"

```

## Project Details

<a id="acmeappcsproj"></a>
### Acme.App.csproj

#### Project Info

- **Current Target Framework:** net8.0-windows10.0.26100.0
- **Proposed Target Framework:** net10.0-windows10.0.26100.0
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 21
- **Number of Files with Incidents**: 5
- **Lines of Code**: 353
- **Estimated LOC to modify**: 8+ (at least 2.3% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Acme.App.csproj"]
        MAIN["<b>📦&nbsp;Acme.App.csproj</b><br/><small>net8.0-windows10.0.26100.0</small>"]
        click MAIN "#acmeappcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P3["<b>📦&nbsp;Acme.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        click P3 "#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj"
    end
    MAIN --> P3

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 1 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 7 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 404 |  |
| ***Total APIs Analyzed*** | ***412*** |  |

<a id="d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj"></a>
### D:\Software\Acme-WinUI\src\Acme.App.Maui\Acme.App.Maui.csproj

#### Project Info

- **Current Target Framework:** net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0
- **Proposed Target Framework:** net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0;net10.0-windows
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 13
- **Number of Files with Incidents**: 13
- **Lines of Code**: 215
- **Estimated LOC to modify**: 88+ (at least 40.9% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Acme.App.Maui.csproj"]
        MAIN["<b>📦&nbsp;Acme.App.Maui.csproj</b><br/><small>net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0</small>"]
        click MAIN "#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj"
    end
    subgraph downstream["Dependencies (1"]
        P3["<b>📦&nbsp;Acme.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        click P3 "#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj"
    end
    MAIN --> P3

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 88 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 96 |  |
| ***Total APIs Analyzed*** | ***184*** |  |

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Extensions.Logging.Debug | Explicit | 10.0.9 |  | ✅Compatible |
| Microsoft.Maui.Controls | Explicit | 10.0.80 |  | ✅Compatible |
| Microsoft.Maui.Controls.Compatibility | Explicit | 10.0.80 |  | ✅Compatible |

<a id="d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj"></a>
### D:\Software\Acme-WinUI\src\Acme.App.Wpf\Acme.App.Wpf.csproj

#### Project Info

- **Current Target Framework:** net8.0-windows
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** Wpf
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 7
- **Number of Files with Incidents**: 10
- **Lines of Code**: 190
- **Estimated LOC to modify**: 73+ (at least 38.4% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Acme.App.Wpf.csproj"]
        MAIN["<b>📦&nbsp;Acme.App.Wpf.csproj</b><br/><small>net8.0-windows</small>"]
        click MAIN "#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P3["<b>📦&nbsp;Acme.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        click P3 "#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj"
    end
    MAIN --> P3

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 65 | High - Require code changes |
| 🟡 Source Incompatible | 1 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 7 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 229 |  |
| ***Total APIs Analyzed*** | ***302*** |  |

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| BusyIndicators | Explicit | 2.1.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.Extensions.DependencyInjection | Explicit | 10.0.9 |  | ✅Compatible |
| Microsoft.Extensions.Logging.Debug | Explicit | 10.0.9 |  | ✅Compatible |
| Microsoft.Xaml.Behaviors.Wpf | Explicit | 1.1.142 | 1.1.39 | ⚠️NuGet package is incompatible |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| WPF (Windows Presentation Foundation) | 18 | 24.7% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |

<a id="d:softwareacme-winuisrcacmecoreacmecorecsproj"></a>
### D:\Software\Acme-WinUI\src\Acme.Core\Acme.Core.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 2
- **Number of Files**: 9
- **Number of Files with Incidents**: 1
- **Lines of Code**: 203
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P3["<b>📦&nbsp;Acme.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        P4["<b>📦&nbsp;Acme.Core.Tests.csproj</b><br/><small>net8.0-windows10.0.26100.0</small>"]
        click P3 "#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj"
        click P4 "#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj"
    end
    subgraph current["Acme.Core.csproj"]
        MAIN["<b>📦&nbsp;Acme.Core.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#d:softwareacme-winuisrcacmecoreacmecorecsproj"
    end
    P3 --> MAIN
    P4 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 308 |  |
| ***Total APIs Analyzed*** | ***308*** |  |

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| CommunityToolkit.Diagnostics | Explicit | 8.4.2 |  | ✅Compatible |
| CommunityToolkit.Mvvm | Explicit | 8.4.2 |  | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | Explicit | 10.0.9 |  | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | Explicit | 10.0.9 |  | ✅Compatible |

<a id="d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj"></a>
### D:\Software\Acme-WinUI\src\Acme.Infrastructure\Acme.Infrastructure.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 3
- **Number of Files**: 8
- **Number of Files with Incidents**: 2
- **Lines of Code**: 183
- **Estimated LOC to modify**: 1+ (at least 0.5% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (3)"]
        P1["<b>📦&nbsp;Acme.App.csproj</b><br/><small>net8.0-windows10.0.26100.0</small>"]
        P5["<b>📦&nbsp;Acme.App.Wpf.csproj</b><br/><small>net8.0-windows</small>"]
        P6["<b>📦&nbsp;Acme.App.Maui.csproj</b><br/><small>net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0</small>"]
        click P1 "#acmeappcsproj"
        click P5 "#d:softwareacme-winuisrcacmeappwpfacmeappwpfcsproj"
        click P6 "#d:softwareacme-winuisrcacmeappmauiacmeappmauicsproj"
    end
    subgraph current["Acme.Infrastructure.csproj"]
        MAIN["<b>📦&nbsp;Acme.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#d:softwareacme-winuisrcacmeinfrastructureacmeinfrastructurecsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>📦&nbsp;Acme.Core.csproj</b><br/><small>net8.0</small>"]
        click P2 "#d:softwareacme-winuisrcacmecoreacmecorecsproj"
    end
    P1 --> MAIN
    P5 --> MAIN
    P6 --> MAIN
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 1 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 177 |  |
| ***Total APIs Analyzed*** | ***178*** |  |

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| AutoMapper | Explicit | 16.1.1 |  | ✅Compatible |
| CommunityToolkit.Diagnostics | Explicit | 8.4.2 |  | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | Explicit | 10.0.9 |  | ✅Compatible |
| Microsoft.Extensions.Http | Explicit | 10.0.9 |  | ✅Compatible |
| Newtonsoft.Json | Explicit | 13.0.4 |  | ✅Compatible |

<a id="d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj"></a>
### D:\Software\Acme-WinUI\tests\Acme.Core.Tests\Acme.Core.Tests.csproj

#### Project Info

- **Current Target Framework:** net8.0-windows10.0.26100.0
- **Proposed Target Framework:** net10.0--windows10.0.26100.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 3
- **Number of Files with Incidents**: 1
- **Lines of Code**: 31
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Acme.Core.Tests.csproj"]
        MAIN["<b>📦&nbsp;Acme.Core.Tests.csproj</b><br/><small>net8.0-windows10.0.26100.0</small>"]
        click MAIN "#d:softwareacme-winuitestsacmecoretestsacmecoretestscsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>📦&nbsp;Acme.Core.csproj</b><br/><small>net8.0</small>"]
        click P2 "#d:softwareacme-winuisrcacmecoreacmecorecsproj"
    end
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 40 |  |
| ***Total APIs Analyzed*** | ***40*** |  |

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| coverlet.collector | Explicit | 10.0.1 |  | ✅Compatible |
| Microsoft.Extensions.Logging.Debug | Explicit | 10.0.9 |  | ✅Compatible |
| Microsoft.NET.Test.Sdk | Explicit | 18.7.0 |  | ✅Compatible |
| Moq | Explicit | 4.20.72 |  | ✅Compatible |
| xunit | Explicit | 2.9.3 |  | ⚠️NuGet package is deprecated |
| xunit.runner.visualstudio | Explicit | 3.1.5 |  | ✅Compatible |

