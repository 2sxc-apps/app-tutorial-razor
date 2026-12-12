<img loading="lazy" src="app-icon.png" align="right" width="200px">

# Razor Tutorials for .net CMSs

> This is a [2sxc](https://2sxc.org) App for [DNN ☢️](https://www.dnnsoftware.com/) and [Oqtane 💧](https://www.oqtane.org/)

It contains around 500 snippets of code, which is executed when you look at it.
This guarantees that the code actually works.

You'll find a live, running copy of this tutorial on <https://go.2sxc.org/tut>.

You can also download the latest copy of this App directly from the [releases](./releases) and install it in a DNN with 2sxc, to play around with the code yourself.

| Aspect              | Status | Comments or Version                                                           |
| ------------------- | :----: | -------------------                                                           |
| 2sxc                | ✅     | requires 2sxc v21.00 as it demos the latest features                          |
| Dnn                 | ✅     | For v9.11.02+                                                                 |
| Oqtane              | ✅     | Requires v10.00+                                                              |
| No jQuery           | ✅     |                                                                               |
| Dnn Demo            | ✅     | See [Dnn Razor Tutorial](https://2sxc.org/dnn-tutorials/en/razor)             |
| Oqtane Demo         | ✅     | See [Oqtane Razor Tutorial](https://blazor-cms.org/oqtane-tutorials)          |
| Install Checklist   | ➖     | Just get from [releases](https://github.com/2sic/app-tutorial-razor/releases) |
| Source & License    | ✅     | included, ISC/MIT license                                                     |
| App Catalog         | ✅     | See [app catalog](https://2sxc.org/en/apps/app/dnn-razor-tutorial)            |
| Screenshots         | ✅     | See [app catalog](https://2sxc.org/en/apps/app/dnn-razor-tutorial)            |
| Best Practices      | ✅     | Uses v16.00 conventions                                                       |
| Bootstrap 3         | 🔳     | Tutorial examples only; not maintained as an app target                       |
| Bootstrap 4         | 🔳     | Tutorial examples only; not maintained as an app target                       |
| Bootstrap 5         | ✅     | The maintained and optimized app target                                       |

Bootstrap 3 and Bootstrap 4 snippets are intentionally retained as historical Koi examples. They are tutorial content, not supported runtime targets of the app, so they are excluded from the BS5-only app cleanup.

## Contribute

Feel free to contribute to this app, please just coordinate it w/iJungleboy.
Please follow the [guide](https://docs.2sxc.org/abyss/contribute/tutorials/index.html).

[//]: # (## Customize the App not needed, so commented out)

## History

### 2026-12-12

1. 2dm: update c# project App-Extension
1. 2dm: Remove all references to `GetCode` in the instructions
1. 2dm: Remove `IntroMoreDyn` from the models
1. 2dm: Remove variant `Dyn` from the accordion code

### 2026-12-11

1. 2rb: Remove the obsolete `pre12` tutorial variant after confirming that its 23 toolbar snippets had become duplicates of the `typed` snippets
1. 2rb: Remove the two related Pre-12 compatibility messages
1. 2rb: Remove `pre12` from the variant selector, app metadata, and tutorial configuration so no dead links or empty variant remain
1. 2dm: Minor improve readability of `Accordion Sections.cshtml`
1. 2dm: Replace helper code in toolbar-snippets to be properly typed - like `MyModel.Code("Sys").ToolbarHelpers.AutoShowAllToolbarsEnd();` is now `MyModel.Get<AppCode.Tutorial.Sys>().ToolbarHelpers.AutoShowAllToolbarsEnd();`
1. 2dm: Also replace helper code in query-snippets like `var viewCnf = MyModel.Code("Tutorial").ViewConfig;` with `var viewCnf = MyModel.Get<TutorialSectionEngine>().ViewConfig;`
1. 2dm: also helper code in image-snippets like `MyModel.Code("Tutorial").SetTabContents(...)` is now `MyModel.Get<TutorialSectionEngine>().SetTabContents(...)`
1. 2dm: Drop all `MyModel.Code(...)` usages
1. 2dm: Improve snippet-selection, use lower case `typed` for linux compatibility
1. 2dm: Drop `GetCode(...)` samples for Bootstrap5
1. 2dm: Improve hiding some comments in the output for code in AppCode
1. 2dm: Drop GetCode() for `RazorBladeVersion` service
1. 2dm: Drop GetCode() for `ImgDemoHelpers` service
1. 2dm: Drop some samples which differentiated between typed/strong, but are now the same
1. 2dm: Drop GetCode for TestHelpers
1. 2dm: Move the Razor reuse `ReturnObjects` helper into `AppCode` and remove another `GetCode(...)` usage
1. 2dm: Update the shared-code quick-reference sample to use its typed `AppCode` helper instead of `GetCode(...)`
1. 2dm: Add readmes for the `AppCode/Helpers`, `AppCode/Shared`, and `AppCode/Tut` folders
1. 2dm: Fix additional Razor partial path casing for Linux
1. 2dm: Change all references to shared files to use the AppCode
1. 2dm: Add `BuildProps` to avoid temporary `obj` build issues when working on the network

### 2026-12-10

1. 2rb: Migrate the remaining legacy Razor and Web API base classes to the typed APIs
1. 2rb: Update API controllers and examples across ADAM, block inspection, data, hybrid, Koi, RazorBlade, turnOn, toolbar, and Web API tutorials
1. 2rb: Add the generated `TutAdam` model and typed ADAM album and packshot samples
1. 2rb: Update the app metadata and supporting toolbar infrastructure for the migrated samples

### 2026-12-03

1. 2rb: Migrate the Razor tutorial collection to typed APIs
1. 2rb: Convert or rename the maintained snippets to the `.typed.cshtml` convention
1. 2rb: Remove obsolete dynamic duplicates where the typed tutorial replaces them
1. 2rb: Update tutorial selection, source display, tab infrastructure, metadata, and system-file casing for the new variant structure

### 2026-10-30

1. 2rb: Clarify that Bootstrap 3 and Bootstrap 4 snippets are retained tutorial content, while Bootstrap 5 is the only maintained app target

### 2026-10-09

1. 2rb: Correct partial paths and casing for Linux compatibility

### 2026-09-17

1. 2dm: Update system to use lower case for snippet file names

### 2026-05-20

1. 2dm/2rb: pushed odata tutorial update by 2rb which was dormant
1. 2dm: fix some toolbar buttons appearing on tabs when toolbar-demo-mode was enabled

### 2026-03-12

1. 2dm: Improve exception handling so a broken snip doesn't break the entire page (otherwise accordions are inside the last broken accordion)

### 2026-03-06

1. 2rb: Overworked Tabs on each View for new system
1. 2dm: Implemented the new `app.csproj` with better IntelliSense

### 2026-03-05

1. 2rb: Added `Number Slider (Basic)` and `Color Spectrum` input extensions to the Tutorial app.
2. 2rb: Added tutorials for both extensions in the new `Extensions` section.

## 2026-03-04

1. 2rb: removed tabs from tutorials `App Extensions` due to new system

### 2026-03-03

1. 2dm: regenerate models, now with TutorialSnippetAddOn
1. 2dm: introduce tabs with files from configuration instead of metadata in source
1. 2dm: migrate all add-on infos for `model`, `razormodel`, `datasource` to the new system

### 2025-11-16

1. 2dm: Improved sample with Template Delegates - added named tuples; much nicer

### 2025-09-18

1. 2dm: Added url protection to home and tutorial page, to stop crawlers from generating infinite urls
    1. If the home page has parameters, it will show a 404 since this is not expected
    1. If the tutorial page has a parameter with `=tut` it will show a 404 since this is not expected, it should always be `tut=...`

### v20 (2025-05+)

* Added Tutorials for [Static Assets Retrieval with App Query](https://2sxc.org/dnn-tutorials/en/razor/tut/data-app-assets)
  * Get Files via App Query
  * Get File via App Query
* Updated [URL Parameters Tutorials](https://2sxc.org/dnn-tutorials/en/razor/tut/code-link-parameters-modify)
  * Toggle()
  * Remove()
  * Filter()
  * Flush()
  * ContainsKey(Key)
  * Get(Key)
* Added Tutorials for [new Toolbar Features](https://2sxc.org/dnn-tutorials/en/razor/tut/ui-pickers-v20)
  * Tweak Notes
  * Audience Access
  * Edition Access/ Switching
* Extended User Service Tutorials with [App Query Fetching](https://2sxc.org/dnn-tutorials/en/razor/tut/get-users-appquery)
  * Get Users via App Query
  * Get Roles via App Query
* Added Tutorials for new [User Service](https://2sxc.org/dnn-tutorials/en/razor/tut/userservice)
  * Get Current User
  * Get Registered Users
  * Get Roles
  * Get User by Property
  * Get Users By Role

### v17 - v19

Lots of small changes, not detailed here

### v16

* v16.07.01 2023-09-26
  * reorganized so the snippets are all in the `/tutorials` folder
  * removed unused images
  * tested on Oqtane
* v16.07.00 2023-09-25
  * Restructured the entire system so each Snip is standalone in an own file
  * Build new infrastructure for Snips to exist in variants
  * Almost all infrastructure code is now typed
  * Added more than 100 tutorials for Typed
* v16.00.00 2023-05
  * Removed _ from Filenames
  * Enhanced Kit.Image with `imgAltFallback`
  * Replaced turnOn Tag with `Kit.Page.TurnOn`

### v12 - v14

* v14.07.05
  * Migrated the app to the 14.07 best practices
  * Changed the toolbar tutorials to also show the new IToolbarBuilder
  * Added a CmsContext tutorial
* v13.01
  * Enabled data-optimizations
  * Improved home
  * Added tutorial navigation
  * Added Oqtane support
  * Added IScrub tutorials
* v12.11 2021-12
  * Added new tutorials for turnOn
* v12.05 2021-10
  * Upgraded everything to also run in Oqtane (except for Dnn specific examples)
  * Using the latest & greatest best-practices of 2sxc 12.05
