using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace CimatronAPIComCommandTest
{
    [Guid("A876C058-E43F-48E4-9952-E252B315A967")]
    public class MyComCommand : interop.CimBaseAPI.ICimCommand, interop.CimBaseAPI.ICreateCommand
    {

        // This property allows you to enable the command in Cimatron
        public int Enable()
        {
            return 1; // return true
        }

        // This property allows you to execute your own application created in Cimatron API Command.
        public void Execute()
        {

            interop.CimServicesAPI.CimApplicationProvider AppProvider = new interop.CimServicesAPI.CimApplicationProvider();
            interop.CimatronE.IApplication CimApp = (interop.CimatronE.IApplication)AppProvider.GetApplication();
            Execute(CimApp);

        }
        public static void Execute(interop.CimatronE.IApplication application)
        {
            MessageBox.Show("Command Ran");
        }

        //This property allows you to set the Category Name of your own command.
        public string GetCategoryName()
        {
            return "CategoyName";
        }

        // This property allows you to set the Command Name of your own command.
        public string GetCommandName()
        {
            return "MyComTestCommand";
        }

        // This property allows you to set the location of your own command in Cimatron menus.
        public string GetMenuPath()
        {
            return "MainMenuName" + "\n" + "GroupName";
        }

        // This property allows you to set the string that will be shown in the status bar of Cimatron.
        public string GetPrompt()
        {
            return "My Command Prompt";
        }

        // This property allows you to set the Toolbar title of your own command.
        public string GetToolbarName()
        {
            return "My Toolbar";
        }

        // This property allows you to set the Tooltip for your own command.
        public string GetTooltip()
        {
            return "My Tooltip";
        }

        // This property allows you to set the Description for your own command.
        public string GetDescription()
        {
            return "My Command Description";
        }

        // This property allows you to define the type of file that
        // you can use to view your own Commands.
        public int IsBelongToDoc(interop.CimBaseAPI.ECommandCategory iType)
        {
            if (iType == interop.CimBaseAPI.ECommandCategory.cmCmdPart ||
                iType == interop.CimBaseAPI.ECommandCategory.cmCmdAssembly ||
                iType == interop.CimBaseAPI.ECommandCategory.cmCmdDrafting ||
                iType == interop.CimBaseAPI.ECommandCategory.cmCmdNcCad ||
                iType == interop.CimBaseAPI.ECommandCategory.cmCmdNc)
            {
                return 1; // True
            }
            else
            {
                // Disable the command on all other file types
                return 0; //False
            }
        }

        // This property allows you to Enable/Disable your own command in the Dropdown Menus.
        public int ShowInMenu()
        {
            return 1; // True
        }

        // This property allows you to Enable/Disable the command in the Toolbar.
        public int ShowInToolbar()
        {
            return 1; // True
        }

    }

}
