using System;

namespace JSL
{
    public class Resource : ArrayBasedObject
    {
        public Resource(object o, object[] parent) : base(o, parent)
        {
            if (Root.Length != ExpectedElementCount)
            {
                throw new ArgumentException($"Expected {ExpectedElementCount} elements in Resource, found {Root.Length}.");
            }
        }

        public string RawType
        {
            get
            {
                return GetPropertyStrict<string>(Index_RawType);
            }
            set
            {
                SetPropertyStrict(Index_RawType, value);
            }
        }

        public int Value
        {
            get
            {
                return GetPropertyStrict<int>(Index_Value);
            }
            set
            {
                SetPropertyStrict(Index_Value, value, PropertySetMode.Promote);
            }
        }

        private const int Index_RawType = 0;
        private const int Index_Value = 1;
        private const int ExpectedElementCount = 2;
    }

    public class Resources : ArrayBasedObject
    {
        public Resources(object o, object[] parent) : base(o, parent)
        {
            if (Root.Length != ExpectedElementCount && Root.Length != ExpectedElementCount_Legacy)
            {
                throw new ArgumentException($"Expected {ExpectedElementCount_Legacy} or {ExpectedElementCount_Legacy} elements in Resources, found {Root.Length}.");
            }
        }

        public Resource[] Elements
        {
            get
            {
                return GetFixedElementsStrict<Resource>();
            }
        }

        public int Credits
        {
            get
            {
                return Elements[Index_Credits].Value;
            }
            set
            {
                Elements[Index_Credits].Value = value;
            }
        }

        public int GreenIngots
        {
            get
            {
                return Elements[Index_GreenIngots].Value;
            }
            set
            {
                Elements[Index_GreenIngots].Value = value;
            }
        }

        public int BlueIngots_Legacy
        {
            get
            {
                return IsLegacy ? Elements[Index_BlueIngots_Legacy].Value : 0;
            }
            set
            {
                if (IsLegacy)
                {
                    Elements[Index_BlueIngots_Legacy].Value = value;
                }
            }
        }

        public int PurpleIngots
        {
            get
            {
                return Elements[IsLegacy ? Index_PurpleIngots_Legacy : Index_PurpleIngots].Value;
            }
            set
            {
                Elements[IsLegacy ? Index_PurpleIngots_Legacy : Index_PurpleIngots].Value = value;
            }
        }

        public int OrangeIngots_Legacy
        {
            get
            {
                return IsLegacy ? Elements[Index_OrangeIngots_Legacy].Value : 0;
            }
            set
            {
                if (IsLegacy)
                {
                    Elements[Index_OrangeIngots_Legacy].Value = value;
                }
            }
        }

        public int RedIngots
        {
            get
            {
                return Elements[IsLegacy ? Index_RedIngots_Legacy : Index_RedIngots].Value;
            }
            set
            {
                Elements[IsLegacy ? Index_RedIngots_Legacy : Index_RedIngots].Value = value;
            }
        }

        public int Tokens
        {
            get
            {
                return Elements[Index_Tokens].Value;
            }
            set
            {
                Elements[Index_Tokens].Value = value;
            }
        }

        public bool IsLegacy
        {
            get
            {
                return Root.Length == ExpectedElementCount_Legacy;
            }
        }

        private const int Index_Credits = 0;
        private const int Index_GreenIngots = 1;
        private const int Index_BlueIngots_Legacy = 2;
        private const int Index_PurpleIngots = 2;

        private const int Index_PurpleIngots_Legacy = 3;
        private const int Index_OrangeIngots_Legacy = 4;
        private const int Index_RedIngots = 3;
        private const int Index_Tokens = 4;
        private const int Index_RedIngots_Legacy = 5;
        private const int ExpectedElementCount = 5;
        private const int ExpectedElementCount_Legacy = 6;
    }
}
