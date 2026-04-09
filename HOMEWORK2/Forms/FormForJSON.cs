using Drugs;
using Risks;
using Effects;
using MajorForm;
using Newtonsoft.Json;
using RootData;

namespace JSONForm
{
    public partial class FormForJSON : Form
    {
        public FormForJSON()
        {
            InitializeComponent();
        }

        public List<DrugsClass> drugsList;
        public List<RisksClass> risksList;
        public List<EffectClass> effectsList;

        private void Loadbtn_Click_1(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            var result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                try
                {
                    MainTree.Nodes.Clear();
                    string filePath = openFileDialog.FileName!;
                    string jsonText = File.ReadAllText(filePath);
                    Root data = JsonConvert.DeserializeObject<Root>(jsonText)!;
                    drugsList = data.Drugs!;
                    risksList = data.Risks!;
                    effectsList = data.Effects!;

                    var DrugsNode = new TreeNode("Наркотики");
                    foreach (var drug in drugsList)
                    {
                        DrugsNode.Nodes.Add(drug.name);
                    }

                    var RisksNode = new TreeNode("Риски");
                    foreach (var risk in risksList)
                    {
                        RisksNode.Nodes.Add(risk.level);
                    }

                    var EffectsNode = new TreeNode("Эффекты");
                    foreach (var effect in effectsList)
                    {
                        EffectsNode.Nodes.Add(effect.name);
                    }

                    MainTree.Nodes.Add(DrugsNode);
                    MainTree.Nodes.Add(RisksNode);
                    MainTree.Nodes.Add(EffectsNode);
                }
                catch (System.Xml.XmlException)
                {
                    MessageBox.Show("Неправильный файл!", "ОШИБКА", MessageBoxButtons.OK);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Неправильный файл!", "ОШИБКА", MessageBoxButtons.OK);
                }
                catch (DirectoryNotFoundException)
                {
                    MessageBox.Show("Файл не найден!", "ОШИБКА", MessageBoxButtons.OK);
                }
                catch (Newtonsoft.Json.JsonReaderException)
                {
                    MessageBox.Show("Неправильный файл!", "ОШИБКА", MessageBoxButtons.OK);
                }
            }
        }

        private void Backbtn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            var mainForm = new MainForm();
            mainForm.Show();
        }

        private void MainTree_AfterSelect_1(object sender, TreeViewEventArgs e)
        {
            string selectedNode = MainTree.SelectedNode!.Text;

            if (selectedNode == "Наркотики" && drugsList != null)
            {
                MainGrid.DataSource = drugsList;

                MainGrid.Columns["name"]!.HeaderText = "Название";
                MainGrid.Columns["type"]!.HeaderText = "Тип";
                MainGrid.Columns["origin"]!.HeaderText = "Происхождение";
                MainGrid.Columns["status"]!.HeaderText = "Статус";
                if (MainGrid.Columns.Contains("effects"))
                {
                    MainGrid.Columns.Remove("effects");
                }
                if (MainGrid.Columns.Contains("risks"))
                {
                    MainGrid.Columns.Remove("risks");
                }
            }
            else if (selectedNode == "Эффекты" && effectsList != null)
            {
                MainGrid.DataSource = effectsList;

                MainGrid.Columns["name"]!.HeaderText = "Название";
                MainGrid.Columns["description"]!.HeaderText = "Описание";
                if (MainGrid.Columns.Contains("details"))
                {
                    MainGrid.Columns.Remove("details");
                }
                if (MainGrid.Columns.Contains("medical_info"))
                {
                    MainGrid.Columns.Remove("medical_info");
                }
            }
            else if (selectedNode == "Риски" && effectsList != null)
            {
                MainGrid.DataSource = risksList;

                MainGrid.Columns["level"]!.HeaderText = "Уровень опасности";
                MainGrid.Columns["description"]!.HeaderText = "Описание";
                if (MainGrid.Columns.Contains("statistics"))
                {
                    MainGrid.Columns.Remove("statistics");
                }
                if (MainGrid.Columns.Contains("consequences"))
                {
                    MainGrid.Columns.Remove("consequences");
                }
            }
        }
    }
}