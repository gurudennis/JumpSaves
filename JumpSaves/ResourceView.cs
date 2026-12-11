using System;
using System.Windows.Forms;

namespace JumpSaves
{
    public partial class ResourceView : UserControl
    {
        public ResourceView()
        {
            InitializeComponent();
        }

        public JSL.ResourceEditor Editor
        {
            get
            {
                return editor_;
            }
            set
            {
                if (editor_ != value)
                {
                    editor_ = value;
                    OnStateChange();
                }
            }
        }

        public bool CanEdit
        {
            get
            {
                return Editor != null;
            }
        }

        public bool AllowCustomization
        {
            get
            {
                return allowCustomization_;
            }
            set
            {
                if (allowCustomization_ != value)
                {
                    allowCustomization_ = value;
                    OnStateChange();
                }
            }
        }

        private void ResourceView_Load(object sender, EventArgs e)
        {
            numericCredits.Maximum = JSL.ResourceEditor.MaxCredits;
            numericGreen.Maximum = JSL.ResourceEditor.MaxIngots;
            numericPurple.Maximum = JSL.ResourceEditor.MaxIngots;
            numericRed.Maximum = JSL.ResourceEditor.MaxIngots;
            numericTokens.Maximum = JSL.ResourceEditor.MaxTokens;

            OnStateChange();
        }

        private void numericCredits_ValueChanged(object sender, EventArgs e)
        {
            if (CanEdit)
            {
                Editor.Credits = Convert.ToInt32(numericCredits.Value);
            }
        }

        private void numericGreen_ValueChanged(object sender, EventArgs e)
        {
            if (CanEdit)
            {
                Editor.GreenIngots = Convert.ToInt32(numericGreen.Value);
            }
        }

        private void numericPurple_ValueChanged(object sender, EventArgs e)
        {
            if (CanEdit)
            {
                Editor.PurpleIngots = Convert.ToInt32(numericPurple.Value);
            }
        }

        private void numericRed_ValueChanged(object sender, EventArgs e)
        {
            if (CanEdit)
            {
                Editor.RedIngots = Convert.ToInt32(numericRed.Value);
            }
        }

        private void numericTokens_ValueChanged(object sender, EventArgs e)
        {
            if (CanEdit)
            {
                Editor.Tokens = Convert.ToInt32(numericTokens.Value);
            }
        }

        private void buttonMaxOut_Click(object sender, EventArgs e)
        {
            Editor.Credits = JSL.ResourceEditor.MaxCredits;
            Editor.GreenIngots = JSL.ResourceEditor.MaxIngots;
            Editor.PurpleIngots = JSL.ResourceEditor.MaxIngots;
            Editor.RedIngots = JSL.ResourceEditor.MaxIngots;
            Editor.Tokens = JSL.ResourceEditor.MaxTokens;
            OnStateChange();
        }

        private void OnEnabledChanged(object sender, EventArgs e)
        {
            OnStateChange();
        }

        private void OnStateChange()
        {
            buttonMaxOut.Enabled = CanEdit && AllowCustomization;

            numericCredits.Enabled = CanEdit && AllowCustomization;
            numericGreen.Enabled = CanEdit && AllowCustomization;
            numericPurple.Enabled = CanEdit && AllowCustomization;
            numericRed.Enabled = CanEdit && AllowCustomization;
            numericTokens.Enabled = CanEdit && AllowCustomization;

            numericCredits.Value = CanEdit ? Editor.Credits : 0;
            numericGreen.Value = CanEdit ? Editor.GreenIngots : 0;
            numericPurple.Value = CanEdit ? Editor.PurpleIngots : 0;
            numericTokens.Value = CanEdit ? Editor.Tokens : 0;
            numericRed.Value = CanEdit ? Editor.RedIngots : 0;
        }

        private JSL.ResourceEditor editor_;
        private bool allowCustomization_;
    }
}
