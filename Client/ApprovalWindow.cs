using System.Globalization;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BaoLai.Client;

internal static class ApprovalPresentation {
    static string S(JsonObject? value,string key)=>value?[key]?.ToString()??"";
    public static string OperationName(string operation)=>operation switch{
        "contract"=>"Ký / cập nhật hợp đồng",
        "transfer"=>"Điều chuyển / bổ nhiệm",
        "leave"=>"Ghi nhận nghỉ việc",
        "discipline"=>"Ghi nhận khen thưởng / kỷ luật",
        _=>"Nghiệp vụ nhân sự"
    };
    public static string Stamp(string value)=>DateTimeOffset.TryParse(value,CultureInfo.InvariantCulture,DateTimeStyles.None,out var stamp)?stamp.ToOffset(TimeSpan.FromHours(7)).ToString("dd/MM/yyyy HH:mm"):value;
    static string Display(Field field,string value)=>value==""?"—":Ui.FormatValue(field.Key,value)+(field.Type=="money"?" đ":"");
    public static Grid Changes(string operation,JsonObject data,JsonObject current,JsonObject? original=null){
        var grid=new Grid();grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.1,GridUnitType.Star)});grid.ColumnDefinitions.Add(new ColumnDefinition());grid.ColumnDefinitions.Add(new ColumnDefinition());
        void Row(string label,string before,string after,bool header=false){var index=grid.RowDefinitions.Count;grid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});var changed=before!=after;
            foreach(var (text,column) in new[]{(label,0),(before,1),(after,2)}){var block=new TextBlock{Text=text,TextWrapping=TextWrapping.Wrap,FontSize=header?11:12,FontWeight=header||column==2&&changed?FontWeights.SemiBold:FontWeights.Normal,Foreground=Ui.Brush(column==2&&changed?Ui.Accent:column==0?"#62718A":"#18243D")};var cell=new Border{Child=block,Background=header?Ui.Brush("#F5F7FB"):Brushes.Transparent,BorderBrush=Ui.Brush("#E5EAF3"),BorderThickness=new Thickness(0,0,0,1),Padding=new Thickness(8,10,8,10)};Grid.SetRow(cell,index);Grid.SetColumn(cell,column);grid.Children.Add(cell);}}
        Row("Thông tin","Trước thay đổi","Nội dung cập nhật",true);
        if(operation=="leave")Row("Trạng thái",S(current,"status"),"Đã nghỉ");
        foreach(var field in Schema.Get(operation+"Flow").DistinctBy(x=>x.Key)){
            if(!data.ContainsKey(field.Key))continue;var next=S(data,field.Key);var before=S(original,field.Key);
            if(original==null&&(field.Key is "department" or "position" or "status"))before=S(current,field.Key);
            if(next==""&&before=="")continue;
            var after=(operation is "transfer" or "leave")&&(field.Key is "department" or "position")&&next==""?"Giữ nguyên":Display(field,next);
            Row(field.Label.TrimEnd(' ','*'),Display(field,before),after);
        }
        return grid;
    }
    public static string Impact(string operation,JsonObject data){
        var lines=new List<string>();
        var date=S(data,operation=="contract"?"startDate":operation=="discipline"?"eventDate":"effectiveDate");
        if(date!="")lines.Add((operation=="discipline"?"Ngày ghi nhận: ":"Ngày hiệu lực: ")+Ui.FormatValue("date",date)+".");
        if(S(data,"syncWork")=="Có")lines.Add("Đồng bộ quá trình công tác theo hợp đồng.");
        if(operation=="leave"&&S(data,"closeContracts")=="Có")lines.Add("Chấm dứt các hợp đồng còn thời hạn từ ngày nghỉ việc.");
        lines.Add("Khi xác nhận, hồ sơ nhân sự 360° và các mục liên quan sẽ được cập nhật đồng bộ.");
        return string.Join(" ",lines);
    }
}

internal sealed class WorkflowReviewWindow : Window {
    public WorkflowReviewWindow(string operation,string title,JsonObject data,JsonObject current,JsonObject? original){
        Style=(Style)Application.Current.FindResource(typeof(Window));Title="Đối chiếu nghiệp vụ";Width=860;Height=700;MinWidth=680;MinHeight=500;MaxHeight=SystemParameters.WorkArea.Height;MaxWidth=SystemParameters.WorkArea.Width;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        Background=Ui.Brush("#F5F7FB");var root=new DockPanel{Margin=new Thickness(24)};Content=root;
        var heading=new StackPanel{Margin=new Thickness(0,0,0,16)};DockPanel.SetDock(heading,Dock.Top);root.Children.Add(heading);
        var caption=Ui.Text(title,22,bold:true);caption.TextWrapping=TextWrapping.Wrap;heading.Children.Add(caption);
        heading.Children.Add(new TextBlock{Text="Kiểm tra nội dung và ảnh hưởng đến hồ sơ nhân sự trước khi lưu.",TextWrapping=TextWrapping.Wrap,Foreground=Ui.Brush("#62718A"),Margin=new Thickness(0,6,0,0)});
        var footer=new StackPanel{Margin=new Thickness(0,16,0,0)};DockPanel.SetDock(footer,Dock.Bottom);root.Children.Add(footer);
        var impact=new TextBlock{Text=ApprovalPresentation.Impact(operation,data),TextWrapping=TextWrapping.Wrap,Foreground=Ui.Brush(Ui.Accent),Margin=new Thickness(0,0,0,16)};footer.Children.Add(impact);
        var actions=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};footer.Children.Add(actions);
        var back=new Button{Content="Quay lại chỉnh sửa",IsCancel=true,Margin=new Thickness(0,0,10,0)};back.Click+=(_,_)=>DialogResult=false;actions.Children.Add(back);
        var confirm=new Button{Content="Xác nhận lưu & áp dụng",IsDefault=true,Background=Ui.Brush(Ui.Accent),Foreground=Brushes.White,BorderBrush=Ui.Brush(Ui.Accent),MinWidth=165,Margin=new Thickness(0)};
        confirm.Click+=(_,_)=>{DialogResult=true;};actions.Children.Add(confirm);
        var comparison=ApprovalPresentation.Changes(operation,data,current,original);
        root.Children.Add(Ui.Card(new ScrollViewer{Content=comparison,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled},new Thickness(16)));
    }
}
