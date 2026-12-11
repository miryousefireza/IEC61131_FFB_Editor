using System;
using System.Collections.Generic;
using DXS.PCE.Completion.Contracts;
using DXS.PCE.Builder.Parser;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;

namespace DXS.PCE.FFB.ST_IL
{
    /// <summary>Adapts the existing grammar-driven AutoComplete engine to the shared, vendor-neutral contract.</summary>
    public sealed class LegacyAutoCompleteProvider : IEditorCompletionProvider
    {
        private readonly AutoComplete autoComplete;
        private readonly ITextualCompletionContext completionContext;
        private readonly Func<BodyContainer> bodyContainerFactory;

        public LegacyAutoCompleteProvider(AutoComplete autoComplete, ITextualCompletionContext completionContext, Func<BodyContainer> bodyContainerFactory)
        {
            if (autoComplete == null) throw new ArgumentNullException("autoComplete");
            if (completionContext == null) throw new ArgumentNullException("completionContext");
            if (bodyContainerFactory == null) throw new ArgumentNullException("bodyContainerFactory");
            this.autoComplete = autoComplete;
            this.completionContext = completionContext;
            this.bodyContainerFactory = bodyContainerFactory;
        }

        public IEnumerable<EditorCompletionItem> GetCompletions(EditorCompletionRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");

            // Use the native document's caret snapshot. The provider and AutoComplete
            // instance must be scoped to the same project document/session.
            autoComplete.Parse(bodyContainerFactory(), request.Line, request.Column, request.Prefix);
            var result = new List<EditorCompletionItem>();
            foreach (ContextChoiceItem item in completionContext.Buffer)
            {
                if (item == null || string.IsNullOrEmpty(item.Itemtext)) continue;
                result.Add(new EditorCompletionItem(item.Itemtext, item.Itemtext, item.Itemdesc, item.ImageKey));
            }
            return result;
        }
    }
}
