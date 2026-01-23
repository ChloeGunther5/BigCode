namespace FastReport.DevComponents.DotNetBar.Validator
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ProvideProperty("Validator2", typeof(Control)), Designer("FastReport.DevComponents.DotNetBar.Design.SuperValidatorDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ProvideProperty("Validator3", typeof(Control)), ToolboxBitmap(typeof(SuperTooltip), "Validator.SuperValidator.ico"), ToolboxItem(true), ProvideProperty("Validator1", typeof(Control))]
    public class SuperValidator : Component, IExtenderProvider
    {
        private Dictionary<Control, ValidatorBase> _Validators1;
        private Dictionary<Control, ValidatorBase> _Validators2;
        private Dictionary<Control, ValidatorBase> _Validators3;
        private ValidatorGetValueEventHandler GetValue;
        private ValidateValueEventHandler CustomValidatorValidateValue;
        private bool _SteppedValidation;
        private List<ValidatorControlPair> _LastFailedValidations;
        private int _DefaultErrorProviderHighlighterIconPadding;
        private System.Windows.Forms.ErrorProvider _ErrorProvider;
        private IErrorProvider _CustomErrorProvider;
        private FastReport.DevComponents.DotNetBar.Validator.Highlighter _Highlighter;
        private eValidationType _ValidationType;
        private Control _ContainerControl;
        private bool _Enabled;
        private bool _CancelValidatingOnControl;
        private string _LicenseKey;

        public event ValidateValueEventHandler CustomValidatorValidateValue;

        public event ValidatorGetValueEventHandler GetValue;

        public SuperValidator();
        private void AddToLastFailedValidations(ValidatorBase validator, Control control);
        private void AddValidator(Dictionary<Control, ValidatorBase> validatorCollection, Control control, ValidatorBase info);
        public bool CanExtend(object extendee);
        private void ClearAllValidators();
        private void ClearError(ValidatorBase validator, Control controlToValidate);
        public void ClearFailedValidations();
        private void ClearValidator(Dictionary<Control, ValidatorBase> validators);
        private void ContainerFormClosing(object sender, FormClosingEventArgs e);
        private void ContainerValidating(object sender, CancelEventArgs e);
        private bool ControlFailedValidation(Control control);
        private void ControlValidating(object sender, CancelEventArgs e);
        private void DestroyValidator(ValidatorBase validator);
        protected override void Dispose(bool disposing);
        private void FindOptionalValidators(Dictionary<Control, ValidatorBase> validators, string optionalValidationGroup, List<ValidatorControlPair> list);
        private List<IErrorProvider> GetErrorProviders();
        private List<ValidatorControlPair> GetOptionalValidators(string optionalValidationGroup);
        [Editor("FastReport.DevComponents.DotNetBar.Design.ValidatorEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Localizable(true), DefaultValue((string) null)]
        public ValidatorBase GetValidator1(Control c);
        [Localizable(true), Editor("FastReport.DevComponents.DotNetBar.Design.ValidatorEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue((string) null)]
        public ValidatorBase GetValidator2(Control c);
        [DefaultValue((string) null), Editor("FastReport.DevComponents.DotNetBar.Design.ValidatorEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Localizable(true)]
        public ValidatorBase GetValidator3(Control c);
        internal void InvokeCustomValidatorValidateValue(CustomValidator validator, ValidateValueEventArgs e);
        internal void InvokeGetValue(ValidatorGetValueEventArgs e);
        protected virtual void OnCustomValidatorValidateValue(CustomValidator validator, ValidateValueEventArgs e);
        protected virtual void OnGetValue(ValidatorGetValueEventArgs e);
        private void RemoveValidator(Dictionary<Control, ValidatorBase> validatorCollection, Control control);
        private void SetError(ValidatorBase validator, Control controlToValidate);
        public void SetValidator1(Control c, ValidatorBase info);
        public void SetValidator2(Control c, ValidatorBase info);
        public void SetValidator3(Control c, ValidatorBase info);
        public bool Validate();
        public bool Validate(Control controlToValidate);
        public bool Validate(Control controlToValidate, bool clearLastFailedValidations);
        private bool ValidateSingleControl(ValidatorBase validator, Control control, out bool cancelValidating);
        private bool ValidateSingleTable(Dictionary<Control, ValidatorBase> validators, Dictionary<string, bool> table);

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether validation is performed in steps meaning that if first level validation fails, second level is not validated until first level validation succeeds")]
        public bool SteppedValidation { get; set; }

        [Browsable(false)]
        public ReadOnlyCollection<ValidatorControlPair> LastFailedValidationResults { get; }

        [DefaultValue(2), Description("Indicates default ErrorProvider IconPadding when Highlighter is used with SuperValidator. Setting this property to 0 will allow you to set IconPadding for each control manually."), Category("Behavior")]
        public int DefaultErrorProviderHighlighterIconPadding { get; set; }

        [Description("Indicates error provider that is used by the validator to report validation errors."), DefaultValue((string) null), Category("Behavior")]
        public System.Windows.Forms.ErrorProvider ErrorProvider { get; set; }

        [Description("Indicates custom error provider that is used by validator to report errors. You can provide your own error validators by implementing IErrorProvider interface."), Category("Behavior"), DefaultValue((string) null), Browsable(false)]
        public IErrorProvider CustomErrorProvider { get; set; }

        [DefaultValue((string) null), Description("Highlighter component that is used to highlight validation errors."), Category("Appearance")]
        public FastReport.DevComponents.DotNetBar.Validator.Highlighter Highlighter { get; set; }

        [Description("Indicates validation type performed by the control."), DefaultValue(1), Category("Behavior")]
        public eValidationType ValidationType { get; set; }

        [DefaultValue((string) null), Category("Behavior"), Description("Indicates container control validator is bound to. Should be set to parent form.")]
        public Control ContainerControl { get; set; }

        [Description("Indicates whether validation is performed."), Category("Behavior"), DefaultValue(true)]
        public bool Enabled { get; set; }

        [Category("Behavior"), Description("Indicates whether Cancel argument in Validating event for validation type ValidatingEventPerControl is set to true when validation fails."), DefaultValue(true)]
        public bool CancelValidatingOnControl { get; set; }

        [Browsable(false), DefaultValue("")]
        public string LicenseKey { get; set; }
    }
}

