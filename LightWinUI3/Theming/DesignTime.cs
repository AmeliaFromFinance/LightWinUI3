using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;






namespace LightWinUI3
{
    /*
        * The Visual Studio designer keeps every control enabled on the design surface, so it can still be selected and moved.
        * The Enabled value set in the Properties window is kept by the designer instead, and the controls are painted with that value.
    */
    internal static class DesignTime
    {
        /* Enabled as the control should look: the designer's value in Visual Studio, Control.Enabled when the program runs. */
        public static bool IsEnabled(Control control)
        {
            ISite site = control.Site;
            if (site == null || site.DesignMode == false)
                return control.Enabled;

            /* A control in a disabled container looks disabled as well, like it does when the program runs. */
            for (Control current = control; current != null; current = current.Parent)
            {
                if (GetDesignerEnabled(current) == false)
                    return false;
            }

            return true;
        }


        /*
            * Whether a control was just placed on a form in Visual Studio, from the Toolbox or by drawing it.
            * A form being opened sites its controls while the designer is still loading, and code never sites them.
        */
        public static bool IsPlacedInDesigner(ISite site)
        {
            if (site == null || site.DesignMode == false)
                return false;

            IDesignerHost host = site.GetService(typeof(IDesignerHost)) as IDesignerHost;
            return host != null && host.Loading == false;
        }


        private static bool GetDesignerEnabled(Control control)
        {
            if (control.Site == null || control.Site.DesignMode == false)
                return control.Enabled;

            PropertyDescriptor property = TypeDescriptor.GetProperties(control)["Enabled"];
            object value = property == null ? null : property.GetValue(control);
            return (value is bool) == false || (bool)value;
        }
    }






    /* Repaints a control in the designer when the Enabled value of it or of one of its containers changes in the Properties window. */
    internal sealed class DesignEnabledTracker
    {
        private readonly Control control;
        private readonly Action changed;
        private IComponentChangeService changeService = null;


        public DesignEnabledTracker(Control control, Action changed)
        {
            this.control = control;
            this.changed = changed;
        }


        public void Attach(ISite site)
        {
            this.Detach();

            if (site == null || site.DesignMode == false)
                return;

            this.changeService = site.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
            if (this.changeService != null)
                this.changeService.ComponentChanged += ChangeService_ComponentChanged;
        }


        public void Detach()
        {
            if (this.changeService == null)
                return;

            this.changeService.ComponentChanged -= ChangeService_ComponentChanged;
            this.changeService = null;
        }


        private void ChangeService_ComponentChanged(object sender, ComponentChangedEventArgs e)
        {
            if (e.Member == null || e.Member.Name != "Enabled" || this.control.IsDisposed)
                return;

            Control changedControl = e.Component as Control;
            if (changedControl != null && (changedControl == this.control || changedControl.Contains(this.control)))
                this.changed();
        }
    }
}
