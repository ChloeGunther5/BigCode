namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Imaging;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;

    public class PropertyNode : Node, ITypeDescriptorContext, System.IServiceProvider, IWindowsFormsEditorService
    {
        private const string ID_UITypeEditorImage = "UITypeEditorImage";
        private System.ComponentModel.PropertyDescriptor _Property;
        private Color _SwatchBorderColor = Color.Black;
        private System.ComponentModel.TypeConverter _TypeConverter;
        private object _TargetComponent;
        private bool _PropertyChangedEventHandled;
        private EventHandler _PropertyValueChangedEventHandler;
        private bool _IsUsingInlineEditor;
        private ElementStyle _ValueChangedStyle;
        private ElementStyle _EditCellStyle;
        private object _Editor;
        private string _Description;
        private bool _IsReadOnly;
        private bool _IsEditing;
        public AfterEditorCreatedDelegate AfterEditorCreated;
        private Size _CachedPreferredListBoxSize = Size.Empty;
        private int _LastCacheListBoxItemCount = -1;
        private bool _EditValueChanged;
        private bool _ErrorTooltipAttached;
        private Image _ErrorImage;
        private BackgroundWorker _HighlightWorker;
        private ElementStyle _HighlightStyle;
        private bool _IsDisposing;
        private bool _IsDisposed;
        private FastReport.DevComponents.DotNetBar.PropertySettings _PropertySettings;
        private bool _IsMultiObject;
        private bool _IsPassword;
        private bool _UITypeEditorDropDownControl;

        public PropertyNode(System.ComponentModel.PropertyDescriptor property)
        {
            this._Property = property;
            this.CellNavigationEnabled = false;
            PasswordPropertyTextAttribute attribute = this._Property.Attributes[typeof(PasswordPropertyTextAttribute)] as PasswordPropertyTextAttribute;
            if ((attribute != null) && attribute.Password)
            {
                this.IsPassword = true;
            }
        }

        public virtual bool ApplyEdit()
        {
            if (!this.IsEditing)
            {
                throw new InvalidOperationException("Node is not in edit mode.");
            }
            return (this.EditValueChanged ? (!(this._Editor is TextBoxDropDown) ? this.ApplyEdit(((IPropertyValueEditor) this._Editor).EditValue) : this.ApplyEdit(((TextBoxDropDown) this._Editor).Text)) : true);
        }

        protected virtual bool ApplyEdit(object text)
        {
            Exception exception = null;
            object obj2 = null;
            obj2 = !(text is string) ? text : this.GetValueFromString((string) text, out exception);
            return this.ApplyValue(obj2, exception);
        }

        protected virtual bool ApplyValue(object value, Exception valueException)
        {
            bool flag = false;
            if ((this.GetPropertyValue(this.GetTargetComponent()) == value) && (valueException == null))
            {
                return true;
            }
            if (valueException == null)
            {
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                if (advPropertyGrid != null)
                {
                    flag = advPropertyGrid.InvokePropertyValueChanging(this.GetPropertyName(), value, this._Property, this.GetPropertyPath());
                }
                if (!flag)
                {
                    try
                    {
                        this.SetPropertyValue(this.GetTargetComponent(), value);
                        flag = true;
                        if (this._IsDisposed || this._IsDisposing)
                        {
                            return true;
                        }
                    }
                    catch (Exception exception1)
                    {
                        valueException = exception1;
                    }
                }
            }
            if (!flag)
            {
                if ((this._PropertySettings == null) || (this._PropertySettings.Image == null))
                {
                    base.Image = this.GetErrorImage();
                }
                base.IsSelectionVisible = false;
                SuperTooltip superTooltip = this.GetSuperTooltip();
                if (superTooltip != null)
                {
                    this.AttachErrorTooltip(superTooltip, valueException, value);
                }
                this.StartHighlight(this.ErrorHighlightColor);
            }
            else
            {
                if ((value != null) && (!value.Equals(this.PropertyValue) && this.PropertyType.IsPrimitive))
                {
                    flag = false;
                }
                bool flag2 = FastReport.DevComponents.DotNetBar.AdvPropertyGrid.HighlightPropertyOnUpdate && !this._IsUsingInlineEditor;
                if (this._ErrorTooltipAttached)
                {
                    flag2 = true;
                }
                this.ClearErrorMarkings();
                this.UpdateDisplayedValue();
                if (flag2)
                {
                    base.IsSelectionVisible = false;
                }
                if (flag2 && flag)
                {
                    this.StartHighlight(this.SuccessHighlightColor);
                }
                this._EditValueChanged = false;
                if ((this._Property != null) && flag)
                {
                    this.RefreshPropertyValuesCheck();
                }
            }
            return flag;
        }

        private void AttachErrorTooltip(SuperTooltip tooltip, Exception valueException, object value)
        {
            SuperTooltipInfo info = new SuperTooltipInfo {
                HeaderText = base.Text
            };
            string errorString = this.GetErrorString();
            bool flag = false;
            if ((valueException is InvalidPropertyValueException) && !string.IsNullOrEmpty(valueException.Message))
            {
                errorString = valueException.Message;
                flag = true;
            }
            else if (valueException != null)
            {
                if (!errorString.EndsWith(" "))
                {
                    errorString = errorString + " ";
                }
                errorString = errorString + valueException.Message;
            }
            info.BodyText = errorString;
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if (advPropertyGrid != null)
            {
                advPropertyGrid.InvokePrepareErrorSuperTooltip(info, this.GetPropertyName(), valueException, value);
            }
            tooltip.SetSuperTooltip(this, info);
            if (flag)
            {
                Rectangle bounds = base.Cells[0].Bounds;
                FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
                if (treeControl != null)
                {
                    bounds.Location = treeControl.PointToScreen(bounds.Location);
                }
                tooltip.ShowTooltip(this, new Point(bounds.Right - 0x12, bounds.Bottom));
            }
            this._ErrorTooltipAttached = true;
        }

        public virtual void CancelEdit()
        {
            if (this.IsEditing)
            {
                this.UpdateDisplayedValue();
                this.ClearErrorMarkings();
                this._EditValueChanged = false;
                if ((this._HighlightWorker != null) && this._HighlightWorker.IsBusy)
                {
                    this._HighlightWorker.CancelAsync();
                }
            }
        }

        private bool CanEditPropertyContent() => 
            ((this._Property == null) || (this._Property.PropertyType.IsPrimitive || (this._Property.PropertyType.IsEnum || (this._Property.PropertyType == typeof(string))))) || ((this.GetTypeEditor() == null) ? ((this.TypeConverter != null) && this.TypeConverter.CanConvertFrom(typeof(string))) : true);

        protected override bool CanKeyboardNavigate(KeyEventArgs e) => 
            !this.IsEditing || (this.IsEditing && ((!(this._Editor is TextBoxDropDown) || ((TextBoxDropDown) this._Editor).TextBox.Focused) ? ((this._Editor is IPropertyValueEditor) && ((IPropertyValueEditor) this._Editor).IsEditorFocused) : true));

        private void ChangeHighlightStyle(int alpha)
        {
            this._HighlightStyle.BackColor = Color.FromArgb(alpha, this._HighlightStyle.BackColor.R, this._HighlightStyle.BackColor.G, this._HighlightStyle.BackColor.B);
        }

        private void ClearChildNodes()
        {
            if (base.HasChildNodes)
            {
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                foreach (Node node in base.Nodes)
                {
                    FastReport.DevComponents.DotNetBar.AdvPropertyGrid.ClearPropertyNode(node, advPropertyGrid);
                    if (node.IsSelected && (advPropertyGrid.PropertyTree != null))
                    {
                        advPropertyGrid.PropertyTree.SelectedNode = null;
                    }
                }
                base.Nodes.Clear();
            }
        }

        private void ClearErrorMarkings()
        {
            SuperTooltip superTooltip = this.GetSuperTooltip();
            if (superTooltip != null)
            {
                this.EraseErrorTooltip(superTooltip);
            }
            if ((this._PropertySettings == null) || (this._PropertySettings.Image == null))
            {
                base.Image = null;
            }
            if (this._PropertySettings != null)
            {
                this.UpdatePropertySettings();
            }
        }

        protected virtual Control CreateNodeEditor()
        {
            bool effectiveReadOnly = this.GetEffectiveReadOnly();
            TextBoxDropDown down = new TextBoxDropDown();
            if (BarUtilities.UseTextRenderer)
            {
                down.BackgroundStyle.MarginLeft = 3;
            }
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if (advPropertyGrid != null)
            {
                down.Font = advPropertyGrid.Font;
            }
            down.Size = new Size(0x20, down.PreferredHeight);
            down.Visible = true;
            down.TextBox.KeyDown += new KeyEventHandler(this.EditorKeyDown);
            down.TextBox.TextChanged += new EventHandler(this.EditorTextChanged);
            down.TextBox.ReadOnly = effectiveReadOnly;
            down.TextBox.PreventEnterBeep = true;
            UITypeEditor typeEditor = this.GetTypeEditor();
            UITypeEditorEditStyle none = UITypeEditorEditStyle.None;
            if (typeEditor != null)
            {
                none = typeEditor.GetEditStyle(this);
                if (none == UITypeEditorEditStyle.Modal)
                {
                    down.ButtonCustom.Visible = true;
                    down.ButtonCustomClick += new EventHandler(this.EditorButtonCustomClick);
                }
                else if (none == UITypeEditorEditStyle.DropDown)
                {
                    down.ButtonDropDown.Visible = true;
                    down.ButtonDropDownClick += new CancelEventHandler(this.EditorButtonDropDownClick);
                }
                if (!this.IsReadOnly)
                {
                    System.ComponentModel.PropertyDescriptor propertyDescriptor = this.GetPropertyDescriptor();
                    if ((propertyDescriptor != null) && (!propertyDescriptor.PropertyType.IsAssignableFrom(typeof(string)) && ((propertyDescriptor.Converter != null) && !propertyDescriptor.Converter.CanConvertFrom(typeof(string)))))
                    {
                        down.TextBox.ReadOnly = true;
                    }
                }
            }
            if (((typeEditor == null) || (none == UITypeEditorEditStyle.None)) && !effectiveReadOnly)
            {
                this.SetupEditorAutoCompleteList(down);
                down.ButtonDropDown.Visible = this.SetupEditorPopup(down);
            }
            if (this.AfterEditorCreated != null)
            {
                this.AfterEditorCreated(this, down);
            }
            return down;
        }

        protected override void Dispose(bool disposing)
        {
            this._IsDisposed = true;
            if (this.IsEditing)
            {
                this.CancelEdit();
            }
            BackgroundWorker worker = this._HighlightWorker;
            this._HighlightWorker = null;
            if (worker != null)
            {
                worker.Dispose();
            }
            if (this._ErrorImage != null)
            {
                this._ErrorImage.Dispose();
            }
            base.Dispose(disposing);
        }

        private void EditorButtonCustomClick(object sender, EventArgs e)
        {
            BarUtilities.InvokeDelayed(delegate {
                UITypeEditor typeEditor = this.GetTypeEditor();
                if (typeEditor != null)
                {
                    object obj2 = null;
                    try
                    {
                        obj2 = typeEditor.EditValue(this, this, this.PropertyValue);
                    }
                    catch (Exception exception1)
                    {
                        MessageBoxEx.Show(exception1.Message);
                        return;
                    }
                    this.ApplyValue(obj2, null);
                }
            });
        }

        private void EditorButtonDropDownClick(object sender, CancelEventArgs e)
        {
            this.ProcessEditorDropDownClick();
            e.Cancel = true;
        }

        protected virtual void EditorKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.CancelEdit();
                FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
                if (treeControl != null)
                {
                    treeControl.Focus();
                }
                base.SetSelectedCell(base.Cells[0], eTreeAction.Keyboard);
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (this.ApplyEdit() && (!this._IsDisposed && !this._IsDisposing))
                {
                    base.SetSelectedCell(base.Cells[0], eTreeAction.Keyboard);
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
                    if (treeControl != null)
                    {
                        treeControl.Focus();
                    }
                }
            }
            else if ((e.KeyCode == Keys.Delete) && (!this.IsReadOnly && (this.IsPropertyValueNullable && (this.PropertyValue != null))))
            {
                bool flag = true;
                TextBox box = sender as TextBox;
                if ((box != null) && (box.SelectionLength != box.TextLength))
                {
                    flag = false;
                }
                if (flag)
                {
                    this.ApplyValue(null, null);
                }
            }
        }

        private void EditorTextChanged(object sender, EventArgs e)
        {
            this.EditValueChanged = true;
        }

        public virtual void EnterEditorMode(eTreeAction action, bool focusEditor)
        {
            if (this.IsEditing)
            {
                throw new InvalidOperationException("Node is already in edit mode.");
            }
            if (!base.Enabled)
            {
                throw new InvalidOperationException("Node is disabled. Cannot enter edit mode.");
            }
            if (this._IsUsingInlineEditor)
            {
                if (this._Editor is IPropertyValueEditor)
                {
                    ((IPropertyValueEditor) this._Editor).EditValue = this.PropertyValue;
                }
                this.IsEditing = true;
                if (focusEditor && (this._Editor is IPropertyValueEditor))
                {
                    ((IPropertyValueEditor) this._Editor).FocusEditor();
                }
                this.EditValueChanged = false;
            }
            else if (this._Editor == null)
            {
                this._Editor = this.CreateNodeEditor();
                TextBoxDropDown down = this._Editor as TextBoxDropDown;
                if (down == null)
                {
                    if (this._Editor is IPropertyValueEditor)
                    {
                        ((IPropertyValueEditor) this._Editor).EditValue = this.PropertyValue;
                        if (!this.IsReadOnly)
                        {
                            ((Control) this._Editor).Enabled = false;
                        }
                    }
                }
                else if (this.IsPassword)
                {
                    down.PasswordChar = FastReport.DevComponents.DotNetBar.AdvPropertyGrid.PasswordChar;
                    down.Text = this.GetPropertyTextValue();
                }
                else
                {
                    down.PasswordChar = '\0';
                    down.Text = this.EditCell.Text;
                }
                ElementStyle valueChangedStyle = this.ValueChangedStyle;
                if (ReferenceEquals(this.EditCell.StyleNormal, valueChangedStyle) && (valueChangedStyle.Font != null))
                {
                    if (down != null)
                    {
                        down.TextBox.Font = valueChangedStyle.Font;
                    }
                    else if (this._Editor is IPropertyValueEditor)
                    {
                        ((IPropertyValueEditor) this._Editor).EditorFont = valueChangedStyle.Font;
                    }
                }
                this.EditCell.HostedControl = (Control) this._Editor;
                this.IsEditing = true;
                if (focusEditor)
                {
                    if (down != null)
                    {
                        down.Focus();
                    }
                    else if (this._Editor is IPropertyValueEditor)
                    {
                        ((IPropertyValueEditor) this._Editor).FocusEditor();
                    }
                }
                this.EditValueChanged = false;
            }
        }

        private void EraseErrorTooltip(SuperTooltip tooltip)
        {
            tooltip.HideTooltip();
            tooltip.SetSuperTooltip(this, null);
            this._ErrorTooltipAttached = false;
        }

        public virtual void ExitEditorMode(eTreeAction action)
        {
            if (this.IsEditing)
            {
                Control control = this._Editor as Control;
                if (!this._IsUsingInlineEditor)
                {
                    this._Editor = null;
                    this.EditCell.HostedControl = null;
                }
                if (!(control is TextBoxDropDown) || this._IsUsingInlineEditor)
                {
                    if ((control != null) && !this._IsUsingInlineEditor)
                    {
                        if (control is IPropertyValueEditor)
                        {
                            ((IPropertyValueEditor) control).EditValueChanged -= new EventHandler(this.ValueEditorEditValueChanged);
                        }
                        control.Dispose();
                    }
                }
                else
                {
                    TextBoxDropDown down = (TextBoxDropDown) control;
                    if (down.IsPopupOpen)
                    {
                        down.CloseDropDown();
                    }
                    if ((down.DropDownControl != null) && !this._UITypeEditorDropDownControl)
                    {
                        Control dropDownControl = down.DropDownControl;
                        down.DropDownControl = null;
                        dropDownControl.Dispose();
                    }
                    down.ButtonCustomClick -= new EventHandler(this.EditorButtonCustomClick);
                    down.ButtonDropDownClick -= new CancelEventHandler(this.EditorButtonDropDownClick);
                    down.TextBox.KeyDown -= new KeyEventHandler(this.EditorKeyDown);
                    down.TextBox.TextChanged -= new EventHandler(this.EditorTextChanged);
                    down.Dispose();
                }
                if ((this._HighlightWorker != null) && this._HighlightWorker.IsBusy)
                {
                    this._HighlightWorker.CancelAsync();
                }
                this.IsEditing = false;
            }
        }

        private string GetDefaultPropertyName()
        {
            string displayName = this._Property.DisplayName;
            IPropertyGridLocalizer propertyGridLocalizer = this.PropertyGridLocalizer;
            if (propertyGridLocalizer != null)
            {
                string propertyName = propertyGridLocalizer.GetPropertyName(this._Property.Name);
                if (!string.IsNullOrEmpty(propertyName))
                {
                    displayName = propertyName;
                }
            }
            return displayName;
        }

        private ElementStyle GetDefaultStyle() => 
            ((this._PropertySettings == null) || (this._PropertySettings.Style == null)) ? null : this._PropertySettings.Style;

        private string GetDescriptionAttributeValue()
        {
            if ((this._PropertySettings != null) && (this._PropertySettings.Description != null))
            {
                return this._PropertySettings.Description;
            }
            this._Description ??= this._Property.Description;
            return this._Description;
        }

        internal TextBoxDropDown GetEditor() => 
            this._Editor as TextBoxDropDown;

        private bool GetEffectiveReadOnly() => 
            this.IsReadOnly;

        private Image GetErrorImage()
        {
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if ((advPropertyGrid != null) && (advPropertyGrid.Appearance.PropertyValueErrorImage != null))
            {
                return advPropertyGrid.Appearance.PropertyValueErrorImage;
            }
            this._ErrorImage ??= BarFunctions.LoadBitmap("SystemImages.ErrorIcon.png");
            return this._ErrorImage;
        }

        private string GetErrorString()
        {
            string message = "Error setting the value. ";
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if (advPropertyGrid != null)
            {
                message = advPropertyGrid.SystemText.ErrorSettingPropertyValueTooltip;
            }
            IPropertyGridLocalizer propertyGridLocalizer = this.PropertyGridLocalizer;
            return ((propertyGridLocalizer == null) ? (message ?? "") : (propertyGridLocalizer.GetErrorTooltipMessage(message) ?? message));
        }

        private EventDescriptor GetEventDescriptor(object value, string eventName)
        {
            EventDescriptor descriptor2;
            using (IEnumerator enumerator = ((ICustomTypeDescriptor) value).GetEvents().GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        EventDescriptor current = (EventDescriptor) enumerator.Current;
                        if (current.Name != eventName)
                        {
                            continue;
                        }
                        if (current.EventType == typeof(EventHandler))
                        {
                            descriptor2 = current;
                            break;
                        }
                    }
                    return null;
                }
            }
            return descriptor2;
        }

        protected virtual bool GetIsDefaultValue() => 
            this.GetIsDefaultValue(this.PropertyValue);

        private bool GetIsDefaultValue(object propertyValue)
        {
            DefaultValueAttribute attribute = this.GetPropertyDescriptor().Attributes[typeof(DefaultValueAttribute)] as DefaultValueAttribute;
            if (attribute != null)
            {
                return ((attribute.Value == null) ? (attribute.Value == propertyValue) : attribute.Value.Equals(propertyValue));
            }
            if (propertyValue != null)
            {
                string name = "ShouldSerialize" + this.GetPropertyName();
                System.ComponentModel.PropertyDescriptor propertyDescriptor = this.GetPropertyDescriptor();
                if ((propertyDescriptor != null) && ((propertyDescriptor.ComponentType != null) && (propertyDescriptor.ComponentType.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance) != null)))
                {
                    MethodInfo method = propertyDescriptor.ComponentType.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                    object targetComponent = this.GetTargetComponent();
                    if (method.DeclaringType.IsInstanceOfType(targetComponent))
                    {
                        object obj3 = method.Invoke(this.GetTargetComponent(), null);
                        return (!(obj3 as bool) || !((bool) obj3));
                    }
                }
            }
            return true;
        }

        protected virtual string[] GetPopupListContent()
        {
            if ((this._PropertySettings != null) && this._PropertySettings.HasProvidePropertyValueListHandler)
            {
                PropertyValueListEventArgs e = new PropertyValueListEventArgs(this.GetPropertyName(), this.GetTargetComponent(), this.PropertyDescriptor);
                this._PropertySettings.InvokeProvidePropertyValueList(e);
                if (e.IsListValid)
                {
                    return e.ValueList?.ToArray();
                }
            }
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if ((advPropertyGrid != null) && advPropertyGrid.HasProvidePropertyValueListHandler)
            {
                PropertyValueListEventArgs e = new PropertyValueListEventArgs(this.GetPropertyName(), this.GetTargetComponent(), this.PropertyDescriptor);
                advPropertyGrid.InvokeProvidePropertyValueList(e);
                if (e.IsListValid)
                {
                    return e.ValueList?.ToArray();
                }
            }
            System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
            if ((typeConverter != null) && typeConverter.GetStandardValuesSupported(this))
            {
                System.ComponentModel.TypeConverter.StandardValuesCollection standardValues = typeConverter.GetStandardValues(this);
                if ((standardValues != null) && (standardValues.Count > 0))
                {
                    string[] strArray = new string[standardValues.Count];
                    for (int i = 0; i < standardValues.Count; i++)
                    {
                        object obj2 = standardValues[i];
                        strArray[i] = typeConverter.ConvertToString(obj2);
                    }
                    return strArray;
                }
            }
            if (this.PropertyType.IsEnum)
            {
                return Enum.GetNames(this.PropertyType);
            }
            if (!(this.PropertyType == typeof(bool)))
            {
                return null;
            }
            string[] strArray2 = new string[2];
            if ((typeConverter != null) && typeConverter.CanConvertTo(typeof(string)))
            {
                strArray2[0] = (string) typeConverter.ConvertTo(false, typeof(string));
                strArray2[1] = (string) typeConverter.ConvertTo(true, typeof(string));
            }
            else
            {
                strArray2[0] = bool.FalseString;
                strArray2[1] = bool.TrueString;
            }
            return strArray2;
        }

        protected virtual unsafe Size GetPreferredListBoxSize(ref string[] items)
        {
            if ((items == null) || (items.Length == 0))
            {
                return new Size(0x60, 0x20);
            }
            FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
            if (treeControl == null)
            {
                return new Size(0x60, 0x20);
            }
            if (!this._CachedPreferredListBoxSize.IsEmpty && (this._LastCacheListBoxItemCount == items.Length))
            {
                return this._CachedPreferredListBoxSize;
            }
            Size empty = Size.Empty;
            using (Graphics graphics = treeControl.CreateGraphics())
            {
                Font font = treeControl.Font;
                for (int i = 0; i < items.Length; i++)
                {
                    Size size2 = TextDrawing.MeasureString(graphics, items[i], font);
                    size2.Width ??= (this.EditCell.Bounds.Width - 8);
                    size2.Height ??= font.Height;
                    empty.Width = Math.Max(size2.Width, empty.Width);
                    if (empty.Height >= 320)
                    {
                        if (empty.Width < 120)
                        {
                            empty.Width = 0x80;
                        }
                        break;
                    }
                    Size* sizePtr1 = &empty;
                    sizePtr1.Height += size2.Height;
                }
            }
            if (empty.Width < (this.EditCell.Bounds.Width - 8))
            {
                empty.Width = this.EditCell.Bounds.Width - 8;
            }
            this._CachedPreferredListBoxSize = empty;
            this._LastCacheListBoxItemCount = items.Length;
            return empty;
        }

        protected virtual System.ComponentModel.PropertyDescriptor GetPropertyDescriptor() => 
            this._Property;

        protected virtual string GetPropertyName() => 
            this.GetPropertyDescriptor().Name;

        public string GetPropertyPath()
        {
            string propertyName = this.GetPropertyName();
            for (Node node = base.Parent; node != null; node = node.Parent)
            {
                PropertyNode node2 = node as PropertyNode;
                if ((node2 != null) && (node2.PropertyDescriptor != null))
                {
                    propertyName = node2.GetPropertyName() + "." + propertyName;
                }
            }
            return propertyName;
        }

        private string GetPropertyTextValue() => 
            this.GetPropertyTextValue(this.PropertyValue);

        protected string GetPropertyTextValue(object propertyValue)
        {
            if ((this._PropertySettings != null) && this._PropertySettings.HasConvertPropertyValueToStringHandler)
            {
                ConvertValueEventArgs e = new ConvertValueEventArgs(null, propertyValue, this.GetPropertyName(), this.GetTargetComponent(), this.PropertyDescriptor);
                this._PropertySettings.InvokeConvertPropertyValueToString(e);
                if (e.IsConverted && (e.StringValue != null))
                {
                    return e.StringValue;
                }
            }
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if ((advPropertyGrid != null) && advPropertyGrid.HasConvertPropertyValueToStringHandler)
            {
                ConvertValueEventArgs e = new ConvertValueEventArgs(null, propertyValue, this.GetPropertyName(), this.GetTargetComponent(), this.PropertyDescriptor);
                advPropertyGrid.InvokeConvertPropertyValueToString(e);
                if (e.IsConverted && (e.StringValue != null))
                {
                    return e.StringValue;
                }
            }
            string str = null;
            System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
            try
            {
                str = typeConverter.ConvertToString(this, propertyValue);
            }
            catch (Exception)
            {
            }
            str ??= string.Empty;
            if (this.IsPassword)
            {
                str = StringHelper.Repeat(FastReport.DevComponents.DotNetBar.AdvPropertyGrid.PasswordChar, str.Length);
            }
            return str;
        }

        protected virtual object GetPropertyValue(object target)
        {
            System.ComponentModel.PropertyDescriptor propertyDescriptor = this.GetPropertyDescriptor();
            if (propertyDescriptor == null)
            {
                return null;
            }
            if (!this._IsMultiObject)
            {
                return this.GetPropertyValueCore(target, propertyDescriptor);
            }
            object[] objArray = (object[]) target;
            object propertyValueCore = this.GetPropertyValueCore(objArray[0], propertyDescriptor);
            System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
            int index = 1;
            while (true)
            {
                if (index < objArray.Length)
                {
                    object obj3 = null;
                    obj3 = !propertyDescriptor.ComponentType.IsAssignableFrom(objArray[index].GetType()) ? this.GetPropertyValueCore(objArray[index], PropertyParser.GetProperty(propertyDescriptor.Name, objArray[index], null)) : this.GetPropertyValueCore(objArray[index], propertyDescriptor);
                    if (((propertyValueCore == null) || propertyValueCore.Equals(obj3)) && ((propertyValueCore != null) || (obj3 == null)))
                    {
                        index++;
                        continue;
                    }
                    propertyValueCore = null;
                }
                return propertyValueCore;
            }
        }

        protected virtual object GetPropertyValueCore(object target, System.ComponentModel.PropertyDescriptor propertyDescriptor)
        {
            object obj2;
            if (target is ICustomTypeDescriptor)
            {
                target = ((ICustomTypeDescriptor) target).GetPropertyOwner(propertyDescriptor);
            }
            try
            {
                obj2 = propertyDescriptor.GetValue(target);
            }
            catch
            {
                throw;
            }
            return obj2;
        }

        private ElementStyle GetReadOnlyStyle()
        {
            if ((this._PropertySettings != null) && (this._PropertySettings.ReadOnlyStyle != null))
            {
                return this._PropertySettings.ReadOnlyStyle;
            }
            IPropertyElementStyleProvider styleProvider = this.StyleProvider;
            return styleProvider?.ReadOnlyStyle;
        }

        internal RefreshPropertiesAttribute GetRefreshPropertiesAttribute() => 
            this._Property.Attributes[typeof(RefreshPropertiesAttribute)] as RefreshPropertiesAttribute;

        private SuperTooltip GetSuperTooltip()
        {
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            return advPropertyGrid?.SuperTooltip;
        }

        protected virtual object GetTargetComponent()
        {
            if (this._TargetComponent == null)
            {
                for (Node node = base.Parent; node != null; node = node.Parent)
                {
                    if (node is PropertyNode)
                    {
                        return ((PropertyNode) node).GetTargetComponent();
                    }
                }
            }
            return this._TargetComponent;
        }

        private UITypeEditor GetTypeEditor()
        {
            System.ComponentModel.PropertyDescriptor propertyDescriptor = this.GetPropertyDescriptor();
            if ((this._PropertySettings != null) && (this._PropertySettings.UITypeEditor != null))
            {
                return this._PropertySettings.UITypeEditor;
            }
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if ((advPropertyGrid != null) && advPropertyGrid.HasProvideUITypeEditorHandler)
            {
                ProvideUITypeEditorEventArgs e = new ProvideUITypeEditorEventArgs(this.GetPropertyName(), propertyDescriptor);
                advPropertyGrid.InvokeProvideUITypeEditor(e);
                if (e.EditorSpecified)
                {
                    return e.UITypeEditor;
                }
            }
            object propertyValue = this.PropertyValue;
            if (propertyValue is ICustomTypeDescriptor)
            {
                UITypeEditor editor = (UITypeEditor) ((ICustomTypeDescriptor) propertyValue).GetEditor(typeof(UITypeEditor));
                if (editor != null)
                {
                    return editor;
                }
            }
            return (UITypeEditor) propertyDescriptor.GetEditor(typeof(UITypeEditor));
        }

        protected virtual object GetValueFromString(string text, out Exception exception)
        {
            object obj2 = null;
            exception = null;
            if ((this._PropertySettings != null) && this._PropertySettings.HasConvertFromStringToPropertyValueHandler)
            {
                ConvertValueEventArgs e = new ConvertValueEventArgs(text, null, this.GetPropertyName(), this.GetTargetComponent(), this.PropertyDescriptor);
                try
                {
                    this._PropertySettings.InvokeConvertFromStringToPropertyValue(e);
                }
                catch (Exception exception2)
                {
                    exception = exception2;
                }
                if (e.IsConverted)
                {
                    return e.TypedValue;
                }
            }
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if ((advPropertyGrid != null) && advPropertyGrid.HasConvertFromStringToPropertyValueHandler)
            {
                ConvertValueEventArgs e = new ConvertValueEventArgs(text, null, this.GetPropertyName(), this.GetTargetComponent(), this.PropertyDescriptor);
                try
                {
                    advPropertyGrid.InvokeConvertFromStringToPropertyValue(e);
                }
                catch (Exception exception3)
                {
                    exception = exception3;
                }
                if (e.IsConverted)
                {
                    return e.TypedValue;
                }
            }
            System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
            try
            {
                obj2 = typeConverter.ConvertFromString(this, text);
            }
            catch (Exception exception4)
            {
                exception = exception4;
            }
            return obj2;
        }

        private void HighlightWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            base.Style = this.GetDefaultStyle();
            base.IsSelectionVisible = true;
        }

        private void HighlightWorkerDoWork(object sender, DoWorkEventArgs e)
        {
            int num = 0xff;
            while (true)
            {
                while (true)
                {
                    if (num > 0)
                    {
                        if (!e.Cancel)
                        {
                            Control argument = e.Argument as Control;
                            if (argument.IsHandleCreated && !argument.IsDisposed)
                            {
                                object[] args = new object[] { num };
                                argument.BeginInvoke(new ChangeHighlightStyleDelegate(this.ChangeHighlightStyle), args);
                            }
                            try
                            {
                                new ManualResetEvent(false).WaitOne(80);
                                break;
                            }
                            catch
                            {
                            }
                        }
                        return;
                    }
                    else
                    {
                        return;
                    }
                    break;
                }
                num -= 0x19;
            }
        }

        private bool IsUsingPropertyEditor() => 
            ((this._Property != null) && (!this._Property.PropertyType.IsPrimitive && (!this._Property.PropertyType.IsEnum && (this._Property.PropertyType != typeof(string))))) && (this.GetTypeEditor() != null);

        protected virtual void LoadChildProperties()
        {
            string text = null;
            FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
            ePropertySort alphabetical = ePropertySort.Alphabetical;
            if (treeControl != null)
            {
                treeControl.BeginUpdate();
                if (treeControl.Parent is FastReport.DevComponents.DotNetBar.AdvPropertyGrid)
                {
                    alphabetical = ((FastReport.DevComponents.DotNetBar.AdvPropertyGrid) treeControl.Parent).SubPropertiesDefaultSort;
                }
            }
            try
            {
                if (base.HasChildNodes && ((treeControl != null) && ((treeControl.SelectedNode != null) && base.Nodes.Contains(treeControl.SelectedNode))))
                {
                    text = treeControl.SelectedNode.Text;
                }
                this.ClearChildNodes();
                System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
                if ((typeConverter != null) && typeConverter.GetPropertiesSupported())
                {
                    Attribute[] attributeFilter = this.AttributeFilter;
                    List<string> ignoredProperties = this.IgnoredProperties;
                    List<string> ignoredCategories = this.IgnoredCategories;
                    IPropertyGridLocalizer propertyGridLocalizer = this.PropertyGridLocalizer;
                    PropertyDescriptorCollection descriptors = PropertyParser.GetProperties(this, attributeFilter, this.PropertyValue, typeConverter.GetPropertiesSupported(this) ? typeConverter : null);
                    PropertyNodeFactory nodeFactory = this.NodeFactory;
                    if ((descriptors != null) && (descriptors.Count > 0))
                    {
                        new PropertyParser(this, this.PropertyValue, attributeFilter, nodeFactory, ignoredProperties, ignoredCategories, propertyGridLocalizer, this.PropertySettingsCollection) { 
                            HelpType = this.AdvPropertyGrid.HelpType,
                            TypeConverter = typeConverter.GetPropertiesSupported(this) ? typeConverter : null
                        }.Parse(base.Nodes, alphabetical, this.GetSuperTooltip());
                    }
                }
                if ((!string.IsNullOrEmpty(text) && base.HasChildNodes) && (treeControl != null))
                {
                    foreach (Node node in base.Nodes)
                    {
                        if (node.Text == text)
                        {
                            treeControl.SelectedNode = node;
                            break;
                        }
                    }
                }
            }
            finally
            {
                if (treeControl != null)
                {
                    treeControl.EndUpdate();
                }
            }
        }

        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        private static extern int MsgWaitForMultipleObjectsEx(int nCount, IntPtr pHandles, int dwMilliseconds, int dwWakeMask, int dwFlags);
        protected override void OnDeselected(eTreeAction action)
        {
            if (this.IsEditing)
            {
                if (this.EditValueChanged && !this.IsReadOnly)
                {
                    this.ApplyEdit();
                }
                this.ExitEditorMode(action);
            }
            base.OnDeselected(action);
        }

        internal override void OnDisplayChanged()
        {
            if (!this.IsDisposing && !this.IsDisposed)
            {
                base.OnDisplayChanged();
            }
        }

        protected override void OnExpandChanging(bool expanded, eTreeAction action)
        {
            if (expanded)
            {
                this.LoadChildProperties();
            }
            base.OnExpandChanging(expanded, action);
        }

        protected virtual void OnIsReadOnlyChanged()
        {
            Cell editCell = this.EditCell;
            if (editCell != null)
            {
                if (editCell.HostedControl is IPropertyValueEditor)
                {
                    editCell.HostedControl.Enabled = !this._IsReadOnly;
                }
                if (editCell.HostedItem is IPropertyValueEditor)
                {
                    editCell.HostedItem.Enabled = !this._IsReadOnly;
                }
            }
        }

        protected override void OnKeyboardCopy(KeyEventArgs args)
        {
            Clipboard.SetText(this.EditCell.Text);
            base.OnKeyboardCopy(args);
        }

        protected override void OnKeyboardPaste(KeyEventArgs args)
        {
            if (Clipboard.ContainsText() && !this.IsReadOnly)
            {
                this.ApplyEdit(Clipboard.GetText());
            }
            base.OnKeyboardPaste(args);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Down) && ((e.Modifiers == Keys.Alt) && !this.ProcessEditorDropDownClick()))
            {
                TextBoxDropDown down = this._Editor as TextBoxDropDown;
                if ((down != null) && (down.ButtonDropDown.Visible && (down.DropDownControl != null)))
                {
                    down.IsPopupOpen ??= true;
                }
            }
            base.OnKeyDown(e);
        }

        internal virtual void OnLoaded()
        {
            this.UpdateChildProperties();
            this.UpdatePropertySettings();
        }

        protected override void OnNodeDoubleClick(EventArgs e)
        {
            base.OnNodeDoubleClick(e);
            if (!this.GetEffectiveReadOnly() && !this.SelectNextValue())
            {
                if (this._Editor is TextBoxDropDown)
                {
                    ((TextBoxDropDown) this._Editor).TextBox.SelectAll();
                    ((TextBoxDropDown) this._Editor).Focus();
                }
                else if (this._Editor is IPropertyValueEditor)
                {
                    ((IPropertyValueEditor) this._Editor).FocusEditor();
                }
            }
        }

        protected override void OnParentChanged()
        {
            this.UpdateValueInlineEditor();
            base.OnParentChanged();
        }

        protected override void OnSelected(eTreeAction action)
        {
            if (!this._IsDisposed && !this._IsDisposing)
            {
                this.UpdateDisplayedValue();
                FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
                bool focusEditor = false;
                Point empty = Point.Empty;
                if (treeControl != null)
                {
                    empty = treeControl.PointToClient(Control.MousePosition);
                    if (this.EditCell.Bounds.Contains(empty))
                    {
                        focusEditor = true;
                    }
                }
                if ((action == eTreeAction.Keyboard) && (WinApi.HIWORD(WinApi.GetKeyState(9)) != 0))
                {
                    focusEditor = true;
                }
                if (base.Enabled && (!this.IsReadOnly && this.CanEditPropertyContent()))
                {
                    this.EnterEditorMode(action, focusEditor);
                    if (focusEditor && (!empty.IsEmpty && (this._Editor is TextBoxDropDown)))
                    {
                        ((TextBoxDropDown) this._Editor).TextBox.SelectAll();
                    }
                }
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                if (advPropertyGrid != null)
                {
                    string descriptionAttributeValue = this.GetDescriptionAttributeValue();
                    if (!string.IsNullOrEmpty(descriptionAttributeValue))
                    {
                        bool flag2 = false;
                        if (!MarkupParser.IsMarkup(ref descriptionAttributeValue))
                        {
                            flag2 = true;
                        }
                        descriptionAttributeValue = descriptionAttributeValue.Replace("<", "&lt;").Replace(">", "&gt;");
                        descriptionAttributeValue = "<b>" + base.Text + "</b><br/>" + descriptionAttributeValue;
                        if (flag2)
                        {
                            descriptionAttributeValue = descriptionAttributeValue.Replace("\n", "<br/>");
                        }
                    }
                    advPropertyGrid.HelpPanel.Text = descriptionAttributeValue;
                }
                base.OnSelected(action);
            }
        }

        protected virtual void OnTargetComponentChanged(object oldValue, object newValue)
        {
            string eventName = this.GetPropertyName() + "Changed";
            if ((oldValue != null) && this._PropertyChangedEventHandled)
            {
                try
                {
                    if (oldValue is ICustomTypeDescriptor)
                    {
                        EventDescriptor eventDescriptor = this.GetEventDescriptor(oldValue, eventName);
                        if (eventDescriptor != null)
                        {
                            eventDescriptor.RemoveEventHandler(oldValue, this.PropertyValueChangedEventHandler);
                        }
                    }
                    else
                    {
                        EventInfo info = oldValue.GetType().GetEvent(eventName);
                        if (info != null)
                        {
                            info.RemoveEventHandler(oldValue, this.PropertyValueChangedEventHandler);
                        }
                    }
                }
                finally
                {
                    this._PropertyChangedEventHandled = false;
                }
            }
            if ((newValue != null) && (this.GetPropertyDescriptor() != null))
            {
                if (newValue is ICustomTypeDescriptor)
                {
                    EventDescriptor eventDescriptor = this.GetEventDescriptor(newValue, eventName);
                    if (eventDescriptor != null)
                    {
                        try
                        {
                            eventDescriptor.AddEventHandler(newValue, this.PropertyValueChangedEventHandler);
                            this._PropertyChangedEventHandled = true;
                        }
                        catch
                        {
                            this._PropertyChangedEventHandled = false;
                        }
                    }
                }
                else
                {
                    EventInfo info2 = newValue.GetType().GetEvent(eventName);
                    if ((info2 != null) && (info2.EventHandlerType == typeof(EventHandler)))
                    {
                        try
                        {
                            info2.AddEventHandler(newValue, this.PropertyValueChangedEventHandler);
                            this._PropertyChangedEventHandled = true;
                        }
                        catch
                        {
                            this._PropertyChangedEventHandled = false;
                        }
                    }
                }
            }
        }

        private void PopupListSelectedIndexChanged(object sender, EventArgs e)
        {
            ListBox box = (ListBox) sender;
            if (box.Visible && (box.SelectedItem != null))
            {
                TextBoxDropDown down = this._Editor as TextBoxDropDown;
                down.Text = (string) box.SelectedItem;
                down.CloseDropDown();
                this.EditValueChanged = true;
                if (this.ApplyEdit())
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
                    if (treeControl != null)
                    {
                        treeControl.Focus();
                    }
                    base.SelectedCell = base.Cells[0];
                }
            }
        }

        private bool ProcessEditorDropDownClick()
        {
            UITypeEditor typeEditor = this.GetTypeEditor();
            if ((typeEditor == null) || (typeEditor.GetEditStyle(this) != UITypeEditorEditStyle.DropDown))
            {
                return false;
            }
            object obj2 = typeEditor.EditValue(this, this, this.PropertyValue);
            this.ApplyValue(obj2, null);
            return true;
        }

        private void PropertySettingsChanged(object sender, PropertyChangedEventArgs e)
        {
            if ((e.PropertyName != FastReport.DevComponents.DotNetBar.PropertySettings.NamePropertyName) && (e.PropertyName != FastReport.DevComponents.DotNetBar.PropertySettings.NamePropertyDescriptor))
            {
                this.UpdatePropertySettings();
            }
            if (e.PropertyName == "ValueEditor")
            {
                this.UpdateValueInlineEditor();
            }
        }

        private void PropertyValueChanged(object sender, EventArgs e)
        {
            this.UpdateDisplayedValue();
        }

        private void RefreshPropertyValuesCheck()
        {
            if (this._Property != null)
            {
                RefreshPropertiesAttribute refreshPropertiesAttribute = this.GetRefreshPropertiesAttribute();
                RefreshPropertiesAttribute attribute2 = null;
                if (base.Parent is PropertyNode)
                {
                    attribute2 = ((PropertyNode) base.Parent).GetRefreshPropertiesAttribute();
                }
                if ((attribute2 != null) && (attribute2.RefreshProperties == RefreshProperties.All))
                {
                    this.AdvPropertyGrid.RefreshPropertyValues(base.Parent);
                }
                else if (refreshPropertiesAttribute != null)
                {
                    if (refreshPropertiesAttribute.RefreshProperties == RefreshProperties.Repaint)
                    {
                        this.AdvPropertyGrid.RefreshPropertyValues();
                    }
                    else if (refreshPropertiesAttribute.RefreshProperties == RefreshProperties.All)
                    {
                        this.AdvPropertyGrid.RefreshProperties();
                    }
                }
                if (base.Parent is PropertyNode)
                {
                    ((PropertyNode) base.Parent).UpdateDisplayedValue(false);
                }
            }
        }

        public virtual void ReleaseInlineEditor()
        {
            this.UpdateValueInlineEditor();
        }

        protected virtual void RevertEditorValue()
        {
            Cell editCell = this.EditCell;
            if (this._Editor is TextBoxDropDown)
            {
                TextBoxDropDown down = (TextBoxDropDown) this._Editor;
                down.Text = editCell.Text;
                this.EditValueChanged = false;
                ElementStyle valueChangedStyle = this.ValueChangedStyle;
                if ((valueChangedStyle != null) && (ReferenceEquals(editCell.StyleNormal, valueChangedStyle) && (valueChangedStyle.Font != null)))
                {
                    down.TextBox.Font = valueChangedStyle.Font;
                }
                else
                {
                    down.TextBox.Font = null;
                }
            }
            else if (this._Editor is IPropertyValueEditor)
            {
                IPropertyValueEditor editor = (IPropertyValueEditor) this._Editor;
                if (!Equals(editor.EditValue, this.PropertyValue))
                {
                    editor.EditValue = this.PropertyValue;
                }
                this.EditValueChanged = false;
                ElementStyle valueChangedStyle = this.ValueChangedStyle;
                if ((valueChangedStyle != null) && (ReferenceEquals(editCell.StyleNormal, valueChangedStyle) && (valueChangedStyle.Font != null)))
                {
                    editor.EditorFont = valueChangedStyle.Font;
                }
                else
                {
                    editor.EditorFont = null;
                }
            }
        }

        public virtual bool SelectNextValue()
        {
            string[] popupListContent = this.GetPopupListContent();
            if ((popupListContent == null) || (popupListContent.Length == 0))
            {
                return false;
            }
            List<string> list = new List<string>(popupListContent);
            string text = this.EditCell.Text;
            if (string.IsNullOrEmpty(text) || !list.Contains(text))
            {
                text = list[0];
            }
            else
            {
                int num = list.IndexOf(text) + 1;
                if (num >= list.Count)
                {
                    num = 0;
                }
                text = list[num];
            }
            Exception exception = null;
            object valueFromString = this.GetValueFromString(text, out exception);
            if (exception != null)
            {
                return false;
            }
            this.SetPropertyValue(this.GetTargetComponent(), valueFromString);
            this.RefreshPropertyValuesCheck();
            this.UpdateDisplayedValue();
            if (FastReport.DevComponents.DotNetBar.AdvPropertyGrid.HighlightPropertyOnUpdate && !this._IsUsingInlineEditor)
            {
                base.IsSelectionVisible = false;
                this.StartHighlight(this.SuccessHighlightColor);
            }
            return true;
        }

        internal void SetHelpTooltip(SuperTooltip superTooltip)
        {
            string descriptionAttributeValue = this.GetDescriptionAttributeValue();
            if (string.IsNullOrEmpty(descriptionAttributeValue))
            {
                superTooltip.SetSuperTooltip(this, null);
            }
            else
            {
                SuperTooltipInfo info = new SuperTooltipInfo(base.Text, "", descriptionAttributeValue, null, null, eTooltipColor.System, true, false, Size.Empty);
                superTooltip.SetSuperTooltip(this, info);
            }
        }

        protected virtual void SetPropertyValue(object target, object value)
        {
            System.ComponentModel.PropertyDescriptor propertyDescriptor = this.GetPropertyDescriptor();
            if (propertyDescriptor != null)
            {
                if (!this._IsMultiObject)
                {
                    this.SetPropertyValueCore(target, value, propertyDescriptor);
                }
                else
                {
                    System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
                    foreach (object obj2 in (object[]) target)
                    {
                        if (propertyDescriptor.PropertyType.IsAssignableFrom(obj2.GetType()))
                        {
                            this.SetPropertyValueCore(obj2, value, propertyDescriptor);
                        }
                        else
                        {
                            System.ComponentModel.PropertyDescriptor descriptor2 = PropertyParser.GetProperty(propertyDescriptor.Name, obj2, typeConverter.GetPropertiesSupported(this) ? typeConverter : null);
                            descriptor2 ??= PropertyParser.GetProperty(propertyDescriptor.Name, obj2, null);
                            this.SetPropertyValueCore(obj2, value, descriptor2);
                        }
                    }
                }
            }
        }

        protected virtual void SetPropertyValueCore(object target, object value, System.ComponentModel.PropertyDescriptor propertyDescriptor)
        {
            this.ValidatePropertyValue(target, value, propertyDescriptor);
            bool flag = false;
            PropertyNode parent = base.Parent as PropertyNode;
            if (parent != null)
            {
                System.ComponentModel.TypeConverter typeConverter = parent.TypeConverter;
                if ((typeConverter != null) && typeConverter.GetCreateInstanceSupported(this))
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                if (target is ICustomTypeDescriptor)
                {
                    target = ((ICustomTypeDescriptor) target).GetPropertyOwner(propertyDescriptor);
                }
                try
                {
                    propertyDescriptor.SetValue(target, value);
                }
                catch
                {
                    throw;
                }
            }
            else
            {
                if (target is ICustomTypeDescriptor)
                {
                    target = ((ICustomTypeDescriptor) target).GetPropertyOwner(propertyDescriptor);
                }
                System.ComponentModel.TypeConverter typeConverter = parent.TypeConverter;
                PropertyDescriptorCollection properties = typeConverter.GetProperties(parent, parent.GetTargetComponent());
                Dictionary<string, object> propertyValues = new Dictionary<string, object>(properties.Count);
                object obj3 = null;
                int num = 0;
                while (true)
                {
                    if (num >= properties.Count)
                    {
                        try
                        {
                            obj3 = typeConverter.CreateInstance(parent, propertyValues);
                        }
                        catch (Exception exception)
                        {
                            if (!string.IsNullOrEmpty(exception.Message))
                            {
                                throw;
                            }
                            string[] strArray = new string[] { "Exception Creating New Instance Of Object For Property ", base.Text, " ", parent.PropertyType.FullName, " ", exception.ToString() };
                            throw new TargetInvocationException(string.Concat(strArray), exception);
                        }
                        if (obj3 != null)
                        {
                            parent.PropertyValue = obj3;
                        }
                        break;
                    }
                    string propertyName = this.GetPropertyName();
                    propertyValues[properties[num].Name] = ((propertyName == null) || !propertyName.Equals(properties[num].Name)) ? properties[num].GetValue(target) : value;
                    num++;
                }
            }
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if (advPropertyGrid != null)
            {
                advPropertyGrid.InvokePropertyValueChanged(this.GetPropertyName(), value, null);
            }
        }

        protected virtual void SetupEditorAutoCompleteList(TextBoxDropDown editor)
        {
            if (this.PropertyType != null)
            {
                TextBox textBox = editor.TextBox;
                System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
                string[] popupListContent = this.GetPopupListContent();
                if ((popupListContent != null) && (popupListContent.Length > 0))
                {
                    textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    textBox.AutoCompleteCustomSource.Clear();
                    textBox.AutoCompleteCustomSource.AddRange(popupListContent);
                }
            }
        }

        protected virtual bool SetupEditorPopup(TextBoxDropDown editor)
        {
            if (this.PropertyType == null)
            {
                return false;
            }
            string[] popupListContent = this.GetPopupListContent();
            if ((popupListContent == null) || (popupListContent.Length == 0))
            {
                return false;
            }
            TextBoxDropDown down = editor;
            ListBox box = new ListBox();
            box.SelectedIndexChanged += new EventHandler(this.PopupListSelectedIndexChanged);
            box.BorderStyle = BorderStyle.None;
            box.Items.AddRange(popupListContent);
            if (!string.IsNullOrEmpty(editor.Text))
            {
                box.SelectedItem = editor.Text;
            }
            down.DropDownControl = box;
            box.Size = this.GetPreferredListBoxSize(ref popupListContent);
            return true;
        }

        public void StartHighlight(Color color)
        {
            if (this._HighlightWorker != null)
            {
                if (this._HighlightWorker.IsBusy)
                {
                    this._HighlightWorker.CancelAsync();
                    return;
                }
            }
            else
            {
                this._HighlightWorker = new BackgroundWorker();
                this._HighlightWorker.WorkerSupportsCancellation = true;
                this._HighlightWorker.DoWork += new DoWorkEventHandler(this.HighlightWorkerDoWork);
                this._HighlightWorker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.HighlightWorkerCompleted);
                if (base.Style != null)
                {
                    this._HighlightStyle = base.Style.Copy();
                }
                else
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
                    this._HighlightStyle = ((treeControl == null) || (treeControl.NodeStyle == null)) ? new ElementStyle() : treeControl.NodeStyle.Copy();
                }
            }
            this._HighlightStyle.BackColor = color;
            base.Style = this._HighlightStyle;
            this._HighlightWorker.RunWorkerAsync(base.TreeControl);
        }

        void ITypeDescriptorContext.OnComponentChanged()
        {
        }

        bool ITypeDescriptorContext.OnComponentChanging() => 
            true;

        object System.IServiceProvider.GetService(System.Type serviceType)
        {
            if ((serviceType == typeof(PropertyNode)) || (serviceType == typeof(IWindowsFormsEditorService)))
            {
                return this;
            }
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if (advPropertyGrid != null)
            {
                if (advPropertyGrid.Site != null)
                {
                    return advPropertyGrid.Site.GetService(serviceType);
                }
                if ((advPropertyGrid.Parent != null) && (advPropertyGrid.Parent.Site != null))
                {
                    return advPropertyGrid.Parent.Site.GetService(serviceType);
                }
            }
            return null;
        }

        void IWindowsFormsEditorService.CloseDropDown()
        {
            TextBoxDropDown down = this._Editor as TextBoxDropDown;
            if ((down != null) && down.IsPopupOpen)
            {
                down.CloseDropDown();
            }
        }

        void IWindowsFormsEditorService.DropDownControl(Control control)
        {
            TextBoxDropDown down = this._Editor as TextBoxDropDown;
            MethodInfo method = typeof(Application).GetMethod("DoEventsModal", BindingFlags.NonPublic | BindingFlags.Static);
            if ((method != null) && (down != null))
            {
                down.DropDownControl = control;
                this._UITypeEditorDropDownControl = true;
                down.ShowDropDown();
                while ((down != null) && down.IsPopupOpen)
                {
                    method.Invoke(null, null);
                    MsgWaitForMultipleObjectsEx(0, IntPtr.Zero, 250, 0xff, 4);
                }
                if (down != null)
                {
                    down.ProcessMouseUpOnGroup();
                    down.DropDownControl = null;
                }
                this._UITypeEditorDropDownControl = false;
            }
        }

        DialogResult IWindowsFormsEditorService.ShowDialog(Form dialog) => 
            dialog.ShowDialog();

        private void UpdateChildProperties()
        {
            if (this.HasChildProperties)
            {
                base.ExpandVisibility = eNodeExpandVisibility.Visible;
                if (base.Expanded)
                {
                    this.LoadChildProperties();
                }
            }
            else
            {
                if (base.HasChildNodes)
                {
                    FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                    foreach (Node node in base.Nodes)
                    {
                        FastReport.DevComponents.DotNetBar.AdvPropertyGrid.ClearPropertyNode(node, advPropertyGrid);
                    }
                    base.Nodes.Clear();
                }
                base.Expanded = false;
                base.ExpandVisibility = eNodeExpandVisibility.Auto;
            }
        }

        public virtual void UpdateDisplayedValue()
        {
            this.UpdateDisplayedValue(true);
        }

        public virtual void UpdateDisplayedValue(bool refreshSubProperties)
        {
            if (!this._IsDisposed && !this._IsDisposing)
            {
                object propertyValue = this.PropertyValue;
                this.UpdateDisplayedValue(propertyValue, refreshSubProperties);
            }
        }

        protected virtual void UpdateDisplayedValue(object propertyValue)
        {
            this.UpdateDisplayedValue(propertyValue, true);
        }

        protected virtual void UpdateDisplayedValue(object propertyValue, bool refreshSubProperties)
        {
            if (!this._IsDisposed && !this._IsDisposing)
            {
                Cell editCell = this.EditCell;
                editCell.Text = this.GetPropertyTextValue(propertyValue);
                editCell.StyleNormal = !this.GetIsDefaultValue(propertyValue) ? this.ValueChangedStyle : this.EditCellStyle;
                this.RevertEditorValue();
                if (this.IsTypeEditorPaintValueSupported)
                {
                    UITypeEditor typeEditor = this.GetTypeEditor();
                    if ((typeEditor == null) || !typeEditor.GetPaintValueSupported(this))
                    {
                        if ((editCell.Images.Image != null) && ((editCell.Images.Image.Tag is string) && (((string) editCell.Images.Image.Tag) == "UITypeEditorImage")))
                        {
                            Image image = editCell.Images.Image;
                            editCell.Images.Image = null;
                            image.Dispose();
                        }
                    }
                    else
                    {
                        Rectangle bounds = new Rectangle(0, 0, 20, 13);
                        Bitmap image = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb) {
                            Tag = "UITypeEditorImage"
                        };
                        using (Graphics graphics = Graphics.FromImage(image))
                        {
                            bool flag = false;
                            try
                            {
                                typeEditor.PaintValue(new PaintValueEventArgs(this, propertyValue, graphics, bounds));
                            }
                            catch
                            {
                                flag = true;
                            }
                            if (flag)
                            {
                                DisplayHelp.FillRectangle(graphics, bounds, Color.White);
                            }
                            DisplayHelp.DrawRectangle(graphics, this.SwatchBorderColor, bounds);
                        }
                        editCell.Images.Image = image;
                    }
                }
                if (refreshSubProperties)
                {
                    this.UpdateChildProperties();
                }
            }
        }

        public virtual void UpdatePropertySettings()
        {
            bool flag = false;
            System.ComponentModel.TypeConverter objA = null;
            if (base.Parent is PropertyNode)
            {
                objA = ((PropertyNode) base.Parent).TypeConverter;
                if ((objA != null) && objA.GetCreateInstanceSupported(this))
                {
                    flag = true;
                }
            }
            if (this._PropertySettings == null)
            {
                base.Visible ??= true;
                bool readOnlyAttribute = false;
                if (ReferenceEquals(objA, null) | !flag)
                {
                    readOnlyAttribute = PropertyParser.GetReadOnlyAttribute(this._Property, this.GetTargetComponent());
                }
                if (readOnlyAttribute && !this.IsCollection)
                {
                    this.IsReadOnly = readOnlyAttribute;
                }
                else if (flag || this.IsUsingPropertyEditor())
                {
                    this.IsReadOnly = false;
                }
                base.Text = this.GetDefaultPropertyName();
                base.ImageAlignment = eCellPartAlignment.FarCenter;
                base.Image = null;
                if (!this._ErrorTooltipAttached)
                {
                    SuperTooltip superTooltip = this.GetSuperTooltip();
                    if (superTooltip != null)
                    {
                        superTooltip.SetSuperTooltip(this, null);
                    }
                }
            }
            else
            {
                if (base.Visible != this._PropertySettings.Visible)
                {
                    base.Visible = this._PropertySettings.Visible;
                }
                if (this.IsReadOnly != this._PropertySettings.ReadOnly)
                {
                    this.IsReadOnly = this._PropertySettings.ReadOnly;
                }
                else if (!this._ErrorTooltipAttached && !this.IsReadOnly)
                {
                    base.Style = this.GetDefaultStyle();
                }
                if (!this._ErrorTooltipAttached && (this.IsReadOnly && (this._PropertySettings.ReadOnlyTooltip != null)))
                {
                    SuperTooltip superTooltip = this.GetSuperTooltip();
                    if (superTooltip != null)
                    {
                        superTooltip.SetSuperTooltip(this, this._PropertySettings.ReadOnlyTooltip);
                    }
                }
                if (this._PropertySettings.Image != null)
                {
                    base.Image = this._PropertySettings.Image;
                    base.ImageAlignment = this._PropertySettings.ImageAlignment;
                }
                else
                {
                    base.ImageAlignment = eCellPartAlignment.FarCenter;
                    base.Image = null;
                }
                base.Text = string.IsNullOrEmpty(this._PropertySettings.DisplayName) ? this.GetDefaultPropertyName() : this._PropertySettings.DisplayName;
                if (!this._ErrorTooltipAttached && ((this._PropertySettings.Tooltip != null) && (!this._PropertySettings.ReadOnly || (this._PropertySettings.ReadOnlyTooltip == null))))
                {
                    SuperTooltip superTooltip = this.GetSuperTooltip();
                    if (superTooltip != null)
                    {
                        superTooltip.SetSuperTooltip(this, this._PropertySettings.Tooltip);
                    }
                }
            }
        }

        private void UpdateValueInlineEditor()
        {
            if (this._IsUsingInlineEditor)
            {
                Cell editCell = this.EditCell;
                Control hostedControl = editCell.HostedControl;
                if (hostedControl != null)
                {
                    editCell.HostedControl = null;
                    if (hostedControl is IPropertyValueEditor)
                    {
                        ((IPropertyValueEditor) hostedControl).EditValueChanged -= new EventHandler(this.ValueEditorEditValueChanged);
                    }
                    hostedControl.Dispose();
                }
                else if (editCell.HostedItem != null)
                {
                    BaseItem hostedItem = editCell.HostedItem;
                    editCell.HostedItem = null;
                    if (hostedItem is IPropertyValueEditor)
                    {
                        ((IPropertyValueEditor) hostedItem).EditValueChanged -= new EventHandler(this.ValueEditorEditValueChanged);
                    }
                    hostedItem.Dispose();
                }
            }
            this._IsUsingInlineEditor = false;
            if ((this._Property != null) && !this.IsDisposing)
            {
                PropertyValueEditor editor = ((this._PropertySettings == null) || (this._PropertySettings.ValueEditor == null)) ? (this._Property.Attributes[typeof(PropertyValueEditor)] as PropertyValueEditor) : this._PropertySettings.ValueEditor;
                if (editor != null)
                {
                    IPropertyValueEditor editor2 = editor.CreateEditor(this._Property, this._TargetComponent);
                    editor2.EditValueChanged += new EventHandler(this.ValueEditorEditValueChanged);
                    this._Editor = editor2;
                    if (editor2 is Control)
                    {
                        this.EditCell.HostedControl = (Control) this._Editor;
                        if (this.IsReadOnly || this.IsEditorReadOnly)
                        {
                            this.EditCell.HostedControl.Enabled = false;
                        }
                    }
                    else
                    {
                        if (!(editor2 is BaseItem))
                        {
                            throw new ArgumentException("PropertyValueEditor must inherit from Control or BaseItem.");
                        }
                        this.EditCell.HostedItem = (BaseItem) this._Editor;
                        if (this.IsReadOnly || this.IsEditorReadOnly)
                        {
                            this.EditCell.Enabled = false;
                        }
                    }
                    this._IsUsingInlineEditor = true;
                }
            }
        }

        private void ValidatePropertyValue(object target, object value, System.ComponentModel.PropertyDescriptor propertyDescriptor)
        {
            FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
            if ((advPropertyGrid != null) && advPropertyGrid.HasValidatePropertyValueHandlers)
            {
                ValidatePropertyValueEventArgs args = new ValidatePropertyValueEventArgs(propertyDescriptor.Name, value, target);
                advPropertyGrid.InvokeValidatePropertyValue(args);
                if (args.Cancel)
                {
                    throw new InvalidPropertyValueException(args.Message);
                }
            }
        }

        private void ValueEditorEditValueChanged(object sender, EventArgs e)
        {
            this.EditValueChanged = true;
            if (this.IsEditing)
            {
                this.ApplyEdit();
            }
        }

        private Color SwatchBorderColor =>
            this._SwatchBorderColor;

        protected virtual bool IsTypeEditorPaintValueSupported =>
            true;

        internal virtual System.ComponentModel.TypeConverter TypeConverter
        {
            get
            {
                if ((this._PropertySettings != null) && (this._PropertySettings.TypeConverter != null))
                {
                    return this._PropertySettings.TypeConverter;
                }
                this._TypeConverter ??= this.GetPropertyDescriptor().Converter;
                return this._TypeConverter;
            }
        }

        public virtual System.Type PropertyType
        {
            get
            {
                object propertyValue = this.PropertyValue;
                return ((propertyValue == null) ? this._Property.PropertyType : propertyValue.GetType());
            }
        }

        public virtual object PropertyValue
        {
            get
            {
                try
                {
                    return this.GetPropertyValue(this.GetTargetComponent());
                }
                catch (Exception exception1)
                {
                    return exception1;
                }
            }
            set => 
                this.ApplyValue(value, null);
        }

        internal object TargetComponent
        {
            get => 
                this._TargetComponent;
            set
            {
                object oldValue = this._TargetComponent;
                this._TargetComponent = value;
                this.OnTargetComponentChanged(oldValue, value);
            }
        }

        private EventHandler PropertyValueChangedEventHandler
        {
            get
            {
                this._PropertyValueChangedEventHandler ??= new EventHandler(this.PropertyValueChanged);
                return this._PropertyValueChangedEventHandler;
            }
        }

        public System.ComponentModel.PropertyDescriptor PropertyDescriptor
        {
            get => 
                this._Property;
            internal set
            {
                this._Property = value;
                this.UpdateValueInlineEditor();
            }
        }

        private bool IsEditorReadOnly
        {
            get
            {
                System.ComponentModel.PropertyDescriptor propertyDescriptor = this.PropertyDescriptor;
                return ((propertyDescriptor != null) && propertyDescriptor.IsReadOnly);
            }
        }

        public ElementStyle ValueChangedStyle
        {
            get
            {
                if (this._ValueChangedStyle == null)
                {
                    IPropertyElementStyleProvider styleProvider = this.StyleProvider;
                    if (styleProvider != null)
                    {
                        return styleProvider.ValueChangedStyle;
                    }
                }
                return this._ValueChangedStyle;
            }
            set => 
                this._ValueChangedStyle = value;
        }

        public ElementStyle EditCellStyle
        {
            get
            {
                if (this._EditCellStyle == null)
                {
                    IPropertyElementStyleProvider styleProvider = this.StyleProvider;
                    if (styleProvider != null)
                    {
                        return styleProvider.DefaultEditCellStyle;
                    }
                }
                return this._EditCellStyle;
            }
            set
            {
                if (!ReferenceEquals(this._EditCellStyle, value))
                {
                    this._EditCellStyle = value;
                    this.UpdateDisplayedValue();
                }
            }
        }

        public bool IsReadOnly
        {
            get => 
                this._IsReadOnly;
            set
            {
                if (this._IsReadOnly != value)
                {
                    this._IsReadOnly = value;
                    base.Style = !this._IsReadOnly ? this.GetDefaultStyle() : this.GetReadOnlyStyle();
                    this.OnIsReadOnlyChanged();
                }
            }
        }

        public IPropertyElementStyleProvider StyleProvider =>
            this.AdvPropertyGrid;

        protected virtual Cell EditCell =>
            base.Cells[1];

        public bool IsEditing
        {
            get => 
                this._IsEditing;
            internal set
            {
                if (this._IsEditing != value)
                {
                    this._IsEditing = value;
                    FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                    if (advPropertyGrid != null)
                    {
                        advPropertyGrid.OnPropertyIsEditingChanged(this);
                    }
                }
            }
        }

        internal string PropertyName =>
            this.GetPropertyName();

        protected virtual bool IsPropertyValueNullable =>
            !this._Property.PropertyType.IsValueType;

        public bool EditValueChanged
        {
            get => 
                this._EditValueChanged;
            set => 
                this._EditValueChanged = value;
        }

        private Color ErrorHighlightColor
        {
            get
            {
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                return ((advPropertyGrid == null) ? ColorScheme.GetColor(0xd99694) : advPropertyGrid.Appearance.ErrorHighlightColor);
            }
        }

        private Color SuccessHighlightColor
        {
            get
            {
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                return ((advPropertyGrid == null) ? ColorScheme.GetColor(0x9bbb59) : advPropertyGrid.Appearance.SuccessHighlightColor);
            }
        }

        internal bool IsDisposing
        {
            get => 
                this._IsDisposing;
            set => 
                this._IsDisposing = value;
        }

        internal bool IsDisposed =>
            this._IsDisposed;

        protected virtual FastReport.DevComponents.DotNetBar.AdvPropertyGrid AdvPropertyGrid
        {
            get
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = base.TreeControl;
                if (treeControl != null)
                {
                    for (Control control = treeControl.Parent; control != null; control = control.Parent)
                    {
                        if (control is FastReport.DevComponents.DotNetBar.AdvPropertyGrid)
                        {
                            return (FastReport.DevComponents.DotNetBar.AdvPropertyGrid) control;
                        }
                    }
                }
                return null;
            }
        }

        public bool HasChildProperties
        {
            get
            {
                System.ComponentModel.TypeConverter typeConverter = this.TypeConverter;
                if ((typeConverter == null) || !typeConverter.GetPropertiesSupported())
                {
                    return false;
                }
                PropertyDescriptorCollection descriptors = PropertyParser.GetProperties(this, this.AttributeFilter, this.PropertyValue, typeConverter.GetPropertiesSupported(this) ? typeConverter : null);
                return ((descriptors != null) && (descriptors.Count > 0));
            }
        }

        protected virtual Attribute[] AttributeFilter
        {
            get
            {
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                if (advPropertyGrid == null)
                {
                    return null;
                }
                Attribute[] array = new Attribute[advPropertyGrid.BrowsableAttributes.Count];
                advPropertyGrid.BrowsableAttributes.CopyTo(array, 0);
                return array;
            }
        }

        internal PropertyNodeFactory NodeFactory
        {
            get
            {
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                return ((advPropertyGrid == null) ? new PropertyNodeFactory(null) : advPropertyGrid.GetPropertyNodeFactory());
            }
        }

        public IPropertyGridLocalizer PropertyGridLocalizer =>
            this.AdvPropertyGrid;

        public FastReport.DevComponents.DotNetBar.PropertySettingsCollection PropertySettingsCollection
        {
            get
            {
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                return advPropertyGrid?.PropertySettings;
            }
        }

        public FastReport.DevComponents.DotNetBar.PropertySettings PropertySettings
        {
            get => 
                this._PropertySettings;
            set
            {
                if (!ReferenceEquals(this._PropertySettings, value))
                {
                    if (this._PropertySettings != null)
                    {
                        this._PropertySettings.PropertyChanged -= new PropertyChangedEventHandler(this.PropertySettingsChanged);
                    }
                    this._PropertySettings = value;
                    if (this._PropertySettings != null)
                    {
                        this._PropertySettings.PropertyChanged += new PropertyChangedEventHandler(this.PropertySettingsChanged);
                    }
                    this.UpdateValueInlineEditor();
                }
            }
        }

        private bool IsCollection =>
            (this._Property != null) ? ((this._Property.PropertyType.GetInterface("IList") != null) && (!this._Property.PropertyType.IsArray && this._Property.IsReadOnly)) : false;

        public List<string> IgnoredCategories
        {
            get
            {
                List<string> list = new List<string>();
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                if (advPropertyGrid != null)
                {
                    list.AddRange(advPropertyGrid.IgnoredCategories);
                }
                return list;
            }
        }

        public List<string> IgnoredProperties
        {
            get
            {
                List<string> list = new List<string>();
                FastReport.DevComponents.DotNetBar.AdvPropertyGrid advPropertyGrid = this.AdvPropertyGrid;
                if (advPropertyGrid != null)
                {
                    list.AddRange(advPropertyGrid.IgnoredProperties);
                }
                return list;
            }
        }

        public bool IsMultiObject
        {
            get => 
                this._IsMultiObject;
            internal set => 
                this._IsMultiObject = value;
        }

        public bool IsPassword
        {
            get => 
                this._IsPassword;
            set => 
                this._IsPassword = value;
        }

        public virtual IComponent Component
        {
            get
            {
                object targetComponent = this.GetTargetComponent();
                return (!(targetComponent is IComponent) ? null : ((IComponent) targetComponent));
            }
        }

        IContainer ITypeDescriptorContext.Container
        {
            get
            {
                IComponent component = this.Component;
                if (component != null)
                {
                    ISite site = component.Site;
                    if (site != null)
                    {
                        return site.Container;
                    }
                }
                return null;
            }
        }

        object ITypeDescriptorContext.Instance =>
            this.GetTargetComponent();

        System.ComponentModel.PropertyDescriptor ITypeDescriptorContext.PropertyDescriptor =>
            this.GetPropertyDescriptor();

        public delegate void AfterEditorCreatedDelegate(object sender, object editor);

        private delegate void ChangeHighlightStyleDelegate(int alpha);
    }
}

