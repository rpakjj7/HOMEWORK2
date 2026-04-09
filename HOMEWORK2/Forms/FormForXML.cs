using Drugs;
using Risks;
using Effects;
using MajorForm;
using System.Xml.Linq;

namespace XMLForm
{
    public partial class FormForXML : Form
    {
        public List<DrugsClass> drugsList;
        public List<RisksClass> risksList;
        public List<EffectClass> effectsList;

        public FormForXML()
        {
            InitializeComponent();
        }

        private void Loadbtn_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            var result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                try
                {
                    MainTree.Nodes.Clear();
                    string filePath = openFileDialog.FileName!;
                    var document = XDocument.Load(filePath!);
                    drugsList = document.Root!.Element("drugs")!.Elements("drug").Select(a => new DrugsClass
                    {
                        name = a.Element("name")!.Value,
                        type = a.Element("type")!.Value,
                        origin = a.Element("origin")!.Value,
                        status = a.Element("status")!.Value,
                        effects = new EffectsData
                        {
                            short_term = a.Element("effects")!.Element("short_term")!.Value,
                            long_term = a.Element("effects")!.Element("long_term")!.Value
                        },
                        risks = new RisksData
                        {
                            level = a.Element("risks")!.Element("level")!.Value,
                            overdose = bool.Parse(a.Element("risks")!.Element("overdose")!.Value)
                        }
                    }).ToList();

                    effectsList = document.Root.Element("effects_list")!.Elements("effect").Select(a => new EffectClass
                    {
                        name = a.Element("name")!.Value,
                        description = a.Element("description")!.Value,
                        details = new DetailsData
                        {
                            duration = a.Element("details")!.Element("duration")!.Value,
                            intensity = a.Element("details")!.Element("intensity")!.Value,
                            onset = a.Element("details")!.Element("onset")!.Value
                        },
                        medical_info = new MedicalInfoData
                        {
                            mechanism = a.Element("medical_info")!.Element("mechanism")!.Value,
                            curability = a.Element("medical_info")!.Element("curability")!.Value
                        }
                    }).ToList();

                    risksList = document.Root.Element("risks")!.Elements("risk").Select(a => new RisksClass
                    {
                        level = a.Element("level")!.Value,
                        description = a.Element("description")!.Value,
                        statistics = new StatisticData
                        {
                            probability = a.Element("statistics")!.Element("probability")!.Value,
                            mortality_rate = a.Element("statistics")!.Element("mortality_rate")!.Value
                        },
                        consequences = new ConsequensesData
                        {
                            physical = a.Element("consequences")!.Element("physical")!.Value,
                            mental = a.Element("consequences")!.Element("mental")!.Value
                        }
                    }).ToList();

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
            }
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            var MainForm = new MainForm();
            MainForm.Show();
        }

        private void MainTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string selectedNode = MainTree.SelectedNode!.Text;
            string parentOfSelectedNode = MainTree.SelectedNode!.Level > 0
                ? MainTree.SelectedNode!.Parent!.Text : "";

            if (MainTree.SelectedNode.Level == 0)
            {

                if (selectedNode == "Наркотики" && drugsList != null)
                {
                    MainGrid.DataSource = drugsList;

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
            else if(MainTree.SelectedNode.Level == 1)
            {
                if(parentOfSelectedNode == "Наркотики")
                {
                    MainGrid.DataSource = drugsList.Where(a => a.name == selectedNode).ToList();
                    if (MainGrid.Columns.Contains("effects"))
                    {
                        MainGrid.Columns.Remove("effects");
                    }
                    if (MainGrid.Columns.Contains("risks"))
                    {
                        MainGrid.Columns.Remove("risks");
                    }
                }
                else if (parentOfSelectedNode == "Эффекты")
                {
                    MainGrid.DataSource = effectsList.Where(a => a.name == selectedNode).ToList();
                    if (MainGrid.Columns.Contains("details"))
                    {
                        MainGrid.Columns.Remove("details");
                    }
                    if (MainGrid.Columns.Contains("medical_info"))
                    {
                        MainGrid.Columns.Remove("medical_info");
                    }
                }
                else if (parentOfSelectedNode == "Риски")
                {
                    MainGrid.DataSource = risksList.Where(a => a.level == selectedNode).ToList();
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
}