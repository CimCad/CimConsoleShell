using System;
using System.Collections.Generic;

namespace CimConsoleShell
{
    public class Class1
    {
        static void Main(string[] args)
        {

            //================= Connect With Application ============================
            interop.CimatronE.IApplication application = null;
            bool alwaysLaunchNewCimatron = false;
            if (alwaysLaunchNewCimatron == false)
            {
                // Connect existing launched Cimatron and if cimatron not open then launch new cimatron
                interop.CimAppAccess.AppAccess CimAppAcc = new interop.CimAppAccess.AppAccess();
                application = (interop.CimatronE.IApplication)CimAppAcc.GetApplication();
            }
            else
            {
                interop.CimAppAccess.CimUtilityApp CimUtilityApp = new interop.CimAppAccess.CimUtilityApp();
                application = (interop.CimatronE.IApplication)CimUtilityApp.GetIApplication();
            }

            if (application == null)
                return;

            switch (args[0]) {
                case "TestCommand":
                    CimatronAPIComCommandTest.MyComCommand.Execute(application);
                    break;
                
            }
            Console.ReadLine();

        }

    }
}
