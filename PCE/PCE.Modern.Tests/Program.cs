using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Windows.Forms;
using DXS.PCE.Completion.Contracts;
using DXS.PCE.Modern.Models;
using DXS.PCE.Modern.Controls;
using DXS.PCE.Language;

namespace DXS.PCE.Modern.Tests
{
    internal static class Program
    {
        [STAThread]
        private static int Main()
        {
            var passed = 0;
            Run("Legacy ST and IL configuration snapshots preserve XML metadata and source differences", TestLegacyLanguageConfigurationSnapshots, ref passed);
            Run("ST body save preserves POU metadata and XML comments", TestStructuredTextSave, ref passed);
            Run("IL body save writes raw IL text", TestInstructionListSave, ref passed);
            Run("Invalid ST wrapper is rejected without changing the file", TestInvalidStructuredTextWrapper, ref passed);
            Run("External file changes are not overwritten", TestExternalModificationConflict, ref passed);
            Run("External POU XML changes are not overwritten", TestPouExternalModificationConflict, ref passed);
            Run("UTF-8 BOM is retained after save", TestUtf8BomPreservation, ref passed);
            Run("UTF-16 LE and BE BOMs and non-ASCII metadata are retained", TestUtf16BomPreservation, ref passed);
            Run("UTF-32 LE and BE BOMs survive POU round trips", TestUtf32BomPreservation, ref passed);
            Run("Ambiguous multiple textual bodies are rejected", TestAmbiguousBodies, ref passed);
            Run("DTD and external entity declarations are rejected", TestDtdIsRejected, ref passed);
            Run("Function and Program ST wrappers are preserved", TestOtherStructuredTextTypes, ref passed);
            Run("Namespace-qualified POU XML is preserved", TestNamespacedPouRoundTrip, ref passed);
            Run("Declared Windows-1252 encoding is retained", TestDeclaredLegacyEncoding, ref passed);
            Run("BOM-less UTF-16 XML declarations are detected", TestBomlessUtf16Pou, ref passed);
            Run("BOM-less UTF-32 XML declarations are detected", TestBomlessUtf32Pou, ref passed);
            Run("Nested comments and processing instructions survive saves", TestPouCommentsAndProcessingInstructions, ref passed);
            Run("Empty and oversized POU files are rejected", TestPouInputSizeLimits, ref passed);
            Run("Graphical-only POU bodies are not treated as text", TestGraphicalPouBodyRejected, ref passed);
            Run("Editor diagnostics validate and retain source ranges", TestEditorDiagnosticContract, ref passed);
            Run("Editor text coordinates round-trip CRLF and LF positions", TestEditorTextCoordinates, ref passed);
            Run("Legacy zero-based coordinates map to native editor offsets", TestLegacyCoordinateConversion, ref passed);
            Run("Debugger markers remap across CRLF, LF, and CR edits", TestDebugMarkerLineMapping, ref passed);
            Run("Native editor remaps live breakpoints when source lines are inserted", TestNativeEditorBreakpointRemapping, ref passed);
            Run("Native editor preserves text Undo and Redo operations", TestNativeEditorUndoRedo, ref passed);
            Run("Native editor Find Next wraps through matching source text", TestNativeEditorFindNextWrap, ref passed);
            Run("Native editor Replace All handles repeated case-insensitive matches", TestNativeEditorReplaceAll, ref passed);
            Run("Native editor navigation clamps to the final source position", TestNativeEditorNavigationClamps, ref passed);
            Run("Native editor diagnostic navigation selects the exact source range", TestNativeEditorDiagnosticNavigation, ref passed);
            Run("Native menu command catalog preserves all legacy click bindings", TestNativeMainMenuCommandCatalog, ref passed);
            Run("Native MenuStrip preserves legacy hierarchy and shortcuts", TestNativeMainMenuBuilder, ref passed);
            Run("Native toolbar catalog preserves all seven legacy bars and item order", TestNativeToolbarCommandCatalog, ref passed);
            Run("Native ToolStrips preserve toolbar commands and handler routing", TestNativeToolbarBuilder, ref passed);
            Run("Native toolbar panel keeps MenuStrip above all seven native bars", TestNativeToolbarPanelLayout, ref passed);
            Run("Project validation checks unique referenced POU source files", TestPouProjectValidation, ref passed);
            Run("MDI child form can be detached and hosted in a native tab", TestMdiFormTabHosting, ref passed);
            Run("Embedded document close cancellation retains its tab", TestEmbeddedFormCloseCancellation, ref passed);
            Run("Accepted embedded document close removes its tab", TestEmbeddedFormAcceptedClose, ref passed);
            Run("Embedded document child controls survive tab hosting and switching", TestEmbeddedFormChildControlsAndTabSwitching, ref passed);
            Run("A canceled embedded close can be retried and accepted", TestEmbeddedFormCloseRetry, ref passed);
            Run("Native tab selection does not update the MDI active-child property", TestNativeTabSelectionDoesNotUpdateMdiActiveChild, ref passed);
            Run("A native tab strip can activate MDI documents without detaching them", TestNativeTabStripActivatesMdiDocuments, ref passed);
            Run("Native MDI tab close preserves cancellation and accepted-close cleanup", TestNativeMdiTabCloseLifecycle, ref passed);
            Run("Native tab strip activates the exact MDI form when captions collide", TestNativeTabStripUsesExactDocumentIdentity, ref passed);
            Run("Document layout starts with one empty group", TestDocumentLayoutInitialGroup, ref passed);
            Run("Document layout preserves nested horizontal and vertical split order", TestDocumentLayoutSplitGroups, ref passed);
            Run("Document layout uses reference identity for documents", TestDocumentLayoutReferenceIdentity, ref passed);
            Run("Document layout moves and activates documents", TestDocumentLayoutMoveAndActivate, ref passed);
            Run("Document layout removes empty groups and retains a root", TestDocumentLayoutRemoveEmptyGroups, ref passed);
            Run("Document layout raises active document changes", TestDocumentLayoutActiveDocumentEvents, ref passed);
            Run("Document layout rejects undefined split orientations", TestDocumentLayoutRejectsInvalidOrientation, ref passed);
            Run("Removing the active empty group raises active document change", TestDocumentLayoutRemoveActiveGroupEvents, ref passed);
            Run("Document layout retains split ratios for nested groups", TestDocumentLayoutSplitRatios, ref passed);
            Run("Document layout rejects invalid split ratios", TestDocumentLayoutRejectsInvalidRatios, ref passed);
            Run("Document layout exposes its complete nested split tree", TestDocumentLayoutTreeSnapshot, ref passed);
            Run("Document layout state round-trips groups, documents, and active selection", TestDocumentLayoutStateRoundTrip, ref passed);
            Run("Invalid document layout restore leaves the existing model untouched", TestDocumentLayoutRestoreIsAtomic, ref passed);
            Run("Document layout capture rejects missing and duplicate persistence keys", TestDocumentLayoutCaptureValidatesKeys, ref passed);
            Run("Document layout restore publishes group, document, and membership events", TestDocumentLayoutRestoreEvents, ref passed);
            Run("Document layout can restore groups before Pages are opened", TestDocumentLayoutDelayedRestore, ref passed);
            Run("Delayed document restore honors saved active document when Pages open out of order", TestDocumentLayoutDelayedRestoreActiveDocument, ref passed);
            Run("A superseded pending restore cannot register documents into a newer layout", TestDocumentLayoutSupersededPendingRestore, ref passed);
            Run("Document group layout XML store round-trips topology and rejects DTDs", TestDocumentGroupLayoutStoreRoundTrip, ref passed);
            Run("Delayed restore can skip missing documents without removing saved groups", TestDocumentLayoutCompleteRestoreSkippingMissing, ref passed);
            Run("Delayed restore does not consume a key when a Page instance is already registered", TestDocumentLayoutDelayedRestoreDuplicateInstance, ref passed);
            Run("Native document host embeds the original Form and preserves its controls", TestNativeDocumentHostEmbedsOriginalForm, ref passed);
            Run("Native document host applies native Office and Visual Studio tab palettes", TestNativeDocumentHostTheme, ref passed);
            Run("Native document host retains the selected theme after layout rebuilds", TestNativeDocumentHostRetainsThemeAcrossLayoutRebuild, ref passed);
            Run("Native document host retains tabs when FormClosing cancels", TestNativeDocumentHostCloseCancellation, ref passed);
            Run("Native document host removes accepted and directly disposed documents", TestNativeDocumentHostRemovalPaths, ref passed);
            Run("Native document host retains an empty group after its last document closes", TestNativeDocumentHostRetainsEmptyGroupAfterLastDocumentCloses, ref passed);
            Run("Native document host renders nested split groups and activates exact documents", TestNativeDocumentHostNestedGroups, ref passed);
            Run("Native document host preserves a user-adjusted split ratio after window resize", TestNativeDocumentHostRetainsUserSplitRatioAfterResize, ref passed);
            Run("Selecting a native document tab updates the active document and raises its event", TestNativeDocumentHostTabSelection, ref passed);
            Run("Native document host exposes add, enumerate, membership, and select operations", TestNativeDocumentHostDocumentFacade, ref passed);
            Run("Native document host implements the shell-neutral Page hosting contract", TestNativeDocumentHostPageContract, ref passed);
            Run("Native document host follows shared document model membership without manual refresh", TestNativeDocumentHostTracksModelMembershipAutomatically, ref passed);
            Run("Native document host publishes active document changes exactly once", TestNativeDocumentHostPublishesActiveDocumentChanges, ref passed);
            Run("Native document tabs preserve close button and middle-click close behavior", TestNativeDocumentTabCloseAffordances, ref passed);
            Run("Native document dropdown lists exact Forms and activates selected documents", TestNativeDocumentHostDropDownDocumentList, ref passed);
            Run("Native document tab context menu preserves group operations", TestNativeDocumentHostContextMenuAndGroupOperations, ref passed);
            Run("Closing the active native document preserves cancellation and selects the remaining document", TestNativeDocumentHostCloseMaintainsActiveDocument, ref passed);
            Run("Document layout activates an empty group and clears the active document", TestDocumentLayoutActivateEmptyGroup, ref passed);
            Run("Document layout updates persisted split ratios by group identity", TestDocumentLayoutUpdateSplitRatio, ref passed);
            Run("Native document host closes a stable snapshot and exposes shutdown state", TestNativeDocumentHostShutdownSnapshot, ref passed);
            Run("Native document host resets shutdown state when a close handler throws", TestNativeDocumentHostShutdownResetsAfterException, ref passed);
            Run("Disposing and recreating the native document host preserves model membership and restores Forms", TestNativeDocumentHostCanBeRecreated, ref passed);
            Run("Disposing native document host detaches model events and is idempotent", TestNativeDocumentHostDisposalDetachesModelEvents, ref passed);
            Run("Disposing native document host restores the original MDI parent", TestNativeDocumentHostRestoresMdiParent, ref passed);
            Run("Disposing native document host restores the original embedded parent and Form properties", TestNativeDocumentHostRestoresOriginalParent, ref passed);
            Console.WriteLine("Modern editor and POU tests passed: " + passed + "/90");
            return passed == 90 ? 0 : 1;
        }




        private static void TestLegacyLanguageConfigurationSnapshots()
        {
            var fixtureDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fixtures");
            var mainXml = File.ReadAllText(Path.Combine(fixtureDirectory, "FarinehConfig.xml"));
            var stXml = File.ReadAllText(Path.Combine(fixtureDirectory, "FarinehConfigST.xml"));
            var ilXml = File.ReadAllText(Path.Combine(fixtureDirectory, "FarinehConfigIL.xml"));
            var bindingXml = File.ReadAllText(Path.Combine(fixtureDirectory, "BindingList.xml"));

            var mainLanguages = LegacyLanguageConfiguration.LoadLanguageArray(mainXml);
            var mainSt = mainLanguages.Single(language => language.Name == "ST");
            var mainIl = mainLanguages.Single(language => language.Name == "IL");
            var standaloneSt = LegacyLanguageConfiguration.LoadStandaloneLexems(stXml, "ST");
            var standaloneIl = LegacyLanguageConfiguration.LoadStandaloneLexems(ilXml, "IL");

            Assert(mainSt.Lexems.Count == 90 && standaloneSt.Lexems.Count == 88,
                "The two legacy ST sources no longer expose their distinct top-level lexem counts.");
            Assert(mainIl.Lexems.Count == 151 && standaloneIl.Lexems.Count == 151,
                "The legacy IL sources do not expose the expected top-level lexem count.");
            Assert(mainSt.Formats.Count == 15 && mainSt.Splits.Count == 2 &&
                mainIl.Formats.Count == 11 && mainIl.Splits.Count == 4,
                "Language format or split metadata was not retained.");
            Assert(mainSt.Attributes.ContainsKey("CaseInsensitive") &&
                mainSt.Attributes["CaseInsensitive"] == "True",
                "Language-level attributes were not retained.");

            var mainComment = mainSt.Lexems.Single(item => item.GetAttribute("BeginBlock") == "(*");
            var standaloneComment = standaloneSt.Lexems.Single(item => item.GetAttribute("BeginBlock") == "(*");
            Assert(mainComment.GetAttribute("Type") == "Comment" &&
                standaloneComment.GetAttribute("Type") == "Custom",
                "The real ST comment-definition difference was normalized or lost.");

            var nestedString = mainSt.Lexems.Single(item => item.GetAttribute("BeginBlock") == "'");
            Assert(nestedString.Children.Count == 1 &&
                nestedString.Children[0].Name == "SubLexems" &&
                nestedString.Children[0].Children.Count == 1 &&
                nestedString.Children[0].Children[0].GetAttribute("BeginBlock") == "$",
                "Nested SubLexems metadata was not retained.");

            var rejectedDtd = false;
            try
            {
                LegacyLanguageConfiguration.LoadLanguageArray(
                    "<!DOCTYPE x [<!ENTITY e SYSTEM 'file:///not-readable'>]><ArrayOfConfigLanguage>&e;</ArrayOfConfigLanguage>");
            }
            catch (System.Xml.XmlException) { rejectedDtd = true; }
            Assert(rejectedDtd, "The configuration reader accepted a DTD declaration.");

            var bindingRoots = LegacyLanguageConfiguration.LoadBindingList(bindingXml);
            var directBindings = bindingRoots.Where(item => item.Name == "Binding").ToList();
            var chordGroups = bindingRoots.Where(item => item.Name == "BindingList").ToList();
            var allBindings = FlattenBindingNodes(bindingRoots).ToList();
            Assert(directBindings.Count == 97 && chordGroups.Count == 3 && allBindings.Count == 106,
                "The keyboard binding snapshot did not preserve direct bindings and nested chord entries.");
            Assert(allBindings.Select(item => item.GetAttribute("Command")).Distinct().Count() == 81 &&
                allBindings.Select(item => item.GetAttribute("Key")).Distinct().Count() == 102,
                "The keyboard binding snapshot changed the legacy command or key inventory.");
            Assert(chordGroups.Select(item => item.GetAttribute("Key")).OrderBy(key => key)
                    .SequenceEqual(new[] { "Ctrl+K", "Ctrl+M", "Ctrl+T" }) &&
                chordGroups.Sum(item => FlattenBindingNodes(item.Children).Count()) == 9,
                "Nested Ctrl+T, Ctrl+M, or Ctrl+K chord scope was flattened or lost.");
        }

        private static IEnumerable<LegacyConfigurationNode> FlattenBindingNodes(
            IEnumerable<LegacyConfigurationNode> nodes)
        {
            foreach (var node in nodes)
            {
                if (node.Name == "Binding") yield return node;
                foreach (var nested in FlattenBindingNodes(node.Children)) yield return nested;
            }
        }

        private static void TestNativeDocumentHostTheme()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                System.Windows.Forms.TabControl tabs;
                Assert(host.TryGetGroupTabControl(model.ActiveGroupId, out tabs),
                    "The initial native document group has no tab control.");

                host.SetDockingVisualStyle(DXS.PCE.Main.Docking.NativeDocumentVisualStyle.Office2003);
                Assert(tabs.BackColor == System.Drawing.Color.FromArgb(226, 232, 240) &&
                    tabs.ForeColor == System.Drawing.Color.FromArgb(35, 55, 80),
                    "Office 2003 colors were not applied to the native document tabs. Actual BackColor: " +
                    tabs.BackColor.ToArgb() + "; actual ForeColor: " + tabs.ForeColor.ToArgb() + ".");

                host.SetDockingOffice2007Theme(DXS.PCE.Main.Docking.NativeDocumentOffice2007Theme.Blue);
                Assert(tabs.BackColor == System.Drawing.Color.FromArgb(221, 232, 247) &&
                    tabs.ForeColor == System.Drawing.Color.FromArgb(30, 57, 91),
                    "The Office 2007 Blue palette was not applied to the native document tabs.");

                host.SetDockingOffice2007Theme(DXS.PCE.Main.Docking.NativeDocumentOffice2007Theme.Black);
                Assert(tabs.BackColor == System.Drawing.Color.FromArgb(55, 55, 55) &&
                    tabs.ForeColor == System.Drawing.Color.WhiteSmoke,
                    "The Office 2007 Black palette was not applied to the native document tabs.");

                host.SetDockingVisualStyle(DXS.PCE.Main.Docking.NativeDocumentVisualStyle.Vs2005);
                Assert(tabs.BackColor == System.Drawing.SystemColors.Control &&
                    tabs.ForeColor == System.Drawing.SystemColors.ControlText,
                    "The Visual Studio palette did not restore system control colors.");
            }
        }

        private static void TestNativeDocumentHostRetainsThemeAcrossLayoutRebuild()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                host.SetDockingOffice2007Theme(
                    DXS.PCE.Main.Docking.NativeDocumentOffice2007Theme.Blue);

                var secondGroup = model.CreateSplitGroup(model.ActiveGroupId,
                    DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.5);
                System.Windows.Forms.TabControl tabs;
                Assert(host.TryGetGroupTabControl(secondGroup, out tabs),
                    "The rebuilt layout did not create the new document group's tab control.");
                Assert(tabs.BackColor == System.Drawing.Color.FromArgb(221, 232, 247) &&
                    tabs.ForeColor == System.Drawing.Color.FromArgb(30, 57, 91),
                    "A newly created group did not retain the selected Office 2007 Blue palette. Actual BackColor: " +
                    tabs.BackColor.ToArgb() + "; actual ForeColor: " + tabs.ForeColor.ToArgb() + ".");

                host.SetDockingVisualStyle(
                    DXS.PCE.Main.Docking.NativeDocumentVisualStyle.Office2003);
                var thirdGroup = model.CreateSplitGroup(secondGroup,
                    DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, true, 0.5);
                Assert(host.TryGetGroupTabControl(thirdGroup, out tabs),
                    "The second layout rebuild did not create its document group tab control.");
                Assert(tabs.BackColor == System.Drawing.Color.FromArgb(226, 232, 240) &&
                    tabs.ForeColor == System.Drawing.Color.FromArgb(35, 55, 80),
                    "A subsequent layout rebuild did not retain the latest Office 2003 palette.");
            }
        }

        private static void TestNativeDocumentHostEmbedsOriginalForm()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var document = new Form { Text = "Native host POU" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                var editor = new TextBox { Text = "retained editor state", Dock = DockStyle.Fill };
                document.Controls.Add(editor);
                model.AddDocument(document, groupId);
                host.RefreshLayout();

                System.Windows.Forms.TabPage tab;
                Assert(host.TryGetDocumentTab(document, out tab), "The original Form was not assigned a native tab.");
                Assert(document.MdiParent == null && !document.TopLevel && ReferenceEquals(document.Parent, tab),
                    "The original Form was not reparented into the native tab surface.");
                Assert(ReferenceEquals(document.Controls[0], editor) && editor.Text == "retained editor state",
                    "Hosting the original Form replaced its editor control hierarchy or state.");
                Assert(ReferenceEquals(host.ActiveDocument, document), "The hosted document did not become active.");
                host.Dispose();
                Assert(document.TopLevel && !document.Visible,
                    "Disposing the host did not restore the original top-level and hidden state of the Form.");
            }
        }

        private static void TestNativeDocumentHostCloseCancellation()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var document = new Form { Text = "Cancelable native POU" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                model.AddDocument(document, groupId);
                host.RefreshLayout();
                var closingEvents = 0;
                document.FormClosing += (_, e) =>
                {
                    closingEvents++;
                    e.Cancel = true;
                };

                Assert(!host.RequestDocumentClose(document), "A canceled close was reported as successful.");
                System.Windows.Forms.TabPage tab;
                Assert(closingEvents == 1 && !document.IsDisposed && host.TryGetDocumentTab(document, out tab),
                    "A canceled close removed or disposed the hosted document.");
                Assert(model.GetGroups().Single(group => group.Id == groupId).Documents.Contains(document),
                    "A canceled close removed document-group membership.");
            }
        }

        private static void TestNativeDocumentHostRemovalPaths()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var accepted = new Form { Text = "Accepted native POU" })
            using (var directlyDisposed = new Form { Text = "Disposed native POU" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                model.AddDocument(accepted, groupId);
                model.AddDocument(directlyDisposed, groupId);
                host.RefreshLayout();

                Assert(host.RequestDocumentClose(accepted), "An accepted document close did not complete.");
                Assert(!model.GetGroups().Single(group => group.Id == groupId).Documents.Contains(accepted),
                    "An accepted close left stale model membership.");

                directlyDisposed.Dispose();
                Assert(!model.GetGroups().Single(group => group.Id == groupId).Documents.Contains(directlyDisposed),
                    "Direct Form.Dispose left stale model membership.");
                Assert(host.DocumentCount == 0, "The host retained a closed or directly disposed Form.");
            }
        }

        private static void TestNativeDocumentHostRetainsUserSplitRatioAfterResize()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var firstGroup = model.ActiveGroupId;
            var secondGroup = model.CreateSplitGroup(firstGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.35);
            using (var first = new Form { Text = "Split ratio first document" })
            using (var second = new Form { Text = "Split ratio second document" })
            using (var container = new Form { Size = new System.Drawing.Size(900, 700), ShowInTaskbar = false })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model) { Dock = DockStyle.Fill })
            {
                model.AddDocument(first, firstGroup);
                model.AddDocument(second, secondGroup);
                container.Controls.Add(host);
                container.Show();
                Application.DoEvents();

                var split = FindSplitContainer(host);
                Assert(split != null, "The native document host did not create its split container.");
                int available = split.ClientSize.Height - split.SplitterWidth;
                Assert(available > 100, "The split container did not receive a usable layout size.");
                split.SplitterDistance = (int)Math.Round(available * 0.65);
                Application.DoEvents();

                var savedRatio = model.GetLayoutTree().Ratio.Value;
                Assert(savedRatio > 0.55 && savedRatio < 0.75,
                    "Moving the splitter did not update the persisted layout ratio.");

                container.Size = new System.Drawing.Size(1200, 850);
                Application.DoEvents();
                available = split.ClientSize.Height - split.SplitterWidth;
                var renderedRatio = (double)split.SplitterDistance / available;
                Assert(Math.Abs(renderedRatio - savedRatio) < 0.04,
                    "Resizing the window reverted the user-adjusted split ratio to its original snapshot value.");
            }
        }

        private static SplitContainer FindSplitContainer(Control root)
        {
            var split = root as SplitContainer;
            if (split != null) return split;
            foreach (Control child in root.Controls)
            {
                var nested = FindSplitContainer(child);
                if (nested != null) return nested;
            }
            return null;
        }

        private static void TestNativeDocumentHostNestedGroups()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var firstGroup = model.ActiveGroupId;
            var secondGroup = model.CreateSplitGroup(firstGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.35);
            var thirdGroup = model.CreateSplitGroup(firstGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, false, 0.60);
            using (var first = new Form { Text = "Duplicate caption" })
            using (var second = new Form { Text = "Duplicate caption" })
            using (var third = new Form { Text = "Third document" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                model.AddDocument(first, firstGroup);
                model.AddDocument(second, secondGroup);
                model.AddDocument(third, thirdGroup);
                host.RefreshLayout();

                Assert(host.GroupCount == 3 && host.DocumentCount == 3,
                    "The nested split tree did not produce three document groups.");
                if (!host.TryGetDocumentTab(first, out var firstTab))
                    throw new InvalidOperationException("The first document was not assigned a native tab.");
                if (!host.TryGetDocumentTab(second, out var secondTab))
                    throw new InvalidOperationException("The second document was not assigned a native tab.");
                Assert(!ReferenceEquals(firstTab, secondTab),
                    "Duplicate captions caused two Forms to share a tab identity.");
                if (!host.TryGetGroupTabControl(secondGroup, out var secondTabs))
                    throw new InvalidOperationException("The second document group has no native tab control.");
                Assert(ReferenceEquals(secondTabs.SelectedTab.Tag, second),
                    "The second group's selected tab did not reference its exact Form.");

                second.Text = "Renamed document";
                Assert(secondTab.Text == "Renamed document", "A document caption change was not reflected in its tab.");
                Assert(ReferenceEquals(host.ActiveDocument, third),
                    "The last group activation did not become the active document. " +
                    "Actual active document: " + (host.ActiveDocument == null ? "<null>" : host.ActiveDocument.Text) +
                    "; model active group: " + model.ActiveGroupId + ".");
            }
        }

        private static void TestNativeDocumentHostTabSelection()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var first = new Form { Text = "First selectable document" })
            using (var second = new Form { Text = "Second selectable document" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                model.AddDocument(first, groupId);
                model.AddDocument(second, groupId);
                host.RefreshLayout();

                if (!host.TryGetDocumentTab(first, out var firstTab))
                    throw new InvalidOperationException("The first document was not attached to the native tab group.");
                if (!host.TryGetDocumentTab(second, out var secondTab))
                    throw new InvalidOperationException("The second document was not attached to the native tab group.");
                if (!host.TryGetGroupTabControl(groupId, out var tabs))
                    throw new InvalidOperationException("The expected native tab group was not created.");

                int activeDocumentChanged = 0;
                host.ActiveDocumentChanged += (_, __) => activeDocumentChanged++;

                tabs.SelectedTab = firstTab;
                Assert(ReferenceEquals(model.ActiveDocument, first) &&
                    ReferenceEquals(host.ActiveDocument, first),
                    "Selecting the first tab did not update the model's active document.");

                tabs.SelectedTab = secondTab;
                Assert(ReferenceEquals(model.ActiveDocument, second) &&
                    ReferenceEquals(host.ActiveDocument, second),
                    "Selecting the second tab did not update the model's active document.");
                Assert(activeDocumentChanged >= 2,
                    "User tab selection did not publish active-document change notifications.");
            }
        }


        private static void TestNativeDocumentHostDocumentFacade()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var rootGroup = model.ActiveGroupId;
            var secondGroup = model.CreateSplitGroup(rootGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.50);
            using (var first = new Form { Text = "Facade first document" })
            using (var second = new Form { Text = "Facade second document" })
            using (var unattached = new Form { Text = "Not hosted" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                host.AddDocument(first);
                host.AddDocument(second, secondGroup);

                Assert(host.DocumentCount == 2 && host.ContainsDocument(first) && host.ContainsDocument(second),
                    "The native host did not register both Forms through its public AddDocument API.");
                var documents = host.GetDocuments();
                Assert(documents.Length == 2 && documents.Contains(first) && documents.Contains(second),
                    "The native host did not enumerate the exact hosted Form instances.");
                Assert(!host.ContainsDocument(unattached) && !host.SelectDocument(unattached),
                    "The native host reported or selected a Form that it does not own.");

                Assert(host.SelectDocument(first) && ReferenceEquals(host.ActiveDocument, first),
                    "Selecting the first hosted Form did not activate its native tab.");
                Assert(host.SelectDocument(second) && ReferenceEquals(host.ActiveDocument, second),
                    "Selecting the second hosted Form did not activate its native tab.");

                Expect<InvalidOperationException>(() => host.AddDocument(first, rootGroup));
                Assert(host.DocumentCount == 2,
                    "Rejecting duplicate registration changed native host membership.");
            }
        }


                private static void TestNativeDocumentHostPublishesActiveDocumentChanges()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var first = new Form { Text = "First active document" })
            using (var second = new Form { Text = "Second active document" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                var changes = 0;
                host.ActiveDocumentChanged += (_, __) => changes++;

                host.AddDocument(first);
                Assert(changes == 1 && ReferenceEquals(host.ActiveDocument, first),
                    "Adding the first Page did not publish its active-document change exactly once.");

                host.AddDocument(second);
                Assert(changes == 2 && ReferenceEquals(host.ActiveDocument, second),
                    "Adding a second Page did not publish its active-document change exactly once.");

                Assert(host.SelectDocument(first) && changes == 3 &&
                    ReferenceEquals(host.ActiveDocument, first),
                    "Selecting another Page did not publish its active-document change exactly once.");
            }
        }

        private static void TestNativeDocumentHostTracksModelMembershipAutomatically()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var document = new Form { Text = "Model-driven native Page" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                model.AddDocument(document, model.ActiveGroupId);
                Assert(host.ContainsDocument(document) && host.DocumentCount == 1 &&
                    !document.TopLevel && document.Parent is TabPage && document.Parent.Parent is TabControl,
                    "The native host did not react to shared-model membership without an explicit refresh.");

                Assert(model.RemoveDocument(document), "The shared model did not remove the registered Page.");
                Assert(!host.ContainsDocument(document) && host.DocumentCount == 0 && document.TopLevel,
                    "The native host did not detach the removed Page and restore its original top-level state.");
            }
        }

        private static void TestNativeDocumentHostPageContract()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var first = new Form { Text = "Native Page contract first" })
            using (var second = new Form { Text = "Native Page contract second" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                DXS.PCE.Main.Docking.INativeDocumentPageHost pageHost = host;
                pageHost.AddDocument(first);
                pageHost.AddDocument(second);
                Assert(pageHost.ContainsDocument(first) && pageHost.ContainsDocument(second) &&
                    pageHost.GetDocuments().Length == 2 &&
                    ReferenceEquals(pageHost.ActiveDocument, second),
                    "The native Page host contract did not expose the exact registered documents.");
                Assert(pageHost.SelectDocument(first),
                    "The native Page host contract could not activate the exact registered Form.");
                Assert(pageHost.CanCreateHorizontalGroup(second) &&
                    pageHost.CanCreateVerticalGroup(second) &&
                    pageHost.CreateNewHorizontalGroup(second) &&
                    model.GetGroups().Count == 2 &&
                    ReferenceEquals(pageHost.ActiveDocument, second),
                    "The shell-neutral Page host contract did not create and activate a horizontal group.");
                Assert(pageHost.CanMoveDocumentToAdjacentGroup(second, false) &&
                    pageHost.MoveDocumentToAdjacentGroup(second, false) &&
                    pageHost.CanMoveDocumentToAdjacentGroup(second, true) &&
                    pageHost.MoveDocumentToAdjacentGroup(second, true),
                    "The shell-neutral Page host contract did not move the exact Form between adjacent groups.");
                Assert(pageHost.CreateNewVerticalGroup(second) && model.GetGroups().Count == 3,
                    "The shell-neutral Page host contract did not create a vertical group.");
                Assert(pageHost.RequestDocumentClose(first) && first.IsDisposed &&
                    pageHost.GetDocuments().Length == 1,
                    "The native Page host contract did not preserve the accepted Form.Close lifecycle.");
            }
        }

private static void TestNativeDocumentTabCloseAffordances()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var document = new Form { Text = "Closable native tab" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                host.AddDocument(document);
                System.Windows.Forms.TabControl tabs;
                Assert(host.TryGetGroupTabControl(groupId, out tabs),
                    "The native document group did not create its tab control.");
                var nativeTabs = tabs as DXS.PCE.Main.Docking.NativeDocumentTabControl;
                Assert(nativeTabs != null &&
                    nativeTabs.DrawMode == System.Windows.Forms.TabDrawMode.OwnerDrawFixed &&
                    nativeTabs.CloseButtonVisible && nativeTabs.CloseOnMiddleButtonClick,
                    "The native document tabs do not expose the close glyph and middle-click affordances.");

                host.CloseButtonVisible = false;
                host.CloseOnMiddleButtonClick = false;
                Assert(!nativeTabs.CloseButtonVisible && !nativeTabs.CloseOnMiddleButtonClick,
                    "The host did not propagate tab close settings to existing groups.");
                host.CloseButtonVisible = true;
                host.CloseOnMiddleButtonClick = true;

                var cancelClose = true;
                document.FormClosing += (_, e) => e.Cancel = cancelClose;
                Assert(!nativeTabs.RequestCloseTab(0) && host.ContainsDocument(document) && !document.IsDisposed,
                    "A canceled tab close removed or disposed the hosted document.");

                cancelClose = false;
                Assert(nativeTabs.RequestCloseTab(0) && !host.ContainsDocument(document),
                    "An accepted tab close did not remove the hosted document.");
            }
        }


        private static void TestNativeDocumentHostDropDownDocumentList()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var first = new Form { Text = "Duplicate document title" })
            using (var second = new Form { Text = "Duplicate document title" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                host.AddDocument(first);
                host.AddDocument(second);
                Assert(host.DropDownButtonVisible && host.DocumentListButton.DropDownItems.Count == 2,
                    "The native document dropdown did not list all hosted Forms.");
                var firstItem = host.DocumentListButton.DropDownItems[0] as System.Windows.Forms.ToolStripMenuItem;
                var secondItem = host.DocumentListButton.DropDownItems[1] as System.Windows.Forms.ToolStripMenuItem;
                Assert(firstItem != null && secondItem != null &&
                    ReferenceEquals(firstItem.Tag, first) && ReferenceEquals(secondItem.Tag, second),
                    "The native document dropdown resolved duplicate captions by text instead of Form identity.");

                secondItem.PerformClick();
                Assert(ReferenceEquals(host.ActiveDocument, second),
                    "Selecting a dropdown entry did not activate its exact Form.");

                second.Text = "Renamed document";
                Assert(host.DocumentListButton.DropDownItems[1].Text == "Renamed document",
                    "The native document dropdown did not track document title changes.");

                host.DropDownButtonVisible = false;
                Assert(!host.DocumentListButton.Visible && !host.DropDownButtonVisible,
                    "The native document dropdown visibility setting was not applied.");
                host.DropDownButtonVisible = true;
                Assert(host.DocumentListButton.Visible && host.DropDownButtonVisible,
                    "The native document dropdown could not be restored.");
            }
        }


        private static void TestNativeDocumentHostContextMenuAndGroupOperations()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var first = new Form { Text = "Context first" })
            using (var second = new Form { Text = "Context second" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                host.AddDocument(first);
                host.AddDocument(second);

                System.Windows.Forms.TabControl tabs;
                Assert(host.TryGetGroupTabControl(model.ActiveGroupId, out tabs),
                    "The native document group did not create its tab control.");
                var nativeTabs = tabs as DXS.PCE.Main.Docking.NativeDocumentTabControl;
                var menu = nativeTabs == null ? null : nativeTabs.ContextMenuStrip;
                Assert(menu != null && menu.Items.Count == 7 &&
                    menu.Items[0].Text == "Close" &&
                    menu.Items[1].Text == "Move Next" &&
                    menu.Items[2].Text == "Move Previous" &&
                    menu.Items[3].Text == "New Horizontal Tab Group" &&
                    menu.Items[4].Text == "New Vertical Tab Group" &&
                    menu.Items[5] is System.Windows.Forms.ToolStripSeparator &&
                    menu.Items[6].Text == "Cancel",
                    "The native tab context menu does not preserve the legacy command set and order.");

                Assert(host.CanCreateHorizontalGroup(second) && host.CanCreateVerticalGroup(second),
                    "The native host did not enable group creation for a hosted document.");
                Assert(host.CreateNewHorizontalGroup(second) && host.GroupCount == 2 &&
                    ReferenceEquals(host.ActiveDocument, second),
                    "New Horizontal Tab Group did not move the active document into a new group.");
                Assert(host.CanMoveDocumentToAdjacentGroup(first, true) &&
                    host.MoveDocumentToAdjacentGroup(first, true) &&
                    ReferenceEquals(host.ActiveDocument, first),
                    "Move Next did not move the exact document into the adjacent group.");
                Assert(host.CanMoveDocumentToAdjacentGroup(first, false) &&
                    host.MoveDocumentToAdjacentGroup(first, false),
                    "Move Previous did not return the exact document to the previous group.");
                Assert(host.CreateNewVerticalGroup(second) && host.GroupCount == 3,
                    "New Vertical Tab Group did not create and activate a vertical group.");
            }
        }

        private static void TestNativeDocumentHostCloseMaintainsActiveDocument()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var first = new Form { Text = "Remaining native document" })
            using (var second = new Form { Text = "Active native document" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                model.AddDocument(first, groupId);
                model.AddDocument(second, groupId);
                host.RefreshLayout();

                var activeDocumentChanges = 0;
                host.ActiveDocumentChanged += (_, __) => activeDocumentChanges++;
                FormClosingEventHandler cancelClose = (_, e) => e.Cancel = true;
                second.FormClosing += cancelClose;

                Assert(!host.RequestDocumentClose(second),
                    "A canceled close of the active document was reported as successful.");
                Assert(ReferenceEquals(model.ActiveDocument, second) &&
                    ReferenceEquals(host.ActiveDocument, second) && host.DocumentCount == 2,
                    "Canceling the active document close changed active selection or removed the document.");

                second.FormClosing -= cancelClose;
                Assert(host.RequestDocumentClose(second),
                    "The active document could not be closed after its cancellation handler was removed.");
                Assert(second.IsDisposed && ReferenceEquals(model.ActiveDocument, first) &&
                    ReferenceEquals(host.ActiveDocument, first) && host.DocumentCount == 1,
                    "Accepting the active document close did not activate the remaining document.");
                Assert(activeDocumentChanges >= 1,
                    "Closing the active document did not publish an active-document change.");
            }
        }

        private static void TestDocumentLayoutActivateEmptyGroup()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var firstDocument = new object();
            model.AddDocument(firstDocument, model.ActiveGroupId);
            var emptyGroup = model.CreateSplitGroup(model.ActiveGroupId,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, true);

            Assert(model.ActivateGroup(emptyGroup), "An existing empty group could not be activated.");
            Assert(model.ActiveGroupId == emptyGroup && model.ActiveDocument == null,
                "Activating an empty group did not clear the active document.");
            Assert(!model.ActivateGroup("missing-group"), "A nonexistent group was unexpectedly activated.");
        }

        private static void TestDocumentLayoutUpdateSplitRatio()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var firstGroup = model.ActiveGroupId;
            var secondGroup = model.CreateSplitGroup(firstGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.4);
            var thirdGroup = model.CreateSplitGroup(firstGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, false, 0.6);

            Assert(model.UpdateSplitRatio(firstGroup, secondGroup, 0.3),
                "The split ratio between two groups on opposite sides of the outer split was not updated.");
            var tree = model.GetLayoutTree();
            Assert(Math.Abs(tree.Ratio.Value - 0.3) < 0.000001,
                "The outer split ratio was not updated by descendant group identity.");

            Assert(model.UpdateSplitRatio(thirdGroup, firstGroup, 0.25),
                "The split ratio between two descendant groups was not updated.");
            tree = model.GetLayoutTree();
            Assert(tree.First != null && Math.Abs(tree.First.Ratio.Value - 0.25) < 0.000001,
                "The nested split ratio was not updated by descendant group identity.");

            Assert(model.UpdateSplitRatio(firstGroup, thirdGroup, 0.2),
                "The reversed group order did not resolve the same nested split.");
            tree = model.GetLayoutTree();
            Assert(tree.First != null && Math.Abs(tree.First.Ratio.Value - 0.8) < 0.000001,
                "Reversing group order did not invert the stored nested first-child ratio.");
            Expect<ArgumentOutOfRangeException>(() => model.UpdateSplitRatio(firstGroup, secondGroup, 1.0));
        }

        private static void TestNativeDocumentHostShutdownSnapshot()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var first = new Form { Text = "Cancel during shutdown" })
            using (var second = new Form { Text = "Close during shutdown" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                model.AddDocument(first, groupId);
                model.AddDocument(second, groupId);
                host.RefreshLayout();
                var shutdownObserved = false;
                first.FormClosing += (_, e) =>
                {
                    if (host.IsShuttingDown) shutdownObserved = true;
                    e.Cancel = true;
                };
                second.FormClosing += (_, _) => shutdownObserved = shutdownObserved || host.IsShuttingDown;

                Assert(!host.CloseAllDocuments(), "A canceled document did not make the shutdown result incomplete.");
                Assert(shutdownObserved && !host.IsShuttingDown,
                    "The shutdown state was not visible during close handlers or was not reset afterward.");
                Assert(!first.IsDisposed && second.IsDisposed && host.DocumentCount == 1,
                    "Shutdown did not retain only the document whose close was canceled.");
            }
        }


        private sealed class ThrowingNativeDocumentHost : DXS.PCE.Main.Docking.NativeDocumentHost
        {
            public ThrowingNativeDocumentHost(DXS.PCE.Main.Docking.DocumentGroupLayoutModel model)
                : base(model) { }

            protected override void CloseDocument(Form document)
            {
                throw new InvalidOperationException("Synthetic close-operation failure.");
            }
        }

        private static void TestNativeDocumentHostShutdownResetsAfterException()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            using (var document = new Form { Text = "Throw during shutdown" })
            using (var host = new ThrowingNativeDocumentHost(model))
            {
                host.AddDocument(document);
                Expect<InvalidOperationException>(() => host.CloseAllDocuments());
                Assert(!host.IsShuttingDown,
                    "The host remained in shutdown mode after a document close operation threw.");
                Assert(!document.IsDisposed && host.ContainsDocument(document) && host.DocumentCount == 1,
                    "A failed close operation unexpectedly disposed or detached the document.");
            }
        }

        private static void TestNativeDocumentHostCanBeRecreated()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var document = new Form { Text = "Rehost after disposal" })
            {
                model.AddDocument(document, groupId);
                var firstHost = new DXS.PCE.Main.Docking.NativeDocumentHost(model);
                Assert(firstHost.ContainsDocument(document) && !document.TopLevel,
                    "The first host did not attach the model document.");
                firstHost.Dispose();
                Assert(document.TopLevel && document.Parent == null,
                    "Disposing the first host did not restore the original top-level Form state.");
                Assert(model.GetGroups().SelectMany(group => group.Documents).Any(item => ReferenceEquals(item, document)),
                    "Disposing the visual host unexpectedly removed the document from the shared layout model.");
                using (var secondHost = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
                {
                    Assert(secondHost.ContainsDocument(document) && !document.TopLevel,
                        "A replacement host did not reattach the document retained by the layout model.");
                    Assert(ReferenceEquals(secondHost.ActiveDocument, document),
                        "The replacement host did not preserve the model's active document.");
                }
                Assert(document.TopLevel && document.Parent == null,
                    "Disposing the replacement host did not restore the Form's original parentage.");
            }
        }

        private static void TestNativeDocumentHostDisposalDetachesModelEvents()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = model.ActiveGroupId;
            using (var original = new Form { Text = "Original document" })
            using (var addedAfterDispose = new Form { Text = "Added after host disposal" })
            {
                model.AddDocument(original, groupId);
                var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model);
                Assert(host.ContainsDocument(original),
                    "The host did not attach the original model document before disposal.");
                host.Dispose();
                Assert(host.DocumentCount == 0 && original.TopLevel && original.Parent == null,
                    "Disposing the host did not detach its visual document state.");
                model.AddDocument(addedAfterDispose, groupId);
                Assert(host.DocumentCount == 0 && addedAfterDispose.TopLevel && addedAfterDispose.Parent == null,
                    "A disposed host continued reacting to model membership events.");
                Assert(model.GetGroups().SelectMany(group => group.Documents).Any(item => ReferenceEquals(item, original)) &&
                    model.GetGroups().SelectMany(group => group.Documents).Any(item => ReferenceEquals(item, addedAfterDispose)),
                    "Disposing the visual host unexpectedly changed shared model membership.");
                host.Dispose();
                Assert(host.DocumentCount == 0,
                    "Repeated disposal changed the already-detached host state.");
            }
        }

        private static void TestNativeDocumentHostRestoresMdiParent()
        {
            using (var mdiParent = new Form { IsMdiContainer = true })
            using (var document = new Form { Text = "Restore original MDI parent" })
            {
                mdiParent.Show();
                document.MdiParent = mdiParent;
                document.Show();
                var originalMdiParent = document.MdiParent;
                var originalTopLevel = document.TopLevel;
                var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
                model.AddDocument(document, model.ActiveGroupId);
                var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model);
                host.RefreshLayout();

                Assert(document.MdiParent == null && !document.TopLevel,
                    "The MDI document was not detached before native hosting.");
                host.Dispose();
                Assert(ReferenceEquals(document.MdiParent, originalMdiParent) &&
                    document.TopLevel == originalTopLevel,
                    "Disposing the native host did not restore the original MDI parent state. " +
                    "MdiParent restored: " + ReferenceEquals(document.MdiParent, originalMdiParent) +
                    "; TopLevel: " + document.TopLevel + "; OriginalTopLevel: " + originalTopLevel + ".");
            }
        }
        private static void TestNativeDocumentHostRestoresOriginalParent()
        {
            using (var originalParent = new Panel())
            using (var document = new Form
            {
                Text = "Restore original embedded parent",
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                Dock = DockStyle.Left
            })
            {
                originalParent.Controls.Add(document);
                var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
                model.AddDocument(document, model.ActiveGroupId);
                var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model);
                host.RefreshLayout();

                Assert(!document.TopLevel && !ReferenceEquals(document.Parent, originalParent),
                    "The embedded Form was not transferred out of its original parent.");
                host.Dispose();

                Assert(!document.TopLevel && ReferenceEquals(document.Parent, originalParent),
                    "Disposing the native host did not restore the original embedded parent.");
                Assert(document.Dock == DockStyle.Left && document.FormBorderStyle == FormBorderStyle.FixedSingle,
                    "Disposing the native host did not restore the original Form docking and border properties.");
            }
        }

        private static void TestDocumentGroupLayoutStoreRoundTrip()
        {
            var directory = Path.Combine(Path.GetTempPath(), "PceDocumentLayoutTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var projectFilePath = Path.Combine(directory, "TestProject.prj");
            var path = Path.Combine(directory, "TestProject.document-layout.native.xml");

            try
            {
                var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
                var firstGroupId = source.ActiveGroupId;
                var first = new object();
                var second = new object();
                source.AddDocument(first, firstGroupId);
                source.AddDocument(second, firstGroupId);

                var secondGroupId = source.CreateSplitGroup(firstGroupId,
                    DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.35);
                var third = new object();
                source.AddDocument(third, secondGroupId);
                source.ActivateDocument(second);

                var state = source.CaptureState(document =>
                    ReferenceEquals(document, first) ? "document-1" :
                    ReferenceEquals(document, second) ? "document-2" : "document-3");

                DXS.PCE.Main.Docking.DocumentGroupLayoutStore.Save(projectFilePath, state);
                DXS.PCE.Main.Docking.DocumentGroupLayoutStore.Save(projectFilePath, state);
                var loaded = DXS.PCE.Main.Docking.DocumentGroupLayoutStore.Load(projectFilePath);
                Assert(loaded != null, "The saved document layout was not loaded.");
                Assert(!loaded.Root.IsGroup &&
                    loaded.Root.Orientation == DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal &&
                    Math.Abs(loaded.Root.Ratio.Value - 0.35) < 0.000001,
                    "The persisted split orientation or ratio was not preserved.");
                Assert(loaded.Root.First.GroupId == firstGroupId &&
                    loaded.Root.Second.GroupId == secondGroupId,
                    "The persisted nested group order was not preserved.");
                Assert(DXS.PCE.Main.Docking.DocumentGroupLayoutStore.Load(
                    Path.Combine(directory, "OtherProject.prj")) == null,
                    "A different project file incorrectly reused this project's layout.");

                var restored = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
                var pending = restored.BeginRestore(loaded);
                var restoredFirst = new object();
                var restoredSecond = new object();
                var restoredThird = new object();
                Assert(restored.TryRegisterRestoredDocument(pending, "document-2", restoredSecond),
                    "The saved active document could not be registered.");
                Assert(restored.TryRegisterRestoredDocument(pending, "document-3", restoredThird),
                    "The document in the second group could not be registered.");
                Assert(restored.TryRegisterRestoredDocument(pending, "document-1", restoredFirst),
                    "The earlier document could not be registered after the active document.");
                Assert(pending.IsComplete, "The delayed document restore did not complete.");

                var firstGroup = restored.GetGroups().Single(group => group.Id == firstGroupId);
                var secondGroup = restored.GetGroups().Single(group => group.Id == secondGroupId);
                Assert(firstGroup.Documents.Count == 2 &&
                    ReferenceEquals(firstGroup.Documents[0], restoredFirst) &&
                    ReferenceEquals(firstGroup.Documents[1], restoredSecond),
                    "The per-group document order was not restored.");
                Assert(ReferenceEquals(firstGroup.ActiveDocument, restoredSecond),
                    "The saved active document was not restored.");
                Assert(secondGroup.Documents.Count == 1 &&
                    ReferenceEquals(secondGroup.Documents[0], restoredThird),
                    "The second group's document membership was not restored.");

                File.WriteAllText(path,
                    "<!DOCTYPE DocumentLayout [<!ENTITY x SYSTEM \"file:///layout-secret.txt\">]>" +
                    "<DocumentLayout version=\"1\" activeGroupId=\"group\"><Tree><Group id=\"group\" /></Tree><Groups /></DocumentLayout>");
                Expect<System.Xml.XmlException>(() => DXS.PCE.Main.Docking.DocumentGroupLayoutStore.Load(projectFilePath));
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static void TestDocumentLayoutCompleteRestoreSkippingMissing()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groupId = source.ActiveGroupId;
            var first = new object();
            var second = new object();
            source.AddDocument(first, groupId);
            source.AddDocument(second, groupId);
            var state = source.CaptureState(document =>
                ReferenceEquals(document, first) ? "keep-this-page" : "missing-page");

            var restored = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var pending = restored.BeginRestore(state);
            var restoredFirst = new object();
            Assert(restored.TryRegisterRestoredDocument(pending, "keep-this-page", restoredFirst),
                "The available document could not be registered.");

            int skipped = restored.CompleteRestoreSkippingMissing(pending);
            Assert(skipped == 1 && pending.IsComplete,
                "The pending restore did not discard exactly the unresolved document.");
            var group = restored.GetGroups().Single(item => item.Id == groupId);
            Assert(group.Documents.Count == 1 && ReferenceEquals(group.Documents[0], restoredFirst),
                "Skipping an unavailable document removed a valid document or its saved group.");
            Assert(ReferenceEquals(group.ActiveDocument, restoredFirst),
                "The retained document did not become the group's active document.");
        }

        private static void TestDocumentLayoutDelayedRestore()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var root = source.ActiveGroupId;
            var first = new object();
            var second = new object();
            source.AddDocument(first, root);
            source.AddDocument(second, root);
            var sideGroup = source.CreateSplitGroup(root,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true);
            var third = new object();
            source.AddDocument(third, sideGroup);
            var state = source.CaptureState(document =>
                ReferenceEquals(document, first) ? "page-1" :
                ReferenceEquals(document, second) ? "page-2" : "page-3");

            var restored = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var pending = restored.BeginRestore(state);
            Assert(restored.GetGroups().Count == 2 &&
                restored.GetGroups().All(group => group.Documents.Count == 0),
                "BeginRestore should recreate all groups before any Page is opened.");
            Assert(pending.RemainingDocumentCount == 3 && !pending.IsComplete,
                "The pending restore did not retain all unopened document keys.");

            Assert(restored.TryRegisterRestoredDocument(pending, "page-2", second),
                "The second delayed Page could not be registered.");
            Assert(pending.RemainingDocumentCount == 2 && !pending.IsComplete,
                "Registering one Page did not leave two pending documents.");
            Assert(restored.TryRegisterRestoredDocument(pending, "page-3", third),
                "The third delayed Page could not be registered.");
            Assert(restored.TryRegisterRestoredDocument(pending, "page-1", first),
                "The first delayed Page could not be registered.");
            Assert(pending.IsComplete && pending.RemainingDocumentCount == 0,
                "The pending restore did not complete after all Pages were registered.");
            var restoredRoot = restored.GetGroups().Single(group => group.Id == root);
            Assert(restoredRoot.Documents.Count == 2 &&
                ReferenceEquals(restoredRoot.Documents[0], first) &&
                ReferenceEquals(restoredRoot.Documents[1], second),
                "Opening Pages out of order changed their saved order within a document group.");
            Assert(restored.GetGroups().Sum(group => group.Documents.Count) == 3,
                "Delayed restore did not populate all saved documents.");
            Assert(!restored.TryRegisterRestoredDocument(pending, "unknown", new object()),
                "A document absent from the saved layout was unexpectedly registered.");
        }

        private static void TestDocumentLayoutSupersededPendingRestore()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var sourceDocument = new object();
            source.AddDocument(sourceDocument, source.ActiveGroupId);
            var state = source.CaptureState(_ => "document");

            var restored = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var oldPending = restored.BeginRestore(state);
            var currentPending = restored.BeginRestore(state);
            var document = new object();

            Assert(!restored.TryRegisterRestoredDocument(oldPending, "document", document),
                "A superseded pending restore was allowed to mutate the current layout.");
            Assert(oldPending.RemainingDocumentCount == 1,
                "The superseded pending restore unexpectedly consumed its document key.");
            Assert(restored.TryRegisterRestoredDocument(currentPending, "document", document),
                "The current pending restore could not register its document.");
        }

        private static void TestDocumentLayoutDelayedRestoreDuplicateInstance()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var group = source.ActiveGroupId;
            var first = new object();
            var second = new object();
            source.AddDocument(first, group);
            source.AddDocument(second, group);
            var state = source.CaptureState(document =>
                ReferenceEquals(document, first) ? "first" : "second");

            var restored = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var pending = restored.BeginRestore(state);
            var alreadyRegistered = new object();
            restored.AddDocument(alreadyRegistered, restored.ActiveGroupId);
            Expect<InvalidOperationException>(() =>
                restored.TryRegisterRestoredDocument(pending, "first", alreadyRegistered));
            Assert(pending.RemainingDocumentCount == 2,
                "A rejected duplicate Page instance incorrectly consumed a pending document key.");
            Assert(restored.TryRegisterRestoredDocument(pending, "first", first),
                "A valid Page could not be registered after a duplicate-instance rejection.");
        }

        private static void TestDocumentLayoutDelayedRestoreActiveDocument()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var group = source.ActiveGroupId;
            var first = new object();
            var savedActive = new object();
            source.AddDocument(first, group);
            source.AddDocument(savedActive, group);
            var state = source.CaptureState(document =>
                ReferenceEquals(document, first) ? "first" : "saved-active");

            var restored = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var pending = restored.BeginRestore(state);
            Assert(restored.TryRegisterRestoredDocument(pending, "first", first),
                "The first Page could not be registered.");
            Assert(ReferenceEquals(restored.ActiveDocument, first),
                "The first available Page should be a temporary active fallback.");
            Assert(restored.TryRegisterRestoredDocument(pending, "saved-active", savedActive),
                "The saved active Page could not be registered.");
            Assert(ReferenceEquals(restored.ActiveDocument, savedActive),
                "The saved active Page did not supersede the temporary fallback when it opened later.");
        }

        private static void TestDocumentLayoutInitialGroup()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var groups = model.GetGroups();
            Assert(groups.Count == 1 && groups[0].Documents.Count == 0 && model.ActiveGroupId == groups[0].Id,
                "The initial layout must contain one active empty group.");
        }

        private static void TestDocumentLayoutSplitGroups()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var first = model.ActiveGroupId;
            var second = model.CreateSplitGroup(first, DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true);
            var third = model.CreateSplitGroup(first, DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, false);
            var groups = model.GetGroups();
            Assert(groups.Count == 3 && groups[0].Id == third && groups[1].Id == first && groups[2].Id == second,
                "Nested split insertion did not preserve requested group order.");
            Assert(groups[0].ParentSplitOrientation == DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical &&
                groups[1].ParentSplitOrientation == DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical &&
                groups[2].ParentSplitOrientation == DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal,
                "Nested split orientation was not retained for each group.");
        }

        private static void TestDocumentLayoutReferenceIdentity()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var first = new EqualDocument("same");
            var second = new EqualDocument("same");
            model.AddDocument(first, model.ActiveGroupId);
            model.AddDocument(second, model.ActiveGroupId);
            Assert(model.GetGroups()[0].Documents.Count == 2 && ReferenceEquals(model.ActiveDocument, second),
                "Distinct document instances with value equality were merged or the active document is wrong.");
        }

        private static void TestDocumentLayoutMoveAndActivate()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var firstGroup = model.ActiveGroupId;
            var secondGroup = model.CreateSplitGroup(firstGroup, DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, true);
            var first = new object();
            var second = new object();
            model.AddDocument(first, firstGroup);
            model.AddDocument(second, secondGroup);
            Assert(model.MoveDocument(first, secondGroup), "Moving a registered document failed.");
            Assert(model.GetGroups()[0].Documents.Count == 0 && model.GetGroups()[1].Documents.Count == 2,
                "Document membership was not moved between groups.");
            Assert(ReferenceEquals(model.ActiveDocument, first), "The moved document did not become active.");
            Assert(model.ActivateDocument(second) && ReferenceEquals(model.ActiveDocument, second),
                "Activating a document did not update the active document.");
        }



        private static void TestDocumentLayoutRejectsInvalidOrientation()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            Expect<ArgumentOutOfRangeException>(() => model.CreateSplitGroup(model.ActiveGroupId,
                (DXS.PCE.Main.Docking.DocumentGroupSplitOrientation)99, true));
            Assert(model.GetGroups().Count == 1, "An invalid split orientation changed the document layout.");
        }

        private static void TestDocumentLayoutActiveDocumentEvents()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var activeChanges = 0;
            model.ActiveDocumentChanged += (_, _) => activeChanges++;
            var firstGroup = model.ActiveGroupId;
            var first = new object();
            model.AddDocument(first, firstGroup);
            Assert(activeChanges == 1, "Adding the first active document did not raise ActiveDocumentChanged.");
            var secondGroup = model.CreateSplitGroup(firstGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true);
            var second = new object();
            model.AddDocument(second, secondGroup);
            Assert(activeChanges == 2, "Switching to another group's document did not raise ActiveDocumentChanged.");
            Assert(model.ActivateDocument(first) && activeChanges == 3,
                "Selecting a document in the same group did not raise ActiveDocumentChanged.");
            Assert(model.RemoveDocument(first) && activeChanges == 4,
                "Removing the active document did not raise ActiveDocumentChanged.");
        }

        private static void TestDocumentLayoutStateRoundTrip()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var root = source.ActiveGroupId;
            var first = new object();
            var second = new object();
            source.AddDocument(first, root);
            source.AddDocument(second, root);
            var side = source.CreateSplitGroup(root,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, true, 0.40);
            var third = new object();
            source.AddDocument(third, side);
            source.ActivateDocument(second);

            var state = source.CaptureState(document =>
                ReferenceEquals(document, first) ? "first" :
                ReferenceEquals(document, second) ? "second" : "third");

            var restored = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            restored.RestoreState(state, key =>
                key == "first" ? first : key == "second" ? second : key == "third" ? third : null);

            var sourceGroups = source.GetGroups();
            var groups = restored.GetGroups();
            Assert(groups.Count == sourceGroups.Count &&
                groups.Select(group => group.Id).SequenceEqual(sourceGroups.Select(group => group.Id)),
                "Restoring the saved state did not preserve the saved nested group order and identities.");
            Assert(groups[0].Id == root && groups[1].Id == side,
                "The restored group order no longer matches the source model's first/second split-child order.");
            Assert(groups[1].ParentSplitOrientation == DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical &&
                groups[1].ParentSplitRatio == 0.40,
                "Restoring the saved state did not preserve the split orientation and ratio.");
            Assert(groups[0].Documents.Count == 2 && ReferenceEquals(groups[0].Documents[0], first) &&
                ReferenceEquals(groups[0].Documents[1], second),
                "Restoring the saved state did not preserve document order and identity.");
            Assert(ReferenceEquals(restored.ActiveDocument, second) && restored.ActiveGroupId == root,
                "Restoring the saved state did not preserve the active group and document.");
            Assert(ReferenceEquals(groups[1].ActiveDocument, third),
                "Restoring the saved state did not preserve the active document of an inactive group.");
        }

        private static void TestDocumentLayoutRestoreEvents()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var sourceDocument = new object();
            source.AddDocument(sourceDocument, source.ActiveGroupId);
            var state = source.CaptureState(_ => "source-document");

            var target = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var targetDocument = new object();
            target.AddDocument(targetDocument, target.ActiveGroupId);
            var groupChanges = 0;
            var documentChanges = 0;
            var membershipChanges = 0;
            target.ActiveGroupChanged += (_, _) => groupChanges++;
            target.ActiveDocumentChanged += (_, _) => documentChanges++;
            target.DocumentMembershipChanged += (_, _) => membershipChanges++;

            target.RestoreState(state, _ => sourceDocument);

            Assert(groupChanges == 1 && documentChanges == 1 && membershipChanges == 1,
                "Restoring a different layout did not publish each expected change event exactly once.");
            Assert(ReferenceEquals(target.ActiveDocument, sourceDocument),
                "The restore events were raised without applying the restored active document.");
        }

        private static void TestDocumentLayoutCaptureValidatesKeys()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var firstGroup = model.ActiveGroupId;
            var first = new object();
            var second = new object();
            model.AddDocument(first, firstGroup);
            model.AddDocument(second, firstGroup);

            Expect<InvalidOperationException>(() => model.CaptureState(_ => "same-key"));
            Expect<InvalidOperationException>(() => model.CaptureState(document =>
                ReferenceEquals(document, first) ? string.Empty : "second-key"));
            Assert(model.GetGroups()[0].Documents.Count == 2 &&
                ReferenceEquals(model.ActiveDocument, second),
                "Rejecting invalid persistence keys changed the live document layout.");
        }

        private static void TestDocumentLayoutRestoreIsAtomic()
        {
            var source = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var sourceDocument = new object();
            source.AddDocument(sourceDocument, source.ActiveGroupId);
            var state = source.CaptureState(_ => "unresolvable");

            var target = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var targetGroup = target.ActiveGroupId;
            var existingDocument = new object();
            target.AddDocument(existingDocument, targetGroup);
            Expect<ArgumentException>(() => target.RestoreState(state, _ => null));

            Assert(target.GetGroups().Count == 1 && target.ActiveGroupId == targetGroup &&
                ReferenceEquals(target.ActiveDocument, existingDocument) &&
                target.GetGroups()[0].Documents.Count == 1,
                "A failed restore partially replaced the existing document layout.");

            var invalidDocuments = new System.Collections.Generic.List<DXS.PCE.Main.Docking.DocumentGroupDocumentState>
            {
                new DXS.PCE.Main.Docking.DocumentGroupDocumentState("unresolvable", false)
            };
            var invalidGroups = new System.Collections.Generic.List<DXS.PCE.Main.Docking.DocumentGroupState>
            {
                new DXS.PCE.Main.Docking.DocumentGroupState(state.Groups[0].Id, invalidDocuments)
            };
            var invalidActiveState = new DXS.PCE.Main.Docking.DocumentGroupLayoutState(
                state.Root, state.ActiveGroupId, invalidGroups);
            Expect<ArgumentException>(() => target.RestoreState(invalidActiveState, _ => new object()));
            Assert(target.GetGroups().Count == 1 && target.ActiveGroupId == targetGroup &&
                ReferenceEquals(target.ActiveDocument, existingDocument),
                "A saved non-empty group without exactly one active document was accepted.");
        }

        private static void TestDocumentLayoutTreeSnapshot()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var rootGroup = model.ActiveGroupId;
            var rightGroup = model.CreateSplitGroup(rootGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.65);
            var upperGroup = model.CreateSplitGroup(rootGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, false, 0.30);

            var tree = model.GetLayoutTree();
            Assert(!tree.IsGroup && tree.Orientation == DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal &&
                tree.Ratio == 0.65, "The root split orientation or ratio was not preserved.");
            Assert(tree.First != null && tree.First.Orientation == DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical &&
                tree.First.Ratio == 0.30, "The nested split orientation or ratio was not preserved.");
            Assert(tree.First.First != null && tree.First.First.IsGroup && tree.First.First.GroupId == upperGroup &&
                tree.First.Second != null && tree.First.Second.IsGroup && tree.First.Second.GroupId == rootGroup &&
                tree.Second != null && tree.Second.IsGroup && tree.Second.GroupId == rightGroup,
                "The recursive layout snapshot did not preserve the exact split tree topology.");
        }

        private static void TestDocumentLayoutSplitRatios()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var root = model.ActiveGroupId;
            var right = model.CreateSplitGroup(root,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, 0.65);
            var upper = model.CreateSplitGroup(root,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Vertical, false, 0.30);
            var groups = model.GetGroups();
            Assert(groups.Count == 3 && groups[0].Id == upper && groups[1].Id == root && groups[2].Id == right,
                "Nested split groups did not retain their requested order.");
            Assert(groups[0].ParentSplitRatio == 0.30 && groups[1].ParentSplitRatio == 0.30 &&
                groups[2].ParentSplitRatio == 0.65,
                "A group snapshot did not retain the ratio of its immediate parent split.");
        }

        private static void TestDocumentLayoutRejectsInvalidRatios()
        {
            var invalidRatios = new[] { 0.0, 1.0, -0.1, 1.1, double.NaN, double.PositiveInfinity, double.NegativeInfinity };
            foreach (var ratio in invalidRatios)
            {
                var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
                Expect<ArgumentOutOfRangeException>(() => model.CreateSplitGroup(model.ActiveGroupId,
                    DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true, ratio));
                Assert(model.GetGroups().Count == 1, "An invalid split ratio changed the document layout.");
            }
        }

        private static void TestDocumentLayoutRemoveActiveGroupEvents()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var rootGroup = model.ActiveGroupId;
            var rootDocument = new object();
            model.AddDocument(rootDocument, rootGroup);
            var activeDocumentChanges = 1;
            var activeGroupChanges = 0;
            model.ActiveDocumentChanged += (_, _) => activeDocumentChanges++;
            model.ActiveGroupChanged += (_, _) => activeGroupChanges++;

            var extraGroup = model.CreateSplitGroup(rootGroup,
                DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true);
            var extraDocument = new object();
            model.AddDocument(extraDocument, extraGroup);
            Assert(model.RemoveDocument(extraDocument), "The extra group's document could not be removed.");
            Assert(activeDocumentChanges == 3, "Removing the active group's last document did not publish its empty state.");
            Assert(model.RemoveEmptyGroup(extraGroup), "The now-empty active group could not be removed.");
            Assert(model.ActiveGroupId == rootGroup && ReferenceEquals(model.ActiveDocument, rootDocument),
                "Removing the active group did not activate the remaining group's document.");
            Assert(activeGroupChanges == 2, "Removing the active group did not raise ActiveGroupChanged.");
            Assert(activeDocumentChanges == 4,
                "Removing the active group did not raise ActiveDocumentChanged for the newly active document.");
        }

        private static void TestDocumentLayoutRemoveEmptyGroups()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var root = model.ActiveGroupId;
            var extra = model.CreateSplitGroup(root, DXS.PCE.Main.Docking.DocumentGroupSplitOrientation.Horizontal, true);
            Assert(model.RemoveEmptyGroup(extra), "An empty secondary group could not be removed.");
            Assert(model.GetGroups().Count == 1 && model.GetGroups()[0].Id == root,
                "Removing an empty group did not collapse its split node.");
            Assert(!model.RemoveEmptyGroup(root), "The final root group must remain.");
        }

        private sealed class EqualDocument
        {
            private readonly string value;
            internal EqualDocument(string value) { this.value = value; }
            public override bool Equals(object other)
            {
                var item = other as EqualDocument;
                return item != null && item.value == value;
            }
            public override int GetHashCode() { return value.GetHashCode(); }
        }

        private static void TestMdiFormTabHosting()
        {
            using (var mdiParent = new Form { IsMdiContainer = true })
            using (var tabHost = new Form())
            using (var tabs = new TabControl { Dock = DockStyle.Fill })
            using (var document = new Form { Text = "POU: Motor" })
            {
                var editorControl = new TextBox { Text = "legacy editor state", Dock = DockStyle.Fill };
                document.Controls.Add(editorControl);
                tabHost.Controls.Add(tabs);
                mdiParent.Show();
                tabHost.Show();
                document.MdiParent = mdiParent;
                document.Show();
                Assert(ReferenceEquals(document.MdiParent, mdiParent), "The test document did not enter the MDI container.");

                document.MdiParent = null;
                document.TopLevel = false;
                var tab = new TabPage(document.Text);
                tabs.TabPages.Add(tab);
                tab.Controls.Add(document);
                document.Dock = DockStyle.Fill;
                document.Show();
                tabs.SelectedTab = tab;

                Assert(document.MdiParent == null, "The hosted document still has an MDI parent.");
                Assert(ReferenceEquals(document.Parent, tab), "The document form was not reparented to the native tab page.");
                Assert(tabs.SelectedTab == tab && document.Visible, "The hosted document was not visible in its selected tab.");
                Assert(ReferenceEquals(document.Controls[0], editorControl), "Detaching the MDI form replaced its editor control.");
                Assert(ReferenceEquals(editorControl.Parent, document) && editorControl.Text == "legacy editor state",
                    "Detaching the MDI form did not preserve the editor control hierarchy and state.");
            }
        }

        private static void TestNativeMdiTabCloseLifecycle()
        {
            using (var mdiParent = new Form { IsMdiContainer = true })
            using (var tabs = new TabControl { Dock = DockStyle.Top, Height = 28 })
            using (var document = new Form { Text = "Cancelable MDI POU" })
            {
                mdiParent.Controls.Add(tabs);
                tabs.BringToFront();
                var tab = new TabPage(document.Text);
                tabs.TabPages.Add(tab);
                mdiParent.Show();
                document.MdiParent = mdiParent;
                document.Show();

                var closingEvents = 0;
                var closedEvents = 0;
                document.FormClosing += (_, e) =>
                {
                    closingEvents++;
                    if (closingEvents == 1)
                        e.Cancel = true;
                };
                document.FormClosed += (_, _) =>
                {
                    closedEvents++;
                    tabs.TabPages.Remove(tab);
                };

                document.Close();
                Assert(!document.IsDisposed && ReferenceEquals(document.MdiParent, mdiParent),
                    "A canceled MDI close detached or disposed the document.");
                Assert(tabs.TabPages.Contains(tab), "A canceled MDI close removed its native tab.");

                document.Close();
                Assert(document.IsDisposed, "An accepted MDI close did not dispose the document.");
                Assert(mdiParent.ActiveMdiChild == null,
                    "Closing the final MDI document left a stale active-child reference.");
                Assert(closingEvents == 2 && closedEvents == 1,
                    "The MDI close retry produced unexpected FormClosing/FormClosed counts.");
                Assert(!tabs.TabPages.Contains(tab), "An accepted MDI close did not remove its native tab.");
            }
        }

        private static void TestNativeTabStripActivatesMdiDocuments()
        {
            using (var mdiParent = new Form { IsMdiContainer = true })
            using (var tabs = new TabControl { Dock = DockStyle.Top, Height = 28 })
            using (var firstDocument = new Form { Text = "First MDI POU" })
            using (var secondDocument = new Form { Text = "Second MDI POU" })
            {
                mdiParent.Controls.Add(tabs);
                tabs.BringToFront();
                var firstTab = new TabPage(firstDocument.Text);
                var secondTab = new TabPage(secondDocument.Text);
                tabs.TabPages.Add(firstTab);
                tabs.TabPages.Add(secondTab);

                mdiParent.Show();
                firstDocument.MdiParent = mdiParent;
                secondDocument.MdiParent = mdiParent;
                firstDocument.Show();
                secondDocument.Show();

                tabs.SelectedIndexChanged += (_, _) =>
                {
                    if (tabs.SelectedTab == firstTab && !firstDocument.IsDisposed)
                        firstDocument.Activate();
                    else if (tabs.SelectedTab == secondTab && !secondDocument.IsDisposed)
                        secondDocument.Activate();
                };
                var activationEvents = 0;
                mdiParent.MdiChildActivate += (_, _) => activationEvents++;

                // Force a real selection change: the first tab is selected by default.
                tabs.SelectedTab = secondTab;
                tabs.SelectedTab = firstTab;
                Assert(ReferenceEquals(mdiParent.ActiveMdiChild, firstDocument),
                    "Selecting the first native tab did not activate its MDI document.");
                tabs.SelectedTab = secondTab;
                Assert(ReferenceEquals(mdiParent.ActiveMdiChild, secondDocument),
                    "Selecting the second native tab did not activate its MDI document.");
                Assert(firstDocument.MdiParent == mdiParent && secondDocument.MdiParent == mdiParent,
                    "Native tab selection detached one or more MDI documents.");
                Assert(!firstDocument.IsDisposed && !secondDocument.IsDisposed && activationEvents > 0,
                    "Native tab selection did not preserve the MDI document lifecycle.");

                secondDocument.FormClosed += (_, _) => tabs.TabPages.Remove(secondTab);
                secondDocument.Close();
                Assert(!tabs.TabPages.Contains(secondTab), "Closing an MDI document did not remove its native tab.");
                Assert(ReferenceEquals(tabs.SelectedTab, firstTab) &&
                    ReferenceEquals(mdiParent.ActiveMdiChild, firstDocument),
                    "Closing the active MDI document did not activate the remaining document tab.");
            }
        }

        private static void TestNativeTabStripUsesExactDocumentIdentity()
        {
            using (var mdiParent = new Form { IsMdiContainer = true })
            using (var tabs = new TabControl { Dock = DockStyle.Top, Height = 28 })
            using (var firstDocument = new Form { Text = "Duplicate POU" })
            using (var secondDocument = new Form { Text = "Duplicate POU" })
            {
                mdiParent.Controls.Add(tabs);
                tabs.BringToFront();

                var firstTab = new TabPage(firstDocument.Text) { Tag = firstDocument };
                var secondTab = new TabPage(secondDocument.Text) { Tag = secondDocument };
                tabs.TabPages.Add(firstTab);
                tabs.TabPages.Add(secondTab);

                mdiParent.Show();
                firstDocument.MdiParent = mdiParent;
                secondDocument.MdiParent = mdiParent;
                firstDocument.Show();
                secondDocument.Show();

                tabs.SelectedIndexChanged += (_, _) =>
                {
                    var selectedDocument = tabs.SelectedTab == null
                        ? null
                        : tabs.SelectedTab.Tag as Form;
                    if (selectedDocument != null && !selectedDocument.IsDisposed &&
                        ReferenceEquals(selectedDocument.MdiParent, mdiParent))
                        selectedDocument.Activate();
                };

                // The first tab is selected by default; move away before testing it.
                tabs.SelectedTab = secondTab;
                tabs.SelectedTab = firstTab;
                Assert(ReferenceEquals(mdiParent.ActiveMdiChild, firstDocument),
                    "The first duplicate-caption tab did not activate its exact document instance.");

                firstDocument.Text = "Duplicate POU *";
                tabs.SelectedTab = secondTab;
                Assert(ReferenceEquals(mdiParent.ActiveMdiChild, secondDocument),
                    "Changing a document caption broke the second tab's document mapping.");

                tabs.SelectedTab = firstTab;
                Assert(ReferenceEquals(mdiParent.ActiveMdiChild, firstDocument),
                    "The first tab was resolved by its old caption instead of its exact document instance.");
                Assert(ReferenceEquals(firstTab.Tag, firstDocument) &&
                    ReferenceEquals(secondTab.Tag, secondDocument),
                    "The native tab headers no longer retain their exact document references.");
            }
        }

        private static void TestNativeTabSelectionDoesNotUpdateMdiActiveChild()
        {
            using (var mdiParent = new Form { IsMdiContainer = true })
            using (var tabHost = new Form())
            using (var tabs = new TabControl { Dock = DockStyle.Fill })
            using (var document = new Form { Text = "Selected POU" })
            {
                tabHost.Controls.Add(tabs);
                mdiParent.Show();
                tabHost.Show();
                document.MdiParent = mdiParent;
                document.Show();

                document.MdiParent = null;
                document.TopLevel = false;
                var tab = new TabPage(document.Text);
                tabs.TabPages.Add(tab);
                tab.Controls.Add(document);
                document.Dock = DockStyle.Fill;
                document.Show();

                var mdiActivationEvents = 0;
                mdiParent.MdiChildActivate += (_, _) => mdiActivationEvents++;
                tabs.SelectedTab = tab;

                Assert(ReferenceEquals(tabs.SelectedTab, tab), "The native tab was not selected.");
                Assert(mdiParent.ActiveMdiChild == null,
                    "A form hosted in a native TabPage unexpectedly appeared as the MDI active child.");
                Assert(mdiActivationEvents == 0,
                    "Selecting a native document tab unexpectedly raised the MDI child activation event.");
            }
        }

        private static void TestEmbeddedFormCloseCancellation()
        {
            using (var tabs = new TabControl())
            using (var document = new Form { Text = "Cancelable POU", TopLevel = false })
            {
                var tab = new TabPage(document.Text);
                tabs.TabPages.Add(tab);
                tab.Controls.Add(document);
                var closingEvents = 0;
                var closedEvents = 0;
                document.Show();
                document.FormClosing += (_, e) =>
                {
                    closingEvents++;
                    e.Cancel = true;
                };
                document.FormClosed += (_, _) => closedEvents++;

                document.Close();

                Assert(closingEvents == 1, "A canceled close did not raise FormClosing exactly once.");
                Assert(closedEvents == 0, "A canceled close raised FormClosed.");
                Assert(!document.IsDisposed, "A canceled document close disposed the editor form.");
                Assert(tabs.TabPages.Contains(tab), "A canceled document close removed its tab.");
                Assert(ReferenceEquals(document.Parent, tab), "A canceled close detached the document from its tab.");
            }
        }

        private static void TestEmbeddedFormAcceptedClose()
        {
            using (var tabs = new TabControl())
            using (var document = new Form { Text = "Closable POU", TopLevel = false })
            {
                var tab = new TabPage(document.Text);
                tabs.TabPages.Add(tab);
                tab.Controls.Add(document);
                var closeEventOrder = 0;
                document.FormClosing += (_, e) =>
                {
                    Assert(closeEventOrder == 0, "FormClosing was raised more than once or out of order.");
                    closeEventOrder = 1;
                };
                document.FormClosed += (_, _) =>
                {
                    Assert(closeEventOrder == 1, "FormClosed did not follow FormClosing.");
                    closeEventOrder = 2;
                    tabs.TabPages.Remove(tab);
                };
                document.Show();

                document.Close();

                Assert(closeEventOrder == 2, "An accepted close did not complete both close events in order.");
                Assert(document.IsDisposed, "An accepted document close did not dispose the editor form.");
                Assert(!tabs.TabPages.Contains(tab), "An accepted document close left an empty tab behind.");
            }
        }

        private static void TestEmbeddedFormCloseRetry()
        {
            using (var tabs = new TabControl())
            using (var document = new Form { Text = "Retryable POU", TopLevel = false })
            {
                var tab = new TabPage(document.Text);
                var closingEvents = 0;
                var closedEvents = 0;
                tabs.TabPages.Add(tab);
                tab.Controls.Add(document);
                document.FormClosing += (_, e) =>
                {
                    closingEvents++;
                    if (closingEvents == 1)
                        e.Cancel = true;
                };
                document.FormClosed += (_, _) =>
                {
                    closedEvents++;
                    tabs.TabPages.Remove(tab);
                };
                document.Show();

                document.Close();
                Assert(!document.IsDisposed && tabs.TabPages.Contains(tab),
                    "The first, canceled close attempt did not retain the document tab.");

                document.Close();
                Assert(document.IsDisposed, "The second, accepted close attempt did not dispose the document.");
                Assert(closingEvents == 2 && closedEvents == 1,
                    "Retrying a canceled close produced an unexpected close-event count.");
                Assert(!tabs.TabPages.Contains(tab), "The accepted retry left the document tab behind.");
            }
        }

        private static void TestEmbeddedFormChildControlsAndTabSwitching()
        {
            using (var host = new Form())
            using (var tabs = new TabControl { Dock = DockStyle.Fill })
            using (var firstDocument = new Form { Text = "First POU", TopLevel = false })
            using (var secondDocument = new Form { Text = "Second POU", TopLevel = false })
            {
                var firstEditor = new TextBox { Text = "first editor control", Dock = DockStyle.Fill };
                var secondEditor = new TextBox { Text = "second editor control", Dock = DockStyle.Fill };
                firstDocument.Controls.Add(firstEditor);
                secondDocument.Controls.Add(secondEditor);

                var firstTab = new TabPage(firstDocument.Text);
                var secondTab = new TabPage(secondDocument.Text);
                tabs.TabPages.Add(firstTab);
                tabs.TabPages.Add(secondTab);
                firstTab.Controls.Add(firstDocument);
                secondTab.Controls.Add(secondDocument);
                firstDocument.Dock = DockStyle.Fill;
                secondDocument.Dock = DockStyle.Fill;
                host.Controls.Add(tabs);
                host.Show();
                firstDocument.Show();
                secondDocument.Show();

                tabs.SelectedTab = firstTab;
                Assert(ReferenceEquals(firstDocument.Parent, firstTab), "The first document lost its tab parent.");
                Assert(ReferenceEquals(firstDocument.Controls[0], firstEditor), "The first editor control was replaced during tab hosting.");
                Assert(ReferenceEquals(firstEditor.Parent, firstDocument), "The first editor control lost its document parent.");

                tabs.SelectedTab = secondTab;
                Assert(ReferenceEquals(tabs.SelectedTab, secondTab), "The second document tab could not be activated.");
                Assert(ReferenceEquals(secondDocument.Controls[0], secondEditor), "The second editor control was replaced during tab switching.");

                tabs.SelectedTab = firstTab;
                Assert(ReferenceEquals(tabs.SelectedTab, firstTab), "The first document tab could not be reactivated.");
                Assert(firstEditor.Text == "first editor control" && secondEditor.Text == "second editor control",
                    "Switching tabs changed the hosted editor control state.");
            }
        }

        private static void TestPouProjectValidation()
        {
            var directory = Path.Combine(Path.GetTempPath(), "PceModernPouTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var validPath = Path.Combine(directory, "Valid.pou");
            var invalidPath = Path.Combine(directory, "Invalid.pou");
            var missingPath = Path.Combine(directory, "Missing.pou");
            try
            {
                File.WriteAllText(validPath, CreatePouXml("ST"), new UTF8Encoding(false));
                File.WriteAllText(invalidPath, "<pou", new UTF8Encoding(false));

                var result = LegacyPouProjectValidator.Validate(new[]
                {
                    validPath, validPath, invalidPath, missingPath, string.Empty
                });

                Assert(result.CheckedCount == 1, "A duplicate or missing POU path was counted as a successfully validated document.");
                Assert(result.EditableCount == 1, "The valid plain-XML ST POU was not classified as editable.");
                Assert(result.CompressedReadOnlyCount == 0, "A plain-XML POU was incorrectly classified as compressed.");
                Assert(result.Issues.Count == 1 && result.Issues[0].FilePath == invalidPath,
                    "The invalid POU was not isolated as one validation issue.");
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static void TestEditorTextCoordinates()
        {
            const string text = "one\r\ntwo\nthree";
            Assert(EditorTextCoordinates.GetOffset(text, 2, 2) == 6, "CRLF line/column conversion is incorrect.");
            EditorTextCoordinates.GetLineColumn(text, 6, out var line, out var column);
            Assert(line == 2 && column == 2, "Offset-to-line/column conversion is incorrect.");
            Assert(EditorTextCoordinates.GetOffset(text, 99, 1) == text.Length, "Out-of-range line did not clamp to end of text.");
            Expect<ArgumentOutOfRangeException>(() => EditorTextCoordinates.GetOffset(text, 0, 1));

            const string crOnly = "alpha\rbeta\rgamma";
            Assert(EditorTextCoordinates.GetOffset(crOnly, 2, 2) == 7,
                "CR-only line endings were not converted to a source offset correctly.");
            EditorTextCoordinates.GetLineColumn(crOnly, 8, out line, out column);
            Assert(line == 2 && column == 3,
                "CR-only offset-to-line/column conversion is incorrect.");

            const string mixed = "a\r\nb\rc\nd";
            Assert(EditorTextCoordinates.GetOffset(mixed, 4, 1) == 7,
                "Mixed CRLF, CR, and LF line endings did not locate the fourth line.");
            EditorTextCoordinates.GetLineColumn(mixed, 7, out line, out column);
            Assert(line == 4 && column == 1,
                "Mixed newline offset-to-line/column conversion is incorrect.");
        }

        private static void TestLegacyCoordinateConversion()
        {
            const string text = "first\r\nsecond";
            Assert(EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(text, 0, 0) == 0,
                "The first zero-based legacy coordinate did not map to the first character.");
            Assert(EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(text, 1, 0) == 7,
                "The second zero-based legacy line did not account for the CRLF pair.");
            Assert(EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(text, 1, 3) == 10,
                "The zero-based legacy column did not map to the correct editor offset.");
            Expect<ArgumentOutOfRangeException>(() => EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(text, -1, 0));
            Expect<ArgumentOutOfRangeException>(() => EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(text, 0, -1));
        }


        private static void TestDebugMarkerLineMapping()
        {
            Assert(DebugMarkerLineMapper.RemapLine("head\r\nbody\r\ntail", "new\r\nhead\r\nbody\r\ntail", 3) == 4,
                "A marker in the unchanged suffix did not move after an inserted CRLF line.");
            Assert(DebugMarkerLineMapper.RemapLine("head\nbody\ntail", "head\nnew\nextra\ntail", 2) == null,
                "A marker in a resized edited middle block was not discarded.");
            Assert(DebugMarkerLineMapper.RemapLine("head\rbody\rtail", "head\rchanged\rtail", 2) == 2,
                "A marker in an equal-sized edited middle block did not retain its line number.");
            Assert(DebugMarkerLineMapper.RemapLine("one\r\ntwo", "one\r\ntwo\r\nthree", 2) == 2,
                "A marker before an appended line changed unexpectedly.");
            Assert(DebugMarkerLineMapper.RemapLine("one\ntwo\nthree", "one\nthree", 2) == null,
                "A marker on a removed line was not discarded.");
            Assert(DebugMarkerLineMapper.RemapLine("one\ntwo", "one\ntwo", 0) == null,
                "An invalid zero-based line was accepted as a one-based marker.");
            Assert(DebugMarkerLineMapper.SplitLines("a\r\nb\nc\rd").SequenceEqual(new[] { "a", "b", "c", "d" }),
                "Mixed line endings were not split into source lines correctly.");
        }

        private static void TestNativeEditorBreakpointRemapping()
        {
            using (var editor = new CodeEditorView())
            {
                editor.SourceText = "head\r\nbody\r\ntail";
                editor.SetBreakpoints(new[] { 3 });

                var replacements = editor.ReplaceAll("head", "new\r\nhead");
                Assert(replacements == 1, "The native editor did not insert the new source line.");
                Assert(editor.BreakpointLines.SequenceEqual(new[] { 4 }),
                    "A live breakpoint did not move with its unchanged source line after insertion.");

                var deletions = editor.ReplaceAll("body" + Environment.NewLine, string.Empty);
                Assert(deletions == 1, "The native editor did not remove the selected source line.");
                Assert(editor.BreakpointLines.SequenceEqual(new[] { 3 }),
                    "A live breakpoint did not move with its unchanged source line after deletion.");
            }
        }

        private static void TestNativeEditorUndoRedo()
        {
            using (var editor = new CodeEditorView())
            {
                editor.SourceText = "abc";
                editor.SelectionStart = 1;
                editor.SelectionLength = 1;
                editor.ReplaceSelection("X");
                Assert(editor.SourceText == "aXc", "The native editor did not replace the selected source text.");

                editor.UndoEdit();
                Assert(editor.SourceText == "abc", "Native editor Undo did not restore the previous source text.");

                editor.RedoEdit();
                Assert(editor.SourceText == "aXc", "Native editor Redo did not restore the edited source text.");
            }
        }

        private static void TestNativeEditorFindNextWrap()
        {
            using (var editor = new CodeEditorView())
            {
                editor.SourceText = "alpha beta alpha";
                editor.SelectionStart = 0;
                editor.SelectionLength = 0;

                Assert(editor.FindNext("alpha"), "Native Find Next did not locate a match.");
                Assert(editor.SelectionStart == 11, "Native Find Next did not advance beyond the current caret position.");
                Assert(editor.FindNext("alpha"), "Native Find Next did not wrap to the beginning.");
                Assert(editor.SelectionStart == 0, "Native Find Next wrapped to the wrong match.");
            }
        }

        private static void TestNativeEditorReplaceAll()
        {
            using (var editor = new CodeEditorView())
            {
                editor.SourceText = "x := 1;" + Environment.NewLine + "X := 1;" + Environment.NewLine + "x := 1;";
                var replacements = editor.ReplaceAll("x := 1;", "x := 2;", false);
                Assert(replacements == 3, "Native Replace All did not count every case-insensitive match.");
                Assert(editor.SourceText.ToLowerInvariant().Split(new[] { "x := 2;" }, StringSplitOptions.None).Length - 1 == 3,
                    "Native Replace All did not replace every matching source occurrence.");
            }
        }

        private static void TestNativeEditorNavigationClamps()
        {
            using (var editor = new CodeEditorView())
            {
                editor.SourceText = "first" + Environment.NewLine + "second";
                editor.NavigateToPosition(99, 99);
                Assert(editor.CurrentLine == 2, "Native navigation did not clamp an oversized line to the last source line.");
                Assert(editor.CurrentColumn == 7, "Native navigation did not clamp an oversized column to the end of the final line.");
            }
        }

        private static void TestNativeEditorDiagnosticNavigation()
        {
            using (var host = new Form())
            using (var editor = new CodeEditorView())
            {
                editor.Dock = DockStyle.Fill;
                host.Controls.Add(editor);
                host.Show();
                Application.DoEvents();

                editor.SourceText = "abc" + Environment.NewLine + "def";
                editor.SetDiagnostics(new[]
                {
                    new EditorDiagnostic(5, 3, "Unexpected token", EditorDiagnosticSeverity.Error, "ST1001")
                });

                Assert(editor.Diagnostics.Count == 1, "The native editor did not retain the diagnostic snapshot.");
                Assert(editor.NavigateToDiagnostic(0), "The native editor did not navigate to a valid diagnostic.");
                Application.DoEvents();
                Assert(editor.SelectionStart == 5 && editor.SelectionLength == 3,
                    "The native editor did not select the diagnostic's exact source range. " +
                    "Actual start: " + editor.SelectionStart + "; actual length: " + editor.SelectionLength + ".");
                Assert(!editor.NavigateToDiagnostic(1), "The native editor accepted an out-of-range diagnostic index.");
                host.Close();
            }
        }

        private static void TestNativeMainMenuCommandCatalog()
        {
            var commands = DXS.PCE.Main.Migrate.NativeMainMenuCommandCatalog.All;
            Assert(commands.Count == 47, "The native menu catalog does not contain all 47 legacy click-bound commands.");

            var expectedGroups = new[]
            {
                new { Name = "File", Count = 9 },
                new { Name = "Edit", Count = 13 },
                new { Name = "View", Count = 11 },
                new { Name = "Build", Count = 3 },
                new { Name = "Tools", Count = 2 },
                new { Name = "Window", Count = 5 },
                new { Name = "Help", Count = 4 }
            };

            foreach (var group in expectedGroups)
            {
                var actual = commands.Count(command => command.MenuGroup == group.Name);
                Assert(actual == group.Count, "The native menu catalog has an incorrect command count for " + group.Name + ".");
            }

            for (var i = 0; i < commands.Count; i++)
            {
                Assert(!string.IsNullOrWhiteSpace(commands[i].Key), "A native menu command has no key.");
                Assert(!string.IsNullOrWhiteSpace(commands[i].Text), "A native menu command has no caption.");
                Assert(!string.IsNullOrWhiteSpace(commands[i].HandlerName), "A native menu command has no legacy handler mapping.");

                for (var j = i + 1; j < commands.Count; j++)
                    Assert(commands[i].Key != commands[j].Key, "The native menu catalog contains a duplicate command key.");
            }

            var saveAs = DXS.PCE.Main.Migrate.NativeMainMenuCommandCatalog.Find("biSaveAs");
            Assert(saveAs != null && saveAs.HandlerName == "biSaveAll_Click",
                "The legacy Save As handler mapping was normalized or lost.");

            var closeAll = DXS.PCE.Main.Migrate.NativeMainMenuCommandCatalog.Find("biCloseAllWindows");
            Assert(closeAll != null, "The legacy Close All Windows command is missing.");

            var replace = DXS.PCE.Main.Migrate.NativeMainMenuCommandCatalog.Find("biReplace");
            Assert(replace != null && !replace.Visible,
                "The legacy hidden Replace command visibility was not preserved.");

            Assert(DXS.PCE.Main.Migrate.NativeMainMenuCommandCatalog.Find("missing-command") == null,
                "The native menu catalog returned an unknown command.");
        }

        private static void TestNativeMainMenuBuilder()
        {
            var resolvedHandlers = new System.Collections.Generic.List<string>();
            System.Collections.Generic.Dictionary<string, System.Windows.Forms.ToolStripMenuItem> commands;
            var menu = DXS.PCE.Main.Migrate.NativeMainMenuBuilder.Build(
                handlerName =>
                {
                    resolvedHandlers.Add(handlerName);
                    return delegate { };
                },
                out commands);

            try
            {
                Assert(menu.Items.Count == 7, "The native MenuStrip does not contain all seven legacy top-level menus.");
                Assert(commands.Count == 57, "The native menu command map does not contain seven roots, three submenus, and 47 commands.");
                Assert(resolvedHandlers.Count == 47, "The native menu builder did not bind every legacy click handler.");

                var expectedRoots = new[] { "pbiFile", "pbiEditMenu", "pbiViewMenu", "pbiBuild", "pbiToolsMenu", "pbiWindow", "parentBarItem13" };
                for (var i = 0; i < expectedRoots.Length; i++)
                    Assert(menu.Items[i].Name == expectedRoots[i], "The native top-level menu order changed.");

                var file = (System.Windows.Forms.ToolStripMenuItem)menu.Items[0];
                Assert(file.DropDownItems[0].Name == "biNewProject", "New Project is not first in the File menu.");
                Assert(file.DropDownItems[1].Name == "biOpen", "Open submenu moved from its legacy position.");
                var open = (System.Windows.Forms.ToolStripMenuItem)file.DropDownItems[1];
                Assert(open.DropDownItems.Count == 1 && open.DropDownItems[0].Name == "biOpenLocalProject",
                    "Local Project is not nested under the legacy Open submenu.");

                var edit = (System.Windows.Forms.ToolStripMenuItem)menu.Items[1];
                Assert(edit.DropDownItems.Cast<System.Windows.Forms.ToolStripItem>().Any(item => item.Name == "pbiSelectTools"),
                    "Select Tools submenu is missing from the legacy Edit menu.");
                var select = (System.Windows.Forms.ToolStripMenuItem)commands["pbiSelectTools"];
                Assert(select.DropDownItems.Count == 3, "Select Tools does not contain all three legacy selection commands.");

                var view = (System.Windows.Forms.ToolStripMenuItem)menu.Items[2];
                Assert(view.DropDownItems[0].Name == "pbiWindowMenu", "View pane commands are not nested under the legacy Window submenu.");
                Assert(commands["biZoomin"].ShortcutKeys == System.Windows.Forms.Keys.None,
                    "Zoom In unexpectedly acquired a keyboard shortcut.");
                Assert(commands["biSaveProject"].ShortcutKeys == (System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S),
                    "Ctrl+S was not preserved for Save.");
                Assert(commands["biSaveAs"].ShortcutKeys == (System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.S),
                    "Ctrl+Shift+S was not preserved for Save As.");
                Assert(!commands["biReplace"].Visible, "The legacy hidden Replace command became visible.");
                Assert(commands["biFindNext"].ShortcutKeys == System.Windows.Forms.Keys.F3,
                    "F3 was not preserved for Find Next.");
            }
            finally
            {
                menu.Dispose();
            }
        }


        private static void TestNativeToolbarCommandCatalog()
        {
            var toolbars = DXS.PCE.Main.Migrate.NativeToolbarCommandCatalog.All;
            Assert(toolbars.Count == 7, "The native toolbar catalog does not contain all seven legacy toolbars.");

            var expected = new[]
            {
                new { Key = "barZoom", Caption = "Zoom", Items = new[] { "biZoomin", "biZoomout" } },
                new { Key = "barFile", Caption = "File", Items = new[] { "biNewProject", "biOpen", "biSaveProject" } },
                new { Key = "barBuild", Caption = "Build", Items = new[] { "biCheckPage", "biBuildProject", "biRebuildProject" } },
                new { Key = "barEdit", Caption = "Edit", Items = new[] { "biCut", "biCopy", "biPaste", "biDelete", "biFind", "biUndo", "biRedo" } },
                new { Key = "barViewToolboxes", Caption = "ViewToolBox", Items = new[] { "biViewToolbox", "biViewPropertyGrid", "biViewProjectExplorer", "biViewOutput", "biViewErrorlist" } },
                new { Key = "barHelp", Caption = "Help", Items = new[] { "biHelp" } },
                new { Key = "tbSelect", Caption = "Select", Items = new[] { "biSelectPointer", "biSelectArea" } }
            };

            var seen = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < expected.Length; i++)
            {
                Assert(toolbars[i].Key == expected[i].Key && toolbars[i].Caption == expected[i].Caption,
                    "The native toolbar order or caption changed at index " + i + ".");
                Assert(toolbars[i].ItemKeys.Count == expected[i].Items.Length,
                    "The native toolbar item count changed for " + expected[i].Key + ".");
                for (var j = 0; j < expected[i].Items.Length; j++)
                {
                    var key = toolbars[i].ItemKeys[j];
                    Assert(key == expected[i].Items[j], "The native toolbar item order changed for " + expected[i].Key + ".");
                    Assert(seen.Add(key), "A toolbar command was registered more than once: " + key + ".");
                }
            }

            Assert(DXS.PCE.Main.Migrate.NativeToolbarCommandCatalog.Find("barFile") != null,
                "The native toolbar catalog cannot find the File toolbar.");
            Assert(DXS.PCE.Main.Migrate.NativeToolbarCommandCatalog.Find("missing-toolbar") == null,
                "The native toolbar catalog returned an unknown toolbar.");
        }

        private static void TestNativeToolbarBuilder()
        {
            var resolvedHandlers = new System.Collections.Generic.List<string>();
            var invokedHandlers = new System.Collections.Generic.List<string>();
            System.Collections.Generic.Dictionary<string, System.Windows.Forms.ToolStripItem> commands;
            var toolbars = DXS.PCE.Main.Migrate.NativeToolbarBuilder.Build(
                handlerName =>
                {
                    resolvedHandlers.Add(handlerName);
                    return delegate { invokedHandlers.Add(handlerName); };
                },
                out commands);

            try
            {
                Assert(toolbars.Count == 7, "The native toolbar builder did not create all seven ToolStrips.");
                Assert(commands.Count == 24, "The native toolbar map does not contain 23 toolbar items and the Open dropdown command.");
                Assert(resolvedHandlers.Count == 23, "The native toolbar builder did not resolve every legacy command handler.");

                var expectedKeys = new[]
                {
                    "barZoom", "barFile", "barBuild", "barEdit", "barViewToolboxes", "barHelp", "tbSelect"
                };
                for (var i = 0; i < expectedKeys.Length; i++)
                {
                    Assert(toolbars[i].Name == expectedKeys[i], "The native ToolStrip order changed.");
                    Assert(toolbars[i].GripStyle == System.Windows.Forms.ToolStripGripStyle.Visible,
                        "The native ToolStrip does not retain a movable grip.");
                }

                var fileToolbar = toolbars[1];
                Assert(fileToolbar.Items[0].Name == "biNewProject" &&
                    fileToolbar.Items[1].Name == "biOpen" &&
                    fileToolbar.Items[2].Name == "biSaveProject",
                    "The File toolbar command order changed.");
                var open = commands["biOpen"] as System.Windows.Forms.ToolStripDropDownButton;
                Assert(open != null && open.DropDownItems.Count == 1 &&
                    open.DropDownItems[0].Name == "biOpenLocalProject",
                    "The Open toolbar dropdown lost its Local Project command.");

                var save = commands["biSaveProject"] as System.Windows.Forms.ToolStripButton;
                Assert(save != null && save.DisplayStyle == System.Windows.Forms.ToolStripItemDisplayStyle.Image &&
                    save.ToolTipText == "&Save",
                    "The Save toolbar button did not preserve its image-only presentation and legacy tooltip.");
                commands["biSaveProject"].PerformClick();
                commands["biOpenLocalProject"].PerformClick();
                Assert(invokedHandlers.Count == 2 &&
                    invokedHandlers[0] == "biSaveProject_Click" &&
                    invokedHandlers[1] == "biOpenLocalProject_Click",
                    "Native toolbar clicks did not route to the original MainFormNew handlers.");
            }
            finally
            {
                foreach (var toolbar in toolbars)
                    toolbar.Dispose();
            }
        }


        private static void TestNativeToolbarPanelLayout()
        {
            System.Collections.Generic.Dictionary<string, System.Windows.Forms.ToolStripItem> commands;
            var toolbars = DXS.PCE.Main.Migrate.NativeToolbarBuilder.Build(_ => delegate { }, out commands);
            using (var form = new System.Windows.Forms.Form())
            using (var panel = new System.Windows.Forms.ToolStripPanel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Orientation = System.Windows.Forms.Orientation.Horizontal,
                AutoSize = true
            })
            using (var menu = new System.Windows.Forms.MenuStrip { Dock = System.Windows.Forms.DockStyle.Top })
            {
                foreach (var toolbar in toolbars)
                    panel.Join(toolbar);

                form.Controls.Add(panel);
                form.Controls.Add(menu);
                form.MainMenuStrip = menu;
                menu.BringToFront();
                form.PerformLayout();

                Assert(panel.Controls.Count > 0 && toolbars.All(toolbar =>
                    toolbar.Parent != null && (ReferenceEquals(toolbar.Parent, panel) ||
                    ReferenceEquals(toolbar.Parent.Parent, panel))),
                    "The native ToolStripPanel did not host every toolbar.");
                Assert(form.Controls.GetChildIndex(menu) < form.Controls.GetChildIndex(panel),
                    "The native MenuStrip is not ordered above the native toolbar panel.");
                Assert(menu.Dock == System.Windows.Forms.DockStyle.Top &&
                    panel.Dock == System.Windows.Forms.DockStyle.Top &&
                    ReferenceEquals(form.MainMenuStrip, menu),
                    "The native menu and toolbar panel lost their top-docked form integration.");
            }
        }

        private static void TestEditorDiagnosticContract()
        {
            var diagnostic = new EditorDiagnostic(12, 4, "Unexpected token", EditorDiagnosticSeverity.Warning, "ST1001");
            Assert(diagnostic.Start == 12 && diagnostic.Length == 4, "Diagnostic source range changed.");
            Assert(diagnostic.Message == "Unexpected token", "Diagnostic message changed.");
            Assert(diagnostic.Severity == EditorDiagnosticSeverity.Warning && diagnostic.Code == "ST1001",
                "Diagnostic severity or code changed.");
            var fromParser = EditorDiagnostic.FromLineColumn("a\r\nbc", 2, 2, 1, "Parser error", EditorDiagnosticSeverity.Error);
            Assert(fromParser.Start == 4 && fromParser.Length == 1, "Parser line/column diagnostic was not converted to an editor range.");
            Expect<ArgumentOutOfRangeException>(() => new EditorDiagnostic(-1, 1, "Invalid range"));
            Expect<ArgumentOutOfRangeException>(() => new EditorDiagnostic(0, -1, "Invalid range"));
            Expect<ArgumentException>(() => new EditorDiagnostic(0, 0, " "));
            Expect<ArgumentOutOfRangeException>(() => new EditorDiagnostic(0, 0, "Invalid severity", (EditorDiagnosticSeverity)99));
        }

        private static void TestStructuredTextSave()
        {
            WithPouFile("ST", path =>
            {
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                Assert(document.CanEdit, "Plain XML POU should be editable.");
                var edited = document.SourceText.Replace("x := 1;", "x := 2;");
                document.SaveSourceText(edited);

                var saved = XDocument.Load(path, LoadOptions.PreserveWhitespace);
                var root = saved.Root ?? throw new Exception("POU root missing after save.");
                Assert((string?)root.Attribute("uid") == "uid-123", "POU UID changed.");
                Assert(root.Descendants("variable").Any(x => (string?)x.Attribute("name") == "x"), "Interface variable was lost.");
                Assert(root.Descendants("action").Any(x => (string?)x.Attribute("name") == "Reset"), "Action was lost.");
                Assert(root.Descendants("transition").Any(x => (string?)x.Attribute("name") == "Ready"), "Transition was lost.");
                Assert(saved.DescendantNodes().OfType<XComment>().Any(x => x.Value == "preserve-me"), "XML comment was lost.");
                Assert(root.Descendants().First(x => x.Name.LocalName == "ST").Value.Contains("x := 2;"), "Edited ST body was not saved.");
            });
        }

        private static void TestInstructionListSave()
        {
            WithPouFile("IL", path =>
            {
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                const string edited = "LD x\nST y";
                document.SaveSourceText(edited);
                var saved = XDocument.Load(path);
                Assert(saved.Descendants().First(x => x.Name.LocalName == "IL").Value == edited, "IL source was not saved exactly.");
            });
        }

        private static void TestInvalidStructuredTextWrapper()
        {
            WithPouFile("ST", path =>
            {
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                var before = File.ReadAllBytes(path);
                var invalid = document.SourceText.Replace("END_FUNCTION_BLOCK", "END_PROGRAM");
                Expect<InvalidDataException>(() => document.SaveSourceText(invalid));
                Assert(before.SequenceEqual(File.ReadAllBytes(path)), "Invalid source changed the original file.");
            });
        }

        private static void TestExternalModificationConflict()
        {
            WithPouFile("ST", path =>
            {
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                var external = XDocument.Load(path);
                external.Descendants().First(x => x.Name.LocalName == "ST").Value = "external := TRUE;";
                external.Save(path, SaveOptions.DisableFormatting);
                var afterExternalEdit = File.ReadAllBytes(path);
                Expect<IOException>(() => document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 9;")));
                Assert(afterExternalEdit.SequenceEqual(File.ReadAllBytes(path)), "External version was overwritten.");
            });
        }

        private static void TestPouExternalModificationConflict()
        {
            WithPouFile("ST", path =>
            {
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                var external = XDocument.Load(path, LoadOptions.PreserveWhitespace);
                external.Root!.SetAttributeValue("fullDisplayName", "Externally changed");
                external.Save(path, SaveOptions.DisableFormatting);
                var externalBytes = File.ReadAllBytes(path);

                Expect<IOException>(() => document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 7;")));
                Assert(externalBytes.SequenceEqual(File.ReadAllBytes(path)),
                    "A stale POU editor overwrote the externally modified XML document.");
            });
        }

        private static void TestUtf8BomPreservation()
        {
            WithPouFile("ST", path =>
            {
                var xml = CreatePouXml("ST");
                File.WriteAllText(path, xml, new UTF8Encoding(true));
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 4;"));
                var bytes = File.ReadAllBytes(path);
                Assert(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF, "UTF-8 BOM was not preserved.");
            });
        }

        private static void TestUtf16BomPreservation()
        {
            foreach (var encoding in new[] { new UnicodeEncoding(false, true), new UnicodeEncoding(true, true) })
            {
                WithRawPouFile(CreatePouXml("ST"), path =>
                {
                    File.WriteAllText(path, CreatePouXml("ST").Replace("encoding=\"utf-8\"", "encoding=\"utf-16\"").Replace("Pump", "Pumpe-Ä"), encoding);
                    IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                    document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 5;"));

                    var bytes = File.ReadAllBytes(path);
                    var preamble = encoding.GetPreamble();
                    Assert(bytes.Length >= preamble.Length, "UTF-16 document became shorter than its BOM.");
                    Assert(preamble.SequenceEqual(bytes.Take(preamble.Length)), "UTF-16 byte-order mark or endianness changed.");
                    var savedText = encoding.GetString(bytes, preamble.Length, bytes.Length - preamble.Length);
                    Assert(savedText.Contains("Pumpe-Ä"), "Non-ASCII POU metadata was not preserved.");
                    Assert(XDocument.Load(path).Descendants().First(x => x.Name.LocalName == "ST").Value.Contains("x := 5;"),
                        "Edited ST body was not saved in UTF-16.");
                });
            }
        }

        private static void TestUtf32BomPreservation()
        {
            foreach (var encoding in new[] { new UTF32Encoding(false, true), new UTF32Encoding(true, true) })
            {
                WithRawPouFile(CreatePouXml("IL"), path =>
                {
                    File.WriteAllText(path, CreatePouXml("IL").Replace("encoding=\"utf-8\"", "encoding=\"utf-32\""), encoding);
                    IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                    document.SaveSourceText("LD x\nST y\n(* UTF-32 *)");

                    var bytes = File.ReadAllBytes(path);
                    var preamble = encoding.GetPreamble();
                    Assert(bytes.Length >= preamble.Length, "UTF-32 document became shorter than its BOM.");
                    Assert(preamble.SequenceEqual(bytes.Take(preamble.Length)), "UTF-32 byte-order mark or endianness changed.");
                    var saved = LoadDecodedXml(bytes, encoding);
                    Assert(saved.Descendants().First(x => x.Name.LocalName == "IL").Value == "LD x\nST y\n(* UTF-32 *)",
                        "Edited IL body was not saved in UTF-32.");
                });
            }
        }

        private static void TestAmbiguousBodies()
        {
            WithRawPouFile(
                "<pou name=\"Pump\" pouType=\"FunctionBlock\"><ParentBody><ST>x := 1;</ST></ParentBody><Body><IL>LD x</IL></Body></pou>",
                path => Expect<InvalidDataException>(() => LegacyPouSourceDocument.Load(path)));
        }

        private static void TestOtherStructuredTextTypes()
        {
            foreach (var pouType in new[] { "Function", "Program" })
            {
                var xml = "<pou name=\"Pump\" pouType=\"" + pouType + "\"><ParentBody><ST>x := 1;</ST></ParentBody></pou>";
                WithRawPouFile(xml, path =>
                {
                    IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                    var expectedHeader = pouType.ToUpperInvariant() + " Pump";
                    Assert(document.SourceText.StartsWith(expectedHeader, StringComparison.OrdinalIgnoreCase), "Incorrect synthesized " + pouType + " header.");
                    document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 3;"));
                    var saved = XDocument.Load(path);
                    Assert(saved.Descendants().First(x => x.Name.LocalName == "ST").Value == "x := 3;", pouType + " body was not saved.");
                });
            }
        }

        private static void TestNamespacedPouRoundTrip()
        {
            const string xml = "<pou xmlns=\"urn:iec:pou\" name=\"Pump\" pouType=\"FunctionBlock\" uid=\"ns-1\"><interface><localVars><variable name=\"x\" /></localVars></interface><ParentBody><ST>x := 1;</ST></ParentBody></pou>";
            WithRawPouFile(xml, path =>
            {
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 8;"));
                var saved = XDocument.Load(path);
                Assert(saved.Root!.Name.NamespaceName == "urn:iec:pou", "The POU XML namespace was lost.");
                Assert(saved.Descendants().First(x => x.Name.LocalName == "ST").Value == "x := 8;",
                    "The namespaced POU body was not updated.");
                Assert(saved.Descendants().Any(x => x.Name.LocalName == "variable" && (string?)x.Attribute("name") == "x"),
                    "The namespaced interface variable was lost.");
            });
        }

        private static void TestDeclaredLegacyEncoding()
        {
            var encoding = Encoding.GetEncoding(1252);
            const string body = "x := 1;";
            var xml = "<?xml version=\"1.0\" encoding=\"windows-1252\"?>" +
                "<pou name=\"Pumpe-Ä\" pouType=\"FunctionBlock\" uid=\"cp-1\"><ParentBody><ST>" +
                body + "</ST></ParentBody></pou>";
            WithRawPouFile(xml, path =>
            {
                File.WriteAllBytes(path, encoding.GetBytes(xml));
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                document.SaveSourceText(document.SourceText.Replace(body, "x := 6;"));
                var savedBytes = File.ReadAllBytes(path);
                var savedText = encoding.GetString(savedBytes);
                Assert(savedText.Contains("encoding=\"windows-1252\""), "The XML encoding declaration changed.");
                Assert(savedText.Contains("Pumpe-Ä"), "The Windows-1252 metadata character was not retained.");
                Assert(XDocument.Load(path).Descendants().First(x => x.Name.LocalName == "ST").Value == "x := 6;",
                    "The edited body was not saved in the declared legacy encoding.");
            });
        }

        private static void TestBomlessUtf16Pou()
        {
            foreach (var encoding in new[] { new UnicodeEncoding(false, false), new UnicodeEncoding(true, false) })
            {
                var xml = CreatePouXml("ST").Replace("encoding=\"utf-8\"", "encoding=\"utf-16\"");
                WithRawPouFile(xml, path =>
                {
                    File.WriteAllBytes(path, encoding.GetBytes(xml));
                    IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                    document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 10;"));
                    var bytes = File.ReadAllBytes(path);
                    Assert(!(bytes.Length >= 2 && ((bytes[0] == 0xFF && bytes[1] == 0xFE) || (bytes[0] == 0xFE && bytes[1] == 0xFF))),
                        "A BOM-less UTF-16 file unexpectedly gained a BOM.");
                    Assert(XDocument.Load(path).Descendants().First(x => x.Name.LocalName == "ST").Value.Contains("x := 10;"),
                        "The BOM-less UTF-16 body was not saved.");
                });
            }
        }

        private static void TestBomlessUtf32Pou()
        {
            foreach (var encoding in new[] { new UTF32Encoding(false, false), new UTF32Encoding(true, false) })
            {
                var xml = CreatePouXml("IL").Replace("encoding=\"utf-8\"", "encoding=\"utf-32\"");
                WithRawPouFile(xml, path =>
                {
                    File.WriteAllBytes(path, encoding.GetBytes(xml));
                    IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                    document.SaveSourceText("LD x\nST y\n(* BOM-less UTF-32 *)");
                    var bytes = File.ReadAllBytes(path);
                    Assert(!(bytes.Length >= 4 && ((bytes[0] == 0xFF && bytes[1] == 0xFE && bytes[2] == 0 && bytes[3] == 0) ||
                        (bytes[0] == 0 && bytes[1] == 0 && bytes[2] == 0xFE && bytes[3] == 0xFF))),
                        "A BOM-less UTF-32 file unexpectedly gained a BOM.");
                    var saved = LoadDecodedXml(bytes, encoding);
                    Assert(saved.Descendants().First(x => x.Name.LocalName == "IL").Value == "LD x\nST y\n(* BOM-less UTF-32 *)",
                        "The BOM-less UTF-32 body was not saved.");
                });
            }
        }

        // UTF-32 is decoded explicitly here because this regression is about preserving
        // the original byte encoding and BOM, not XmlReader's file-path encoding probe.
        // The production loader uses the same explicit decode-before-parse strategy.
        private static XDocument LoadDecodedXml(byte[] bytes, Encoding encoding)
        {
            var preamble = encoding.GetPreamble();
            var offset = preamble.Length > 0 && bytes.Take(preamble.Length).SequenceEqual(preamble)
                ? preamble.Length
                : 0;
            var decoded = encoding.GetString(bytes, offset, bytes.Length - offset);
            decoded = System.Text.RegularExpressions.Regex.Replace(decoded,
                @"(<\?xml[^>]*?)\s+encoding=([""'][^""']+[""'])",
                "$1", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            using (var textReader = new StringReader(decoded))
            using (var reader = System.Xml.XmlReader.Create(textReader, new System.Xml.XmlReaderSettings
            {
                DtdProcessing = System.Xml.DtdProcessing.Prohibit,
                XmlResolver = null,
                IgnoreComments = false,
                IgnoreWhitespace = false
            }))
                return XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        }

        private static void TestPouCommentsAndProcessingInstructions()
        {
            const string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                "<?pce keep=\"yes\"?><pou name=\"Pump\" pouType=\"FunctionBlock\"><interface><!--interface-note--><localVars /></interface>" +
                "<ParentBody><!--body-note--><ST>x := 1;</ST></ParentBody><!--tail-note--></pou>";
            WithRawPouFile(xml, path =>
            {
                IPouSourceDocument document = LegacyPouSourceDocument.Load(path);
                document.SaveSourceText(document.SourceText.Replace("x := 1;", "x := 11;"));
                var saved = XDocument.Load(path, LoadOptions.PreserveWhitespace);
                var comments = saved.DescendantNodes().OfType<XComment>().Select(x => x.Value).ToArray();
                Assert(comments.Contains("interface-note") && comments.Contains("body-note") && comments.Contains("tail-note"),
                    "One or more nested XML comments were lost.");
                Assert(saved.Nodes().OfType<XProcessingInstruction>().Any(x => x.Target == "pce" && x.Data.Contains("keep")),
                    "The document processing instruction was lost.");
            });
        }

        private static void TestPouInputSizeLimits()
        {
            WithRawPouFile(string.Empty, path =>
            {
                Expect<InvalidDataException>(() => LegacyPouSourceDocument.Load(path));
            });

            var directory = Path.Combine(Path.GetTempPath(), "PceModernPouTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var oversizedPath = Path.Combine(directory, "Oversized.pou");
            try
            {
                using (var stream = new FileStream(oversizedPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    stream.SetLength(16L * 1024 * 1024 + 1);
                Expect<InvalidDataException>(() => LegacyPouSourceDocument.Load(oversizedPath));
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static void TestGraphicalPouBodyRejected()
        {
            const string xml = "<pou name=\"Motor\" pouType=\"FunctionBlock\"><interface /><Body><FBD><network /></FBD></Body></pou>";
            WithRawPouFile(xml, path =>
            {
                Expect<InvalidDataException>(() => LegacyPouSourceDocument.Load(path));
            });
        }

        private static void TestDtdIsRejected()
        {
            var externalPath = Path.Combine(Path.GetTempPath(), "pce-pou-entity-" + Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                File.WriteAllText(externalPath, "DO-NOT-READ");
                var entityUri = new Uri(externalPath).AbsoluteUri;
                var xml = "<!DOCTYPE pou [<!ENTITY external SYSTEM \"" + entityUri + "\">]>" +
                    "<pou name=\"Pump\" pouType=\"FunctionBlock\"><ParentBody><ST>&external;</ST></ParentBody></pou>";
                WithRawPouFile(xml, path => Expect<InvalidDataException>(() => LegacyPouSourceDocument.Load(path)));
            }
            finally
            {
                if (File.Exists(externalPath)) File.Delete(externalPath);
            }
        }

        private static void WithRawPouFile(string xml, Action<string> test)
        {
            var directory = Path.Combine(Path.GetTempPath(), "PceModernPouTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, "Pump.pou");
            try
            {
                File.WriteAllText(path, xml, new UTF8Encoding(false));
                test(path);
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static void WithPouFile(string language, Action<string> test)
        {
            var directory = Path.Combine(Path.GetTempPath(), "PceModernPouTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, "Pump.pou");
            try
            {
                File.WriteAllText(path, CreatePouXml(language), new UTF8Encoding(false));
                test(path);
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static string CreatePouXml(string language)
        {
            var body = language == "ST" ? "x := 1;" : "LD x";
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                "<pou name=\"Pump\" pouType=\"FunctionBlock\" uid=\"uid-123\">" +
                "<!--preserve-me--><interface><localVars><variable name=\"x\" /></localVars></interface>" +
                "<ParentBody><" + language + ">" + body + "</" + language + "></ParentBody>" +
                "<actions><action name=\"Reset\" /></actions>" +
                "<transitions><transition name=\"Ready\" /></transitions></pou>";
        }

        private static void TestNativeDocumentHostRetainsEmptyGroupAfterLastDocumentCloses()
        {
            var model = new DXS.PCE.Main.Docking.DocumentGroupLayoutModel();
            var originalGroupId = model.ActiveGroupId;
            using (var document = new Form { Text = "Close the last document in a split group" })
            using (var replacement = new Form { Text = "Reuse the empty split group" })
            using (var host = new DXS.PCE.Main.Docking.NativeDocumentHost(model))
            {
                host.AddDocument(document, originalGroupId);
                Assert(host.CreateNewHorizontalGroup(document),
                    "A new split group could not be created for the document.");
                var splitGroupId = model.ActiveGroupId;

                Assert(splitGroupId != originalGroupId && model.GetGroups().Count == 2,
                    "The document was not moved into a distinct split group.");
                Assert(host.RequestDocumentClose(document),
                    "The last document in the split group could not be closed.");

                var emptyGroup = model.GetGroups().Single(group => group.Id == splitGroupId);
                Assert(emptyGroup.Documents.Count == 0 && host.GroupCount == 2 && host.DocumentCount == 0,
                    "Closing the last document unexpectedly removed its split group or retained the document.");
                Assert(model.ActivateGroup(splitGroupId) && model.ActiveGroupId == splitGroupId &&
                    model.ActiveDocument == null,
                    "The empty split group could not remain active without an active document.");

                host.AddDocument(replacement, splitGroupId);
                Assert(host.ContainsDocument(replacement) && host.DocumentCount == 1 &&
                    ReferenceEquals(model.ActiveDocument, replacement),
                    "The empty split group could not be reused for a newly opened document.");
            }
        }

        private static void Run(string name, Action test, ref int passed)
        {
            Console.WriteLine("RUN: " + name);
            Console.Out.Flush();

            var completed = 0;
            using (var watchdog = new System.Threading.Timer(_ =>
            {
                if (System.Threading.Interlocked.Exchange(ref completed, 1) != 0)
                    return;

                Console.Error.WriteLine("TIMEOUT: " + name + " exceeded the 90-second per-test limit.");
                Console.Error.Flush();
                Environment.Exit(124);
            }, null, 90 * 1000, System.Threading.Timeout.Infinite))
            {
                try
                {
                    test();
                    System.Threading.Interlocked.Exchange(ref completed, 1);
                    passed++;
                    Console.WriteLine("PASS: " + name);
                    Console.Out.Flush();
                }
                catch (Exception exception)
                {
                    System.Threading.Interlocked.Exchange(ref completed, 1);
                    Console.Error.WriteLine("FAIL: " + name + " — " + exception);
                    Console.Error.Flush();
                }
            }
        }

        private static void Expect<TException>(Action action) where TException : Exception
        {
            try { action(); }
            catch (TException) { return; }
            throw new Exception("Expected " + typeof(TException).Name + " was not thrown.");
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }
    }
}
