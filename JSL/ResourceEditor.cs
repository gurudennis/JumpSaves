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

        public int BlueIngots
        {
            get
            {
                return resources_.BlueIngots;
            }
            set
            {
                if (value != resources_.BlueIngots)
                {
                    resources_.BlueIngots = value;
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

        public int OrangeIngots
        {
            get
            {
                return resources_.OrangeIngots;
            }
            set
            {
                if (value != resources_.OrangeIngots)
                {
                    resources_.OrangeIngots = value;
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

        public static int MaxIngots
        {
            get
            {
                return Math.Max(MaxIngots_Legacy, MaxIngots_New);
            }
        }

        public static readonly int MaxCredits = 500000;
        public static readonly int MaxIngots_Legacy = 1000;
        public static readonly int MaxIngots_New = 9999; // Not sure, but it's clear that the Beta version allows more than 1000

        private Resources resources_;
    }
}
