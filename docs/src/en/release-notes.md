# Release notes

<!-- 261202Cl 新設: GitHub の Release ページと Version.cs の History には 1 行の要約だけを載せ、各版の詳細はこの頁に書く (作者指示。ReciPro・PDIndexer と同じ)。
     正本は日本語と英語。ほかの 9 言語の頁 (docs/src/<言語>/release-notes.md) は、下の body の印で挟んだ範囲をそのまま取り込む。
     「Earlier versions」は CSManager/Version.cs の History から機械で写した (まったく同じ行の重複は 1 つにし、日本語だけの古い項目は英訳した)。
     v.1.913 の節は、公開した Release の本文から写した。次の版の番号と日付は、公開のときに入れる。 -->

<!-- --8<-- [start:body] -->
This page describes what changed in each version of CSManager. The [release page on GitHub](https://github.com/seto77/CSManager/releases) gives only a one-line summary and the download links for each version; the details are written here.

## v.1.914 (2026-12-02)

The crystal databases use a new format (cdb4) that contains powder diffraction lines, and COD is downloaded again. CSManager now runs on .NET 11. Please update ReciPro, PDIndexer and IPAnalyzer together, because crystals cannot be passed between old and new versions.

### Databases

- **Format (cdb4)**: each crystal holds the positions and the X-ray intensities of its powder diffraction lines (d > 0.8 Å) instead of the list of 16 strong d-spacings. `.cdb`, `.cdb2` and `.cdb3` files cannot be read. A database that you saved as `.cdb3` has to be made again by importing the original CIF or AMC files.
- **AMCSD and COD**: the bundled AMCSD (21,588 structures, about 7.5 MB) and COD (534,955 structures, about 970 MB) were rebuilt in the new format.
- **Download of COD**: COD is downloaded without asking when the local copy is missing, damaged or different from the distributed one, and the downloaded files are verified. When you load COD for the first time in this version, it is downloaded again even if you already have it; please do not close the window until it is finished. If a download is interrupted, the next load downloads only the files that do not match; files that are unchanged at the distribution site are not downloaded again. If the distribution site cannot be reached, an undamaged local copy in the new format is used.
- **Adding crystals**: the diffraction lines are calculated when a crystal is added, replaced or imported. This can take some time for a crystal with many atoms.

### Search

- **d-spacing**: the search uses the 16 strongest of the stored lines for Cu Kα, so the crystals found may differ from before. Earlier versions examined only about the first 200 reflections of each crystal, and missed strong lines of crystals with large unit cells; now all the reflections down to d = 0.8 Å are examined.
- **Ignore scattering factor (fix)**: for crystals with a long axis, some planes with large indices were not searched.

### Crystals

- **Trigonal and hexagonal coordinates (fix)**: when a crystal was read, coordinates close to a multiple of 1/12 could lose their sign, integer part or exponent (−0.3333 became +1/3). The chemical formulas and densities of 25 AMCSD and 925 COD structures were corrected.
- **Negative displacement parameters (fix)**: a negative B (negative U<sub>iso</sub>), and an anisotropic tensor that is not positive definite in the directions of reflections where its value is negative, are treated as zero (the temperature factor never exceeds 1). Previously the calculated intensities increased at high angles, and became infinite for some crystals. The diffraction lines of 349 AMCSD and 1,283 COD structures changed; their structures (cells, atoms) are unchanged.
- **Anisotropic displacement parameters (fix)**: in space groups on hexagonal axes with two-fold axes along [210] and [120], or with mirror or glide planes perpendicular to them, the anisotropic temperature factors of these operations were interchanged. Structure factors and the intensities of the diffraction lines change.
- **Beam Interaction**: the electron scattering factors of neutral atoms are now those of Kirkland (2010) (ions: Peng et al., as before), and the electron range is calculated with the relativistic Bethe stopping power and the Joy–Luo correction.
- **CIF import**: faster (about 3 times in a test with COD files).

### Loading, saving and interoperation

- **Several database files (fix)**: when several files were selected in `Read Database`, the second and later ones were silently ignored. A database file can also be dropped onto the window.
- **Loading**: checking the local COD files and waiting for their download no longer block the window. When loading fails halfway, the crystals read so far are not left in the table. A database can be loaded while another CSManager is reading the same file.
- **Interoperation**: loading a database, and the search repeated automatically after it, no longer send the first crystal to the other applications through the clipboard. The format of the crystals passed between the applications changed: ReciPro up to v.4.954 and PDIndexer up to v.4.465 ignore the crystals sent from this version and keep their current crystal.

### Others

- **.NET Desktop Runtime 11** is required for the installer version. The portable ZIP contains the runtime.
- **Start-up (fix)**: CSManager deleted a folder in the user's application data at every start, and could not start when the folder was in use (for example, open in Explorer). An installer left over from an update is now deleted.
- **Numeric boxes (fix)**: the display was broken in regions where the decimal separator is a comma, trailing zeros of an exponent were lost (1.2E-10 → 1.2E-1), and small negative values were displayed as −0.000.
- **Other fixes**: element symbols written in capital letters were misread under Turkish regional settings; `Apply custom shift` of the atom panel was not translated; the wording of the menus was unified.

## v.1.913 (2026-11-06)

Renewed AMCSD database (21,588) and COD database (534,898); improved database searching and saving, crystal import and editing, symmetry tools, and the multilingual user interface.

- **Databases**: the bundled AMCSD database (21,588 structures) and the downloadable COD database (534,898 structures) were updated. The rebuilt databases include corrections to displacement parameters and CIF space-group handling.
- **Search and saving**: fixed lattice-parameter and hydrogen/deuterium searches, improved handling of missing reference data, and corrected database saving while a search filter is active. Database saves now write temporary files before replacing existing files.
- **Import and editing**: improved CIF space-group identification and support for uppercase `.CIF` and `.AMC` extensions; fixed crystal clipboard transfer, displacement-parameter conversions, and preservation of crystal properties during editing.
- **Crystal tools**: added chemical-composition details and space-group relationship tools, with corrections to symmetry data and space-group searches.
- **User interface**: refined translations, scientific terminology, and tooltips across the multilingual interface, and linked Help to the manual in the selected language.

## Earlier versions

The one-line summaries below are the version history that CSManager also shows in `Help` ▸ `Version History`. Entries up to ver1.53 (2011) were originally written in Japanese; they are given here in English translation (the Japanese page keeps the original text).

### 2026

- **ver1.912** (2026/06/25) Added arm64 and portable ZIP packages to the distribution. Multilingual user interface.
- **ver1.911** (2026/04/27) Renewed COD database (533,220).
- **ver1.910** (2026/04/06) Reduced the size of the installer package.

### 2025

- **ver1.909** (2025/12/11) Fixed minor bugs. Renewed AMCSD database (21,478).
- **ver1.906** (2025/12/05) Renewed AMCSD database (21,477).
- **ver1.905** (2025/11/26) Fixed a minor bug.
- **ver1.904** (2025/11/14) Updated .Net Desktop Runtime to 10.0. Renewed COD database (529,139).
- **ver1.903** (2025/05/29) Renewed AMCSD database (21,286) and COD database (524,740).
- **ver1.901** (2025/05/11) Renewed COD database (524,295).
- **ver1.900** (2025/01/16) Reduced memory usage (thx to Nagai-san!). Renewed COD database (520,845).

### 2024

- **ver1.899** (2024/12/07) Fixed a bug on the clipboard operation.
- **ver1.898** (2024/11/13) Updated .Net Desktop Runtime to 9.0. Renewed AMCSD database (contains 21,044) and COD database (519,205).
- **ver1.897** (2024/06/30) Renewed AMCSD database (contains 21,026) and COD database (514,854).
- **ver1.896** (2024/01/04) Updated .Net Desktop Runtime to 8.0. Fixed a broken link to manual pages.

### 2023

- **ver1.895** (2023/09/29) Renewed AMCSD database (contains 21,004) and COD database (506,047).

### 2022

- **ver1.894** (2022/11/16) Updated .Net Desktop Runtime to 7.0. Renewed COD database (494,508). Changed algorithm when saving and loading.
- **ver1.893** (2022/10/27) Improved search function.
- **ver1.892** (2022/10/26) Fixed minor bugs.
- **ver1.891** (2022/09/09) Renewed AMCSD database (contains 20,997) and COD database (490,180).

### 2021

- **ver1.890** (2021/11/12) Target framework is changed to .Net Desktop Runtime 6.0.
- **ver1.888** (2021/07/16) Renewed AMCSD database (contains 20,819)
- **ver1.887** (2021/07/12) Changed the target framework to .Net 5.0. Improved loading speed of database. Renewed COD database (463,756)
- **ver1.886** (2021/03/23) Renewed AMCSD database (contains 20,797). Fixed minor bugs.

### 2020

- **ver1.885** (2020/12/10) Fixed an initializing bug.
- **ver1.884** (2020/11/18) Renewed COD database (463,756).
- **ver1.883** (2020/07/28) Fixed minor GUI bugs.
- **ver1.882** (2020/07/14) Renewed AMCSD database (20,718).
- **ver1.881** (2020/07/10) Renewed COD database (458,512).
- **ver1.880** (2020/06/06) Renewed COD database (457,000).
- **ver1.879** (2020/05/15) Minor bugs fixed.
- **ver1.878** (2020/05/14) Renewed AMCSD database (contains 20,698) and COD database (456,027).
- **ver1.877** (2020/04/02) Fixed a minor bug.
- **ver1.876** (2020/03/22) Fixed a minor bug.
- **ver1.875** (2020/03/19) Fixed a minor bug.
- **ver1.874** (2020/03/18) Fixed a minor bug.
- **ver1.873** (2020/03/17) Changed: File format of database is changed (cdb2 => cdb3).
- **ver1.871** (2020/03/14) Improved: Loading speed of database becomes faster.
- **ver1.87** (2020/03/14) Renewed COD database (452,532).
- **ver1.861** (2020/03/03) Fixed a minor bug on distribution problem.
- **ver1.86** (2020/03/01) Changed: Download site is changed to GitHub.

### 2019

- **ver1.85** (2019/09/10) Renewed COD database (406,999). Changed .Net framework version to 4.8.
- **ver1.841** (2019/06/26) Renewed AMCSD database (contains 20,698 crystals) and COD database (404,015).
- **ver1.84** (2019/04/10) Changed the installer. ClickOnce version will be not maintained in the future.
- **ver1.833** (2019/02/20) Changed .Net framework version to 4.7.2.

### 2018

- **ver1.832** (2018/12/20) Fixed minor bugs.
- **ver1.831** (2018/12/18) Fixed minor bugs.
- **ver1.83** (2018/11/20) Renewed AMCSD database (contains 20,574 crystals) and COD database (396,244). Modified some inconsistencies.
- **ver1.82** (2018/02/20) Renewed AMCSD database (contains 20,537 crystals) and COD database (386,893).
- **ver1.811** (2018/02/19) Minor bug fix.

### 2016

- **ver1.81** (2016/09/18) Renewed AMCSD database (contains 20,468 crystals) and COD database (361,953).
- **ver1.80** (2016/03/03) Renewed AMCSD database (contains 20,372 crystals) and COD database (353,229).

### 2015

- **ver1.79** (2015/10/11) Renewed AMCSD database (contains 20,151 crystals) and COD database (334,870).
- **ver1.781** (2015/07/13) Fixed a bug on loading database.
- **ver1.78** (2015/07/13) Added a font size option.
- **ver1.77** (2015/07/06) Fixed a bug on Loading COD database.
- **ver1.76** (2015/03/19) Renewed AMCSD database (contains 20,143 crystals) and COD database (306,566). Fixed a bug on Debye-Waller factor calculations (thx Dr. Koga).
- **ver1.752** (2015/01/15) Fixed a minor bug on loading a COD file.

### 2014

- **ver1.751** (2014/11/06) Fixed a minor bug on UI in Japanese.
- **ver1.75** (2014/10/30) Renewed AMCSD database (contains 20,121 crystals) and COD database (296,540), and improved UI.
- **ver1.742** (2014/10/27) Fixed a bug on scattering factor information.
- **ver1.741** (2014/05/16) Fixed: a bug on transport crystal data through clipboard.
- **ver1.74** (2014/02/11) Renewed AMCSD database (contains 19,924 crystals) and COD database (250,274).

### 2013

- **ver1.732** (2013/10/27) Fixed small bugs on appearance
- **ver1.731** (2013/08/17) Renewed AMCSD database(contains 38,581 crystals).
- **ver1.73** (2013/08/15) Renewed COD database(contains 234,989 crystals).
- **ver1.721** (2013/02/26) Changed address of help page.
- **ver1.72** (2013/02/25) Added: Update check function.
- **ver1.71** (2013/02/20) Added: CIF file export function.

### 2012

- **ver1.702** (2012/12/19) Fixed a small bug.
- **ver1.701** (2012/12/05) Fixed a small bug.
- **ver1.70** (2012/08/21) Renewed AMCSD database (contains 37,961 crystals) and COD database (204,657). Fixed a small bug.

### 2011

- **ver1.60** (2011/12/28) Database format was modified and got slim size. Renewed AMCSD database (contains 37,898 crystals) and COD database(150,294).
- **ver1.54** (2011/10/21) Added language option (en/ja).
- **ver1.53** (2011/04/09) The compiled AMCSD and COD data are distributed on the home page. Loading of the database became even faster.
- **ver1.52** (2011/04/05) Faster loading of the database. The database format was changed (cdb -\> cdb2); the previous format can only be read.
- **ver1.51** (2011/04/05) Updated the standard database (37658 entries).

### 2010

- **ver1.51** (2010/05/09) Moved the development environment to VS2010. Updated the standard database (34786 entries).

### 2009

- **ver1.50** (2009/10/15) Updated the standard database (34329 entries). Fixed a bug in the communication between applications.
- **ver1.49** (2009/09/03) Supports 64-bit operating systems. It should run comfortably if enough memory is installed.

### 2008

- **ver1.48** (2008/06/20) Changed the e-mail address and other contact information.
- **ver1.47** (2008/06/19) Updated the standard database (33073 entries).
- **ver1.46** (2008/04/20) Updated the standard database (32807 entries).
- **ver1.45** (2008/02/24) Updated the standard database (32661 entries).
- **ver1.44** (2008/02/11) Improved the interoperation with other software.
- **ver1.43** (2008/01/27) Updated the standard database. From this version on, the databases are combined into one.
- **ver1.42** (2008/01/26) Hints can be displayed at start-up.
- **ver1.41** (2008/01/21) Changed the publisher.
- **ver1.40** (2008/01/07) Changed the internal format and updated the standard database.

### 2007

- **ver1.39** (2007/11/12) Updated the standard database.
- **ver1.38** (2007/10/27) Separated the common forms and controls into a DLL.
- **ver1.37** (2007/10/10) Updated the standard database.
- **ver1.36** (2007/09/03) Corrected the standard database. Duplicates were removed, so the number of entries looks smaller.
- **ver1.35** (2007/08/16) Corrected the standard database.
- **ver1.34** (2007/07/31) Corrected the standard database.
- **ver1.34** (2007/07/14) Added the search by d-spacing. The database became slightly larger.
- **ver1.33** (2007/07/05) Fixed a bug in the calculation of crystal axes.
- **ver1.32** (2007/06/27) Fixed drag and drop.
- **ver1.31** (2007/06/21) Changed the address of the home page.
- **ver1.30** (2007/06/19) CIF and AMC files can be imported. The crystal data of PDIndexer can be read, too.
- **ver1.29** (2007/06/18) The default structure database is bundled with the software. Added automatic loading at start-up.
- **ver1.28** (2007/06/18) The structure drawing function was moved to another application, ReciPro.
- **ver1.27** (2007/05/14) Fixed a bug that images could not be saved, and a bug that increased the memory usage.
- **ver1.26** (2007/04/23) Improved the search function; added a periodic table. Bug fixes.
- **ver1.25** (2007/04/11) Completed the search function. Bug fixes.
- **ver1.24** (2007/02/20) Slightly corrected the calculation of atomic positions.
- **ver1.23** (2007/02/20) Slightly faster reading of database files.
- **ver1.22** (2007/02/16) Slightly faster calculation of symmetry and crystal structures.
- **ver1.21** (2007/02/15) Fixed a bug that atomic positions were not displayed correctly.
- **ver1.20** (2007/02/08) Changed the design of the StructureViewer.
- **ver1.19** (2007/02/07) Zooming with the mouse wheel, and slightly faster rotation.
- **ver1.18** (2007/02/04) Lattice planes can be displayed.
- **ver1.17** (2007/02/03) The lengths and angles between the selected atoms can be displayed.
- **ver1.16** (2007/02/02) Atoms can be selected.
- **ver1.15** (2007/01/29) Removed the camera rotation and added the rotation by axes and planes.
- **ver1.14** (2007/01/28) Transparent objects are drawn correctly (not perfectly yet).
- **ver1.13** (2007/01/26) The unit cell can be displayed.
- **ver1.12** (2007/01/24) Polyhedra are displayed correctly.
- **ver1.11** (2007/01/24) Bonds and polyhedra can be drawn for now. The detailed settings are not available yet.
- **ver1.10** (2007/01/21) Added a function to draw crystal structures. It is still under development.
- **ver1.00** (2007/01/19) Separated from PDIndexer.
<!-- --8<-- [end:body] -->
