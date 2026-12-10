using System.Collections.ObjectModel;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Main.Docking
{
    public class EditorPageCollection : Collection<Page>
    {
        #region Event Handlers

        public void OnChangeValue(object Sender)
        {
            if (OnChange != null)
                OnChange(this);
        }

        #endregion

        public event TNotifyEvent OnChange;

        public Page FindPage(string name)
        {
            foreach (Page page in Items)
            {
                int prantesIndex = page.Text.IndexOf('(');
                string text = page.Text;
                if (prantesIndex >= 0)
                    text = text.Substring(0, prantesIndex);
                if (text == name)
                    return page;
            }
            //Editor not found
            return null;
        }

        public new void Add(Page value)
        {
            if (OnChange != null)
                OnChange(this);

            value.OnChange += OnChangeValue;
            base.Add(value);
        }

        public new void Remove(Page value)
        {
            if (value == null || !Items.Contains(value))
                return;

            try
            {
                if (OnChange != null)
                    OnChange(this);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }

            value.OnChange -= OnChangeValue;
            var editor = value.Editor;
            if (editor != null)
            {
                try
                {
                    editor.CleanUpEditor();
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }

                try
                {
                    editor.Dispose();
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }

            value.SetEditorToNull();
            base.Remove(value);
        }
    }
}
