using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using TopSolid.Cad.Design.Automating;
using TopSolid.Cad.Drafting.Automating;
using TopSolid.Cad.Electrode.Automating;
using TopSolid.Cam.NC.Kernel.Automating;
using TopSolid.Kernel.Automating;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnExit(ExitEventArgs e)
        {
            // 연결해제 (if connected)
            try
            {
                if (TopSolidHost.IsConnected)
                {
                    TopSolidHost.Disconnect();
                    TopSolidDesignHost.Disconnect();
                    TopSolidCamHost.Disconnect();
                    TopSolidElectrodeHost.Disconnect();
                    TopSolidDraftingHost.Disconnect();
                }
            }
            catch { }

            base.OnExit(e);
        }
    }
}
