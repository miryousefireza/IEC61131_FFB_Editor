using System;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.ST_IL.Blocks
{
    public abstract class Block
    {
        protected String body;
        protected int endLine;
        protected String endToken;
        protected String name;

        protected int startLine;
        protected String startToken;

        protected VariableManager vm;

        public Block(VariableManager vm, string name)
        {
            this.vm = vm;
            this.name = name;
        }

        public void doPerfectCompile()
        {
            doSelectiveCompile(startLine, endLine);
        }

        public void doSelectiveCompile(int startLine, int endLine)
        {
        }

        public String getBody()
        {
            return body;
        }

        public void initiateBody(string name)
        {
            if (name == null)
                throw new ArgumentNullException("name");
            body = startToken + " " + name + "\n\t\n" +
                   endToken;
        }
    }
}