using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class TrainerTransactionForm : Form
    {
        TextBox idBox = new(); TextBox nameBox = new(); TextBox regionBox = new(); TextBox contactBox = new(); TextBox emailBox = new(); TextBox searchBox = new();
        ComboBox statusBox = new(); DataGridView grid = new();

        public TrainerTransactionForm()
        {
            Text = "Trainer Transaction - FujiPoot Information System"; Width = 1280; Height = 800; BackColor = Theme.Background; FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            BuildSidebar();
            var top = UiFactory.CreateCard(236, 18, 1018, 70); Controls.Add(top); top.Controls.Add(UiFactory.CreateLabel("Trainer Transaction", 20, 20, 300, 30, Theme.TitleFont(15), Theme.Text));
            var form = UiFactory.CreateCard(236, 106, 360, 610); Controls.Add(form); form.Controls.Add(UiFactory.CreateLabel("Trainer Details", 20, 18, 220, 26, Theme.TitleFont(13), Theme.Text));
            AddLabelBox(form,"Trainer ID",20,58, ref idBox, true); AddLabelBox(form,"Trainer Name",20,126, ref nameBox); AddLabelBox(form,"Region Name",20,194, ref regionBox); AddLabelBox(form,"Contact Number",20,262, ref contactBox); AddLabelBox(form,"Email",20,330, ref emailBox);
            form.Controls.Add(UiFactory.CreateLabel("Status",20,398,120,22,Theme.BodyFont(10),Theme.Text)); statusBox = new ComboBox{Left=20,Top=422,Width=300,DropDownStyle=ComboBoxStyle.DropDownList}; statusBox.Items.AddRange(new[]{"Active","Inactive"}); statusBox.SelectedIndex=0; form.Controls.Add(statusBox);
            var add=UiFactory.CreateButton("Add",20,492,80,38,Theme.Primary,Color.White); add.Click+=Add; form.Controls.Add(add);
            var upd=UiFactory.CreateButton("Update",110,492,90,38,Color.White,Color.Black); upd.Click+=Update; form.Controls.Add(upd);
            var clear=UiFactory.CreateButton("Clear",210,492,80,38,Color.White,Color.Black); clear.Click+=(s,e)=>Clear(); form.Controls.Add(clear);
            var list = UiFactory.CreateCard(616,106,638,610); Controls.Add(list); list.Controls.Add(UiFactory.CreateLabel("Trainer List / Search",20,18,260,26,Theme.TitleFont(13),Theme.Text));
            searchBox = UiFactory.CreateTextBox(20,58,330); list.Controls.Add(searchBox); var search=UiFactory.CreateButton("Search",366,56,90,36,Theme.Primary,Color.White); search.Click+=(s,e)=>LoadData(searchBox.Text.Trim()); list.Controls.Add(search); var refresh=UiFactory.CreateButton("Refresh",466,56,90,36,Color.White,Color.Black); refresh.Click+=(s,e)=>LoadData(); list.Controls.Add(refresh);
            grid = new DataGridView{Left=20,Top=110,Width=596,Height=420,ReadOnly=true,AllowUserToAddRows=false,RowHeadersVisible=false,BackgroundColor=Color.White,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect}; grid.CellClick+=GridClick; list.Controls.Add(grid);
            var back=UiFactory.CreateButton("Back to Dashboard",386,548,170,40,Color.White,Color.Black); back.Click+=(s,e)=>Navigation.Open(this,new DashboardForm()); list.Controls.Add(back);
            LoadData();
        }
        void BuildSidebar(){ var side=new Panel{Left=0,Top=0,Width=220,Height=800,BackColor=Color.FromArgb(15,23,42)}; Controls.Add(side); side.Controls.Add(UiFactory.CreateLabel("FP",20,26,40,28,Theme.TitleFont(16),Color.White)); side.Controls.Add(UiFactory.CreateLabel("FujiPoot",62,28,120,24,Theme.TitleFont(13),Color.White)); var b=UiFactory.CreateSidebarButton("Dashboard",96); b.Click+=(s,e)=>Navigation.Open(this,new DashboardForm()); side.Controls.Add(b); side.Controls.Add(UiFactory.CreateSidebarButton("Trainer Transaction",148)); var p=UiFactory.CreateSidebarButton("Pokemon Transaction",200); p.Click+=(s,e)=>Navigation.Open(this,new PokemonTransactionForm()); side.Controls.Add(p); var a=UiFactory.CreateSidebarButton("Assignment",252); a.Click+=(s,e)=>Navigation.Open(this,new TrainerPokemonTransactionForm()); side.Controls.Add(a); var r=UiFactory.CreateSidebarButton("Reports",304); r.Click+=(s,e)=>Navigation.Open(this,new ReportGeneratorForm()); side.Controls.Add(r); }
        void AddLabelBox(Control c,string lab,int x,int y,ref TextBox box,bool ro=false){ c.Controls.Add(UiFactory.CreateLabel(lab,x,y,160,22,Theme.BodyFont(10),Theme.Text)); box=UiFactory.CreateTextBox(x,y+24,300); box.ReadOnly=ro; c.Controls.Add(box); }
        bool Valid(){ if(string.IsNullOrWhiteSpace(nameBox.Text)||string.IsNullOrWhiteSpace(regionBox.Text)){MessageBox.Show("Please enter trainer name and region.");return false;} return true;}
        void Add(object? s,EventArgs e){ if(!Valid())return; Exec("INSERT INTO trainer_transactions(trainer_name,region_name,contact_number,email,status) VALUES(@n,@r,@c,@e,@st)", false); }
        void Update(object? s,EventArgs e){ if(string.IsNullOrWhiteSpace(idBox.Text)){MessageBox.Show("Select a trainer first.");return;} if(!Valid())return; Exec("UPDATE trainer_transactions SET trainer_name=@n, region_name=@r, contact_number=@c, email=@e, status=@st WHERE trainer_id=@id", true); }
        void Exec(string q,bool withId){ try{ using var conn=new DatabaseConnection().GetConnection(); conn.Open(); using var cmd=new MySqlCommand(q,conn); cmd.Parameters.AddWithValue("@n",nameBox.Text.Trim()); cmd.Parameters.AddWithValue("@r",regionBox.Text.Trim()); cmd.Parameters.AddWithValue("@c",contactBox.Text.Trim()); cmd.Parameters.AddWithValue("@e",emailBox.Text.Trim()); cmd.Parameters.AddWithValue("@st",statusBox.Text); if(withId)cmd.Parameters.AddWithValue("@id",idBox.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Transaction saved successfully."); Clear(); LoadData(); }catch(Exception ex){MessageBox.Show(ex.Message,"Database Error");}}
        void LoadData(string k=""){ try{ using var conn=new DatabaseConnection().GetConnection(); conn.Open(); string q="SELECT trainer_id, trainer_name, region_name, contact_number, email, status, created_at FROM trainer_transactions WHERE trainer_name LIKE @k OR region_name LIKE @k OR email LIKE @k ORDER BY trainer_id DESC"; using var cmd=new MySqlCommand(q,conn); cmd.Parameters.AddWithValue("@k","%"+k+"%"); using var ad=new MySqlDataAdapter(cmd); var dt=new DataTable(); ad.Fill(dt); grid.DataSource=dt; }catch(Exception ex){MessageBox.Show(ex.Message,"Database Error");}}
        void GridClick(object? s,DataGridViewCellEventArgs e){ if(e.RowIndex<0)return; var r=grid.Rows[e.RowIndex]; idBox.Text=r.Cells["trainer_id"].Value?.ToString(); nameBox.Text=r.Cells["trainer_name"].Value?.ToString(); regionBox.Text=r.Cells["region_name"].Value?.ToString(); contactBox.Text=r.Cells["contact_number"].Value?.ToString(); emailBox.Text=r.Cells["email"].Value?.ToString(); statusBox.Text=r.Cells["status"].Value?.ToString(); }
        void Clear(){ idBox.Text=nameBox.Text=regionBox.Text=contactBox.Text=emailBox.Text=searchBox.Text=""; statusBox.SelectedIndex=0; }
    }
}
