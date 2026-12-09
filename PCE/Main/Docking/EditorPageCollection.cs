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
            try
            {
                if (OnChange != null)
                    OnChange(this);
                value.OnChange -= OnChangeValue;
                if(value.Editor != null)
                {
                    value.Editor.CleanUpEditor();
                    value.Editor.Dispose();                
                }
                value.SetEditorToNull();
                base.Remove(value);
            }
            catch (System.Exception e)
            {
                value.Editor.CleanUpEditor();
                try { value.Editor.Dispose(); } catch {/* Editor page is closed and it disposed before*/}
            }
        }
    }
}
