using System;

namespace JSL
{
    public class ResourceEditor : Editor
    {
        internal ResourceEditor(Resources resources, IRootEditor rootEditor)
            : base(rootEditor)
        {
            resources_ = resources;
        }

        public int Credits
        {
            get
            {
                return resources_.Credits;
            }
            set
            {
                if (value != resources_.Credits)
                {
                    resources_.Credits = value;
                    RootEditor.IsDirty = true;
                }
            }
        }

        public int GreenIngots
        {
            get
            {
                return resources_.GreenIngots;
            }
            set
            {
                if (value != resources_.GreenIngots)
                {
                    resources_.GreenIngots = value;
                    RootEditor.IsDirty = true;
                }
            }
        }

        public int BlueIngots_Legacy
        {
            get
            {
                return resources_.BlueIngots_Legacy;
            }
            set
            {
                if (value != resources_.BlueIngots_Legacy)
                {
                    resources_.BlueIngots_Legacy = value;
                    RootEditor.IsDirty = true;
                }
            }
        }

        public int PurpleIngots
        {
            get
            {
                return resources_.PurpleIngots;
            }
            set
            {
                if (value != resources_.PurpleIngots)
                {
                    resources_.PurpleIngots = value;
                    RootEditor.IsDirty = true;
                }
            }
        }

        public int OrangeIngots_Legacy
        {
            get
            {
                return resources_.OrangeIngots_Legacy;
            }
            set
            {
                if (value != resources_.OrangeIngots_Legacy)
                {
                    resources_.OrangeIngots_Legacy = value;
                    RootEditor.IsDirty = true;
                }
            }
        }

        public int RedIngots
        {
            get
            {
                return resources_.RedIngots;
            }
            set
            {
                if (value != resources_.RedIngots)
                {
                    resources_.RedIngots = value;
                    RootEditor.IsDirty = true;
                }
            }
        }

        public int Tokens
        {
            get
            {
                return resources_.Tokens;
            }
            set
            {
                if (value != resources_.Tokens)
                {
                    resources_.Tokens = value;
                    RootEditor.IsDirty = true;
                }
            }
        }

        public static readonly int MaxCredits = 500000;
        public static readonly int MaxIngots = 100000; // unclear
        public static readonly int MaxTokens = 10000; // unclear

        private Resources resources_;
    }
}
