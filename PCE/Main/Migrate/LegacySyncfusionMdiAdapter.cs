using System;
using System.Windows.Forms;
using DXS.PCE.Main.Docking;
using Syncfusion.Windows.Forms;
using Syncfusion.Windows.Forms.Tools;
using Syncfusion.Windows.Forms.Tools.XPMenus;

namespace DXS.PCE.Main.Migrate
{
    internal interface IMdiDocumentHostAdapter : IDisposable
    {
        void Initialize();
        void SetIOPinsViewVisible(bool visible);
        void LockHostedFormForMdiChanges();
        void RestoreTabGroupStates();
        void SetDockingVisualStyle(DockingHostVisualStyle style);
        bool CanCreateHorizontalGroup();
        void CreateHorizontalGroup();
        bool CanCreateVerticalGroup();
        void CreateVerticalGroup();
        void DetachFromMdiContainer(bool preserveWindowState);
        void AttachToMdiContainer();
        Form[] GetMdiChildren();
    }

    /// <summary>
    /// Isolates the remaining legacy Syncfusion MDI and XPMenus operations from
    /// MainFormNew. The adapter is retained only while the legacy shell is active.
    /// </summary>
    internal sealed class LegacySyncfusionMdiAdapter : IMdiDocumentHostAdapter
    {
        private readonly Form owner;
        private readonly TabbedMDIManager manager;
        private readonly MainFrameBarManager barManager;
        private readonly Bar[] legacyBars;
        private readonly ParentBarItem ioPinsView;
        private readonly Func<string> getCurrentTheme;
        private bool initialized;
        private bool disposed;

        internal LegacySyncfusionMdiAdapter(
            Form owner,
            TabbedMDIManager manager,
            MainFrameBarManager barManager,
            Bar[] legacyBars,
            ParentBarItem ioPinsView,
            Func<string> getCurrentTheme)
        {
            if (owner == null) throw new ArgumentNullException("owner");
            if (manager == null) throw new ArgumentNullException("manager");
            if (barManager == null) throw new ArgumentNullException("barManager");
            if (getCurrentTheme == null) throw new ArgumentNullException("getCurrentTheme");

            this.owner = owner;
            this.manager = manager;
            this.barManager = barManager;
            this.legacyBars = legacyBars == null ? new Bar[0] : (Bar[])legacyBars.Clone();
            this.ioPinsView = ioPinsView;
            this.getCurrentTheme = getCurrentTheme;
        }

        public void Initialize()
        {
            ThrowIfDisposed();
            if (initialized) return;

            HideLegacyBars();
            manager.AttachToMdiContainer(owner);
            manager.CloseOnMiddleButtonClick = true;
            manager.TabStyle = typeof(TabRendererOffice2007);
            manager.ContextMenuItem.BeforePopup += OnContextMenuBeforePopup;
            manager.BeforeDropDownPopup += OnBeforeDropDownPopup;
            manager.DropDownButtonVisible = true;
            manager.CloseButtonVisible = true;
            initialized = true;
        }

        internal void HideLegacyBars()
        {
            ThrowIfDisposed();
            var hiddenStyle = ~BarStyle.Visible;
            foreach (Bar bar in legacyBars)
            {
                if (bar != null)
                    bar.BarStyle &= hiddenStyle;
            }
        }

        public void SetIOPinsViewVisible(bool visible)
        {
            ThrowIfDisposed();
            if (ioPinsView != null)
                ioPinsView.Visible = visible;
        }

        public void LockHostedFormForMdiChanges()
        {
            ThrowIfDisposed();
            barManager.LockHostedFormForMDIChanges = true;
        }

        public void RestoreTabGroupStates()
        {
            ThrowIfDisposed();
            manager.LoadTabGroupStates();
        }

        public void SetDockingVisualStyle(DockingHostVisualStyle style)
        {
            ThrowIfDisposed();
            if (style == DockingHostVisualStyle.Office2003 ||
                style == DockingHostVisualStyle.Vs2005)
            {
                manager.TabStyle = typeof(TabRendererWhidbey);
            }
        }

        public bool CanCreateHorizontalGroup()
        {
            ThrowIfDisposed();
            return manager.CanCreateNewHorizontalGroup();
        }

        public void CreateHorizontalGroup()
        {
            ThrowIfDisposed();
            manager.CreateNewHorizontalGroup();
        }

        public bool CanCreateVerticalGroup()
        {
            ThrowIfDisposed();
            return manager.CanCreateNewVerticalGroup();
        }

        public void CreateVerticalGroup()
        {
            ThrowIfDisposed();
            manager.CreateNewVerticalGroup();
        }

        public void DetachFromMdiContainer(bool preserveWindowState)
        {
            ThrowIfDisposed();
            manager.DetachFromMdiContainer(owner, preserveWindowState);
        }

        public void AttachToMdiContainer()
        {
            ThrowIfDisposed();
            manager.AttachToMdiContainer(owner);
        }

        public Form[] GetMdiChildren()
        {
            ThrowIfDisposed();
            return manager.MdiChildren;
        }

        private void OnBeforeDropDownPopup(object sender, DropDownPopupEventArgs e)
        {
            if (e == null || e.ParentBarItem == null)
                return;

            switch (getCurrentTheme())
            {
                case "VS2005":
                    e.ParentBarItem.Style = VisualStyle.VS2005;
                    break;
                case "Office2003":
                    e.ParentBarItem.Style = VisualStyle.Office2003;
                    break;
                case "Office2007":
                    e.ParentBarItem.Style = VisualStyle.Office2007;
                    break;
            }
        }

        private void OnContextMenuBeforePopup(object sender, System.ComponentModel.CancelEventArgs e)
        {
            switch (getCurrentTheme())
            {
                case "VS2005":
                    manager.ContextMenuItem.Style = VisualStyle.VS2005;
                    break;
                case "Office2003":
                    manager.ContextMenuItem.Style = VisualStyle.Office2003;
                    break;
                case "Office2007":
                    manager.ContextMenuItem.Style = VisualStyle.Office2007;
                    break;
            }
        }

        private void ThrowIfDisposed()
        {
            if (disposed)
                throw new ObjectDisposedException("LegacySyncfusionMdiAdapter");
        }

        public void Dispose()
        {
            if (disposed) return;
            if (initialized)
            {
                manager.ContextMenuItem.BeforePopup -= OnContextMenuBeforePopup;
                manager.BeforeDropDownPopup -= OnBeforeDropDownPopup;
            }
            disposed = true;
        }
    }
}
