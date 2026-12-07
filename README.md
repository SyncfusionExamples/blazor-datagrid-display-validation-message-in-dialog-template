# Blazor DataGrid - Display Validation Message in Dialog Template

## Overview

This sample demonstrates how to display validation messages in the Syncfusion [Blazor DataGrid](https://www.syncfusion.com/blazor-components/blazor-datagrid) add and edit dialog when a model property participates in validation but is not explicitly defined as a GridColumn. In dialog template editing scenarios, developers often include custom form fields or hidden model properties that require validation. This sample shows how validation feedback is surfaced within the dialog interface so users can correct invalid input before completing Create, Update, or Edit operations.

## Key Features

- Demonstrates validation handling within the Syncfusion Blazor DataGrid dialog editing workflow.
- Shows how validation messages are displayed when a model field is not represented as a GridColumn definition.
- Uses DataGrid add and edit dialogs to capture user input.
- Demonstrates model-based validation during CRUD operations.
- Provides a reference implementation for dialog template validation scenarios.
- Illustrates how validation feedback can be displayed for custom dialog fields outside the standard grid column configuration.
- Helps developers maintain consistent validation behavior across visible and non-visible data fields.
- Focuses specifically on validation message rendering during dialog-based editing operations.

## Prerequisites

* [.NET SDK 10.0](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) or later
* [Visual Studio 2026](https://visualstudio.microsoft.com/downloads/) or [Visual Studio Code](https://code.visualstudio.com/)

## How to run the project

**Visual Studio 2026**:

* Checkout this project to a location in your disk.
* Open the project (`Validation_GridDialogTemplate.csproj`) file.
* Restore the NuGet packages.
* Run the project.

**Visual Studio Code**:

* Clone or download this repository.
* Open the repository folder in Visual Studio Code.
* Open the integrated terminal.
* Ensure that you are in the repository root directory where the `Validation_GridDialogTemplate.csproj` file is located.
* Restore the project dependencies:

```bash
dotnet restore
```

* Run the application:

```bash
dotnet run
```

Open the URL displayed in the terminal after the application starts.

## Support and Feedback

- For general product questions, visit the [Syncfusion Community Forum](https://www.syncfusion.com/forums) or [Syncfusion Support](https://www.syncfusion.com/support).
- To report an issue specific to this sample, open a GitHub issue in this repository.
- For feature documentation, see the Syncfusion Blazor DataGrid Data Annotation and Validation documentation: https://help.syncfusion.com/grid-sdk/blazor/data-grid/data-annotation

## License

This is a Syncfusion sample project provided to demonstrate product usage. Review the [Syncfusion license terms](https://www.syncfusion.com/sales/pricing?category=ui-components) before using Syncfusion components in your own applications.
