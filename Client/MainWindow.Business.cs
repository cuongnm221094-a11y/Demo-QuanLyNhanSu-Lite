using System.Text.Json.Nodes;

namespace BaoLai.Client;
public partial class MainWindow {
    AiChatWindow? aiWindow;

    async Task OpenAiAssistant(){
        if(role.Length==0)return;
        if(latestDashboard==null){
            try{latestDashboard=(await BrowseApi("workspace")).AsObject();}catch{}
        }
        var staff=employees;
        if(staff.Count==0){
            try{staff=(await BrowseApi("records/employees")).AsArray().OfType<JsonObject>().ToList();}catch{}
        }
        var pageLabel=kind=="dashboard"?"Tổng quan điều hành":Schema.Names.GetValueOrDefault(kind,kind);
        if(aiWindow!=null){
            aiWindow.UpdateAppName(preferences.AppName);
            aiWindow.RefreshContext(latestDashboard,staff,pageLabel);
            if(aiWindow.WindowState==System.Windows.WindowState.Minimized)aiWindow.WindowState=System.Windows.WindowState.Normal;
            aiWindow.Activate();
            return;
        }
        aiWindow=new AiChatWindow(role,username,preferences.AppName,ConfigFolder,latestDashboard,staff,pageLabel){Owner=this};
        aiWindow.Closed+=(_,_)=>aiWindow=null;
        aiWindow.Show();
    }

    async Task OpenBusinessWindow(string module){
        var revision=googleMode?google?.Revision:null;
        if(module=="organization"){
            var org=new OrganizationWindow(role,BrowseApi,async department=>{await GoToFilteredPage("employees");departmentFilter.SelectedItem=department;},id=>OpenProfile(id)){Owner=this};
            await org.Reload();
            org.ShowDialog();
        }
        await RestorePageAfterDialog(revision);
    }
}
