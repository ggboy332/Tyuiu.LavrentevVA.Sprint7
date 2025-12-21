using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppUrbanTransport
{
    partial class FormMain_LVA
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStripMain_LVA;
        private ToolStrip toolStripMain_LVA;
        private StatusStrip statusStripBottom_LVA;
        private ToolTip toolTipMain_LVA;
        private DataGridView dataGridViewRoutes_LVA;
        private Panel panelFilters_LVA;
        private TextBox textBoxSearch_LVA;
        private Label labelSearch_LVA;
        private ComboBox comboBoxTypeFilter_LVA;
        private Label labelTypeFilter_LVA;
        private CheckBox checkBoxFrom_LVA;
        private DateTimePicker dateTimePickerFrom_LVA;
        private CheckBox checkBoxTo_LVA;
        private DateTimePicker dateTimePickerTo_LVA;
        private CheckBox checkBoxMin_LVA;
        private NumericUpDown numericUpDownMin_LVA;
        private CheckBox checkBoxMax_LVA;
        private NumericUpDown numericUpDownMax_LVA;
        private SplitContainer splitContainerMain_LVA;
        private Panel panelChart_LVA;
        private GroupBox groupBoxAddEdit_LVA;
        private TextBox textBoxType_LVA;
        private TextBox textBoxNumber_LVA;
        private DateTimePicker dateTimePickerEditDate_LVA;
        private TextBox textBoxStart_LVA;
        private TextBox textBoxEnd_LVA;
        private NumericUpDown numericUpDownTime_LVA;
        private TextBox textBoxNotes_LVA;
        private Button buttonAdd_LVA;
        private Button buttonDelete_LVA;
        private Button buttonResetFilters_LVA; // кнопка для сброса фильтров
        private ToolStripMenuItem menuFile_LVA;
        private ToolStripMenuItem menuOpen_LVA;
        private ToolStripMenuItem menuSave_LVA;
        private ToolStripMenuItem menuExit_LVA;
        private ToolStripMenuItem menuEdit_LVA;
        private ToolStripMenuItem menuAdd_LVA;
        private ToolStripMenuItem menuDelete_LVA;
        private ToolStripMenuItem menuHelp_LVA;
        private ToolStripMenuItem menuAbout_LVA;
        private ToolStripMenuItem menuUserGuide_LVA;
        private ToolStripButton toolButtonOpen_LVA;
        private ToolStripButton toolButtonSave_LVA;
        private ToolStripButton toolButtonAdd_LVA;
        private ToolStripButton toolButtonDelete_LVA;
        private ToolStripButton toolButtonAbout_LVA;
        private ToolStripStatusLabel toolStripStatusCount_LVA;
        private ToolStripStatusLabel toolStripStatusSum_LVA;
        private ToolStripStatusLabel toolStripStatusAvg_LVA;
        private ToolStripStatusLabel toolStripStatusMin_LVA;
        private ToolStripStatusLabel toolStripStatusMax_LVA;
        private Label labelType_LVA;
        private Label labelNumber_LVA;
        private Label labelDate_LVA;
        private Label labelStart_LVA;
        private Label labelEnd_LVA;
        private Label labelTime_LVA;
        private Label labelNotes_LVA;
        private Panel panelChartTools_LVA; // панель инструментов для диаграммы
        private ComboBox comboBoxChartType_LVA; // выбор типа диаграммы
        private Button buttonChartColor_LVA; // выбор цвета столбиков
        private Button buttonChartExport_LVA; // экспорт диаграммы в PNG
        private CheckBox checkBoxLinkFilter_LVA; // синхронный фильтр по клику на диаграмме
        private Button buttonDemoData_LVA; // генерация демо-данных
        private Label labelCountAfterFilters_LVA; // метка с количеством после фильтров
        private CheckBox checkBoxHeatmapRows_LVA; // тепловая окраска строк

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStripMain_LVA = new MenuStrip();
            menuFile_LVA = new ToolStripMenuItem();
            menuOpen_LVA = new ToolStripMenuItem();
            menuSave_LVA = new ToolStripMenuItem();
            menuExit_LVA = new ToolStripMenuItem();
            menuEdit_LVA = new ToolStripMenuItem();
            menuAdd_LVA = new ToolStripMenuItem();
            menuDelete_LVA = new ToolStripMenuItem();
            menuHelp_LVA = new ToolStripMenuItem();
            menuUserGuide_LVA = new ToolStripMenuItem();
            menuAbout_LVA = new ToolStripMenuItem();
            toolStripMain_LVA = new ToolStrip();
            toolButtonOpen_LVA = new ToolStripButton();
            toolButtonSave_LVA = new ToolStripButton();
            toolButtonAdd_LVA = new ToolStripButton();
            toolButtonDelete_LVA = new ToolStripButton();
            toolButtonAbout_LVA = new ToolStripButton();
            statusStripBottom_LVA = new StatusStrip();
            toolStripStatusCount_LVA = new ToolStripStatusLabel();
            toolStripStatusSum_LVA = new ToolStripStatusLabel();
            toolStripStatusAvg_LVA = new ToolStripStatusLabel();
            toolStripStatusMin_LVA = new ToolStripStatusLabel();
            toolStripStatusMax_LVA = new ToolStripStatusLabel();
            toolTipMain_LVA = new ToolTip(components);
            dataGridViewRoutes_LVA = new DataGridView();
            panelFilters_LVA = new Panel();
            labelSearch_LVA = new Label();
            textBoxSearch_LVA = new TextBox();
            labelTypeFilter_LVA = new Label();
            comboBoxTypeFilter_LVA = new ComboBox();
            checkBoxFrom_LVA = new CheckBox();
            dateTimePickerFrom_LVA = new DateTimePicker();
            checkBoxTo_LVA = new CheckBox();
            dateTimePickerTo_LVA = new DateTimePicker();
            checkBoxMin_LVA = new CheckBox();
            numericUpDownMin_LVA = new NumericUpDown();
            checkBoxMax_LVA = new CheckBox();
            numericUpDownMax_LVA = new NumericUpDown();
            splitContainerMain_LVA = new SplitContainer();
            panelChart_LVA = new Panel();
            groupBoxAddEdit_LVA = new GroupBox();
            labelType_LVA = new Label();
            textBoxType_LVA = new TextBox();
            labelNumber_LVA = new Label();
            textBoxNumber_LVA = new TextBox();
            labelDate_LVA = new Label();
            dateTimePickerEditDate_LVA = new DateTimePicker();
            labelStart_LVA = new Label();
            textBoxStart_LVA = new TextBox();
            labelEnd_LVA = new Label();
            textBoxEnd_LVA = new TextBox();
            labelTime_LVA = new Label();
            numericUpDownTime_LVA = new NumericUpDown();
            labelNotes_LVA = new Label();
            textBoxNotes_LVA = new TextBox();
            buttonAdd_LVA = new Button();
            buttonDelete_LVA = new Button();
            buttonResetFilters_LVA = new Button();
            panelChartTools_LVA = new Panel();
            comboBoxChartType_LVA = new ComboBox();
            buttonChartColor_LVA = new Button();
            buttonChartExport_LVA = new Button();
            checkBoxLinkFilter_LVA = new CheckBox();
            buttonDemoData_LVA = new Button();
            labelCountAfterFilters_LVA = new Label();
            checkBoxHeatmapRows_LVA = new CheckBox();
            menuStripMain_LVA.SuspendLayout();
            toolStripMain_LVA.SuspendLayout();
            statusStripBottom_LVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_LVA).BeginInit();
            panelFilters_LVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMin_LVA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMax_LVA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_LVA).BeginInit();
            splitContainerMain_LVA.Panel1.SuspendLayout();
            splitContainerMain_LVA.Panel2.SuspendLayout();
            splitContainerMain_LVA.SuspendLayout();
            groupBoxAddEdit_LVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTime_LVA).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain_LVA
            // 
            menuStripMain_LVA.Items.AddRange(new ToolStripItem[] { menuFile_LVA, menuEdit_LVA, menuHelp_LVA });
            menuStripMain_LVA.Location = new Point(0, 0);
            menuStripMain_LVA.Name = "menuStripMain_LVA";
            menuStripMain_LVA.Size = new Size(1195, 24);
            menuStripMain_LVA.TabIndex = 4;
            // 
            // menuFile_LVA
            // 
            menuFile_LVA.DropDownItems.AddRange(new ToolStripItem[] { menuOpen_LVA, menuSave_LVA, menuExit_LVA });
            menuFile_LVA.Name = "menuFile_LVA";
            menuFile_LVA.Size = new Size(48, 20);
            menuFile_LVA.Text = "Файл";
            // 
            // menuOpen_LVA
            // 
            menuOpen_LVA.Name = "menuOpen_LVA";
            menuOpen_LVA.Size = new Size(132, 22);
            menuOpen_LVA.Text = "Открыть";
            menuOpen_LVA.Click += buttonOpen_LVA_Click;
            // 
            // menuSave_LVA
            // 
            menuSave_LVA.Name = "menuSave_LVA";
            menuSave_LVA.Size = new Size(132, 22);
            menuSave_LVA.Text = "Сохранить";
            menuSave_LVA.Click += buttonSave_LVA_Click;
            // 
            // menuExit_LVA
            // 
            menuExit_LVA.Name = "menuExit_LVA";
            menuExit_LVA.Size = new Size(132, 22);
            menuExit_LVA.Text = "Выход";
            menuExit_LVA.Click += menuExit_LVA_Click;
            // 
            // menuEdit_LVA
            // 
            menuEdit_LVA.DropDownItems.AddRange(new ToolStripItem[] { menuAdd_LVA, menuDelete_LVA });
            menuEdit_LVA.Name = "menuEdit_LVA";
            menuEdit_LVA.Size = new Size(59, 20);
            menuEdit_LVA.Text = "Правка";
            // 
            // menuAdd_LVA
            // 
            menuAdd_LVA.Name = "menuAdd_LVA";
            menuAdd_LVA.Size = new Size(126, 22);
            menuAdd_LVA.Text = "Добавить";
            menuAdd_LVA.Click += buttonAdd_LVA_Click;
            // 
            // menuDelete_LVA
            // 
            menuDelete_LVA.Name = "menuDelete_LVA";
            menuDelete_LVA.Size = new Size(126, 22);
            menuDelete_LVA.Text = "Удалить";
            menuDelete_LVA.Click += buttonDelete_LVA_Click;
            // 
            // menuHelp_LVA
            // 
            menuHelp_LVA.DropDownItems.AddRange(new ToolStripItem[] { menuUserGuide_LVA, menuAbout_LVA });
            menuHelp_LVA.Name = "menuHelp_LVA";
            menuHelp_LVA.Size = new Size(65, 20);
            menuHelp_LVA.Text = "Справка";
            // 
            // menuUserGuide_LVA
            // 
            menuUserGuide_LVA.Name = "menuUserGuide_LVA";
            menuUserGuide_LVA.Size = new Size(221, 22);
            menuUserGuide_LVA.Text = "Руководство пользователя";
            menuUserGuide_LVA.Click += buttonUserGuide_LVA_Click;
            // 
            // menuAbout_LVA
            // 
            menuAbout_LVA.Name = "menuAbout_LVA";
            menuAbout_LVA.Size = new Size(221, 22);
            menuAbout_LVA.Text = "О программе";
            menuAbout_LVA.Click += buttonAbout_LVA_Click;
            // 
            // toolStripMain_LVA
            // 
            toolStripMain_LVA.Items.AddRange(new ToolStripItem[] { toolButtonOpen_LVA, toolButtonSave_LVA, toolButtonAdd_LVA, toolButtonDelete_LVA, toolButtonAbout_LVA });
            toolStripMain_LVA.Location = new Point(0, 24);
            toolStripMain_LVA.Name = "toolStripMain_LVA";
            toolStripMain_LVA.Size = new Size(1195, 25);
            toolStripMain_LVA.TabIndex = 3;
            // 
            // toolButtonOpen_LVA
            // 
            toolButtonOpen_LVA.Name = "toolButtonOpen_LVA";
            toolButtonOpen_LVA.Size = new Size(58, 22);
            toolButtonOpen_LVA.Text = "Открыть";
            toolButtonOpen_LVA.ToolTipText = "Открыть CSV";
            toolButtonOpen_LVA.Click += buttonOpen_LVA_Click;
            // 
            // toolButtonSave_LVA
            // 
            toolButtonSave_LVA.Name = "toolButtonSave_LVA";
            toolButtonSave_LVA.Size = new Size(69, 22);
            toolButtonSave_LVA.Text = "Сохранить";
            toolButtonSave_LVA.ToolTipText = "Сохранить CSV";
            toolButtonSave_LVA.Click += buttonSave_LVA_Click;
            // 
            // toolButtonAdd_LVA
            // 
            toolButtonAdd_LVA.Name = "toolButtonAdd_LVA";
            toolButtonAdd_LVA.Size = new Size(63, 22);
            toolButtonAdd_LVA.Text = "Добавить";
            toolButtonAdd_LVA.Click += buttonAdd_LVA_Click;
            // 
            // toolButtonDelete_LVA
            // 
            toolButtonDelete_LVA.Name = "toolButtonDelete_LVA";
            toolButtonDelete_LVA.Size = new Size(55, 22);
            toolButtonDelete_LVA.Text = "Удалить";
            toolButtonDelete_LVA.Click += buttonDelete_LVA_Click;
            // 
            // toolButtonAbout_LVA
            // 
            toolButtonAbout_LVA.Name = "toolButtonAbout_LVA";
            toolButtonAbout_LVA.Size = new Size(86, 22);
            toolButtonAbout_LVA.Text = "О программе";
            toolButtonAbout_LVA.Click += buttonAbout_LVA_Click;
            // 
            // statusStripBottom_LVA
            // 
            statusStripBottom_LVA.Items.AddRange(new ToolStripItem[] { toolStripStatusCount_LVA, toolStripStatusSum_LVA, toolStripStatusAvg_LVA, toolStripStatusMin_LVA, toolStripStatusMax_LVA });
            statusStripBottom_LVA.Location = new Point(0, 439);
            statusStripBottom_LVA.Name = "statusStripBottom_LVA";
            statusStripBottom_LVA.Size = new Size(1195, 22);
            statusStripBottom_LVA.TabIndex = 5;
            // 
            // toolStripStatusCount_LVA
            // 
            toolStripStatusCount_LVA.Name = "toolStripStatusCount_LVA";
            toolStripStatusCount_LVA.Size = new Size(84, 17);
            toolStripStatusCount_LVA.Text = "Количество: 0";
            // 
            // toolStripStatusSum_LVA
            // 
            toolStripStatusSum_LVA.Name = "toolStripStatusSum_LVA";
            toolStripStatusSum_LVA.Size = new Size(72, 17);
            toolStripStatusSum_LVA.Text = "  |  Сумма: 0";
            // 
            // toolStripStatusAvg_LVA
            // 
            toolStripStatusAvg_LVA.Name = "toolStripStatusAvg_LVA";
            toolStripStatusAvg_LVA.Size = new Size(80, 17);
            toolStripStatusAvg_LVA.Text = "  |  Среднее: 0";
            // 
            // toolStripStatusMin_LVA
            // 
            toolStripStatusMin_LVA.Name = "toolStripStatusMin_LVA";
            toolStripStatusMin_LVA.Size = new Size(59, 17);
            toolStripStatusMin_LVA.Text = "  |  Мин: 0";
            // 
            // toolStripStatusMax_LVA
            // 
            toolStripStatusMax_LVA.Name = "toolStripStatusMax_LVA";
            toolStripStatusMax_LVA.Size = new Size(63, 17);
            toolStripStatusMax_LVA.Text = "  |  Макс: 0";
            // 
            // dataGridViewRoutes_LVA
            // 
            dataGridViewRoutes_LVA.AllowUserToAddRows = false;
            dataGridViewRoutes_LVA.AllowUserToDeleteRows = false;
            dataGridViewRoutes_LVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRoutes_LVA.Dock = DockStyle.Fill;
            dataGridViewRoutes_LVA.Location = new Point(0, 0);
            dataGridViewRoutes_LVA.MultiSelect = false;
            dataGridViewRoutes_LVA.Name = "dataGridViewRoutes_LVA";
            dataGridViewRoutes_LVA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRoutes_LVA.Size = new Size(962, 200);
            dataGridViewRoutes_LVA.TabIndex = 0;
            // 
            // panelFilters_LVA
            // 
            panelFilters_LVA.Controls.Add(labelSearch_LVA);
            panelFilters_LVA.Controls.Add(textBoxSearch_LVA);
            panelFilters_LVA.Controls.Add(labelTypeFilter_LVA);
            panelFilters_LVA.Controls.Add(comboBoxTypeFilter_LVA);
            panelFilters_LVA.Controls.Add(checkBoxFrom_LVA);
            panelFilters_LVA.Controls.Add(dateTimePickerFrom_LVA);
            panelFilters_LVA.Controls.Add(checkBoxTo_LVA);
            panelFilters_LVA.Controls.Add(dateTimePickerTo_LVA);
            panelFilters_LVA.Controls.Add(checkBoxMin_LVA);
            panelFilters_LVA.Controls.Add(numericUpDownMin_LVA);
            panelFilters_LVA.Controls.Add(checkBoxMax_LVA);
            panelFilters_LVA.Controls.Add(numericUpDownMax_LVA);
            panelFilters_LVA.Dock = DockStyle.Top;
            panelFilters_LVA.Location = new Point(0, 169);
            panelFilters_LVA.Name = "panelFilters_LVA";
            panelFilters_LVA.Padding = new Padding(8);
            panelFilters_LVA.Size = new Size(1195, 70);
            panelFilters_LVA.TabIndex = 1;
            // 
            // labelSearch_LVA
            // 
            labelSearch_LVA.AutoSize = true;
            labelSearch_LVA.Location = new Point(12, 12);
            labelSearch_LVA.Name = "labelSearch_LVA";
            labelSearch_LVA.Size = new Size(45, 15);
            labelSearch_LVA.TabIndex = 0;
            labelSearch_LVA.Text = "Поиск:";
            // 
            // textBoxSearch_LVA
            // 
            textBoxSearch_LVA.Location = new Point(65, 8);
            textBoxSearch_LVA.Name = "textBoxSearch_LVA";
            textBoxSearch_LVA.Size = new Size(300, 23);
            textBoxSearch_LVA.TabIndex = 1;
            // 
            // labelTypeFilter_LVA
            // 
            labelTypeFilter_LVA.AutoSize = true;
            labelTypeFilter_LVA.Location = new Point(380, 12);
            labelTypeFilter_LVA.Name = "labelTypeFilter_LVA";
            labelTypeFilter_LVA.Size = new Size(96, 15);
            labelTypeFilter_LVA.TabIndex = 2;
            labelTypeFilter_LVA.Text = "Вид транспорта:";
            // 
            // comboBoxTypeFilter_LVA
            // 
            comboBoxTypeFilter_LVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTypeFilter_LVA.Location = new Point(500, 8);
            comboBoxTypeFilter_LVA.Name = "comboBoxTypeFilter_LVA";
            comboBoxTypeFilter_LVA.Size = new Size(180, 23);
            comboBoxTypeFilter_LVA.TabIndex = 3;
            // 
            // checkBoxFrom_LVA
            // 
            checkBoxFrom_LVA.AutoSize = true;
            checkBoxFrom_LVA.Location = new Point(12, 40);
            checkBoxFrom_LVA.Name = "checkBoxFrom_LVA";
            checkBoxFrom_LVA.Size = new Size(72, 19);
            checkBoxFrom_LVA.TabIndex = 4;
            checkBoxFrom_LVA.Text = "От даты:";
            // 
            // dateTimePickerFrom_LVA
            // 
            dateTimePickerFrom_LVA.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom_LVA.Location = new Point(90, 36);
            dateTimePickerFrom_LVA.Name = "dateTimePickerFrom_LVA";
            dateTimePickerFrom_LVA.Size = new Size(110, 23);
            dateTimePickerFrom_LVA.TabIndex = 5;
            dateTimePickerFrom_LVA.ValueChanged += dateTimePickerFrom_LVA_ValueChanged;
            // 
            // checkBoxTo_LVA
            // 
            checkBoxTo_LVA.AutoSize = true;
            checkBoxTo_LVA.Location = new Point(300, 40);
            checkBoxTo_LVA.Name = "checkBoxTo_LVA";
            checkBoxTo_LVA.Size = new Size(73, 19);
            checkBoxTo_LVA.TabIndex = 6;
            checkBoxTo_LVA.Text = "До даты:";
            // 
            // dateTimePickerTo_LVA
            // 
            dateTimePickerTo_LVA.Format = DateTimePickerFormat.Short;
            dateTimePickerTo_LVA.Location = new Point(379, 38);
            dateTimePickerTo_LVA.Name = "dateTimePickerTo_LVA";
            dateTimePickerTo_LVA.Size = new Size(110, 23);
            dateTimePickerTo_LVA.TabIndex = 7;
            // 
            // checkBoxMin_LVA
            // 
            checkBoxMin_LVA.AutoSize = true;
            checkBoxMin_LVA.Location = new Point(700, 40);
            checkBoxMin_LVA.Name = "checkBoxMin_LVA";
            checkBoxMin_LVA.Size = new Size(88, 19);
            checkBoxMin_LVA.TabIndex = 8;
            checkBoxMin_LVA.Text = "Мин (мин):";
            // 
            // numericUpDownMin_LVA
            // 
            numericUpDownMin_LVA.Location = new Point(794, 38);
            numericUpDownMin_LVA.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownMin_LVA.Name = "numericUpDownMin_LVA";
            numericUpDownMin_LVA.Size = new Size(120, 23);
            numericUpDownMin_LVA.TabIndex = 9;
            // 
            // checkBoxMax_LVA
            // 
            checkBoxMax_LVA.AutoSize = true;
            checkBoxMax_LVA.Location = new Point(921, 39);
            checkBoxMax_LVA.Name = "checkBoxMax_LVA";
            checkBoxMax_LVA.Size = new Size(92, 19);
            checkBoxMax_LVA.TabIndex = 10;
            checkBoxMax_LVA.Text = "Макс (мин):";
            // 
            // numericUpDownMax_LVA
            // 
            numericUpDownMax_LVA.Location = new Point(1019, 38);
            numericUpDownMax_LVA.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownMax_LVA.Name = "numericUpDownMax_LVA";
            numericUpDownMax_LVA.Size = new Size(113, 23);
            numericUpDownMax_LVA.TabIndex = 11;
            // 
            // buttonResetFilters_LVA
            // 
            buttonResetFilters_LVA.Location = new Point(1125, 8);
            buttonResetFilters_LVA.Name = "buttonResetFilters_LVA";
            buttonResetFilters_LVA.Size = new Size(70, 23);
            buttonResetFilters_LVA.TabIndex = 12;
            buttonResetFilters_LVA.Text = "Сброс";
            buttonResetFilters_LVA.Click += buttonResetFilters_LVA_Click;
            // 
            // splitContainerMain_LVA
            // 
            splitContainerMain_LVA.Dock = DockStyle.Fill;
            splitContainerMain_LVA.Location = new Point(0, 239);
            splitContainerMain_LVA.Name = "splitContainerMain_LVA";
            // 
            // splitContainerMain_LVA.Panel1
            // 
            splitContainerMain_LVA.Panel1.Controls.Add(dataGridViewRoutes_LVA);
            // 
            // splitContainerMain_LVA.Panel2
            // 
            splitContainerMain_LVA.Panel2.Controls.Add(panelChart_LVA);
            splitContainerMain_LVA.Size = new Size(1195, 200);
            splitContainerMain_LVA.SplitterDistance = 962;
            splitContainerMain_LVA.TabIndex = 0;
            // 
            // panelChart_LVA
            // 
            panelChart_LVA.BackColor = Color.White;
            panelChart_LVA.Dock = DockStyle.Fill;
            panelChart_LVA.Location = new Point(0, 0);
            panelChart_LVA.Name = "panelChart_LVA";
            panelChart_LVA.Size = new Size(229, 200);
            panelChart_LVA.TabIndex = 0;
            panelChart_LVA.Paint += panelChart_LVA_Paint;
            // 
            // groupBoxAddEdit_LVA
            // 
            groupBoxAddEdit_LVA.Controls.Add(labelType_LVA);
            groupBoxAddEdit_LVA.Controls.Add(textBoxType_LVA);
            groupBoxAddEdit_LVA.Controls.Add(labelNumber_LVA);
            groupBoxAddEdit_LVA.Controls.Add(textBoxNumber_LVA);
            groupBoxAddEdit_LVA.Controls.Add(labelDate_LVA);
            groupBoxAddEdit_LVA.Controls.Add(dateTimePickerEditDate_LVA);
            groupBoxAddEdit_LVA.Controls.Add(labelStart_LVA);
            groupBoxAddEdit_LVA.Controls.Add(textBoxStart_LVA);
            groupBoxAddEdit_LVA.Controls.Add(labelEnd_LVA);
            groupBoxAddEdit_LVA.Controls.Add(textBoxEnd_LVA);
            groupBoxAddEdit_LVA.Controls.Add(labelTime_LVA);
            groupBoxAddEdit_LVA.Controls.Add(numericUpDownTime_LVA);
            groupBoxAddEdit_LVA.Controls.Add(labelNotes_LVA);
            groupBoxAddEdit_LVA.Controls.Add(textBoxNotes_LVA);
            groupBoxAddEdit_LVA.Controls.Add(buttonAdd_LVA);
            groupBoxAddEdit_LVA.Controls.Add(buttonDelete_LVA);
            groupBoxAddEdit_LVA.Dock = DockStyle.Top;
            groupBoxAddEdit_LVA.Location = new Point(0, 49);
            groupBoxAddEdit_LVA.Name = "groupBoxAddEdit_LVA";
            groupBoxAddEdit_LVA.Size = new Size(1195, 120);
            groupBoxAddEdit_LVA.TabIndex = 2;
            groupBoxAddEdit_LVA.TabStop = false;
            groupBoxAddEdit_LVA.Text = "Добавление записи";
            // 
            // labelType_LVA
            // 
            labelType_LVA.AutoSize = true;
            labelType_LVA.Location = new Point(12, 22);
            labelType_LVA.Name = "labelType_LVA";
            labelType_LVA.Size = new Size(30, 15);
            labelType_LVA.TabIndex = 0;
            labelType_LVA.Text = "Вид:";
            // 
            // textBoxType_LVA
            // 
            textBoxType_LVA.Location = new Point(60, 18);
            textBoxType_LVA.Name = "textBoxType_LVA";
            textBoxType_LVA.Size = new Size(120, 23);
            textBoxType_LVA.TabIndex = 1;
            // 
            // labelNumber_LVA
            // 
            labelNumber_LVA.AutoSize = true;
            labelNumber_LVA.Location = new Point(190, 22);
            labelNumber_LVA.Name = "labelNumber_LVA";
            labelNumber_LVA.Size = new Size(63, 15);
            labelNumber_LVA.TabIndex = 2;
            labelNumber_LVA.Text = "Маршрут:";
            // 
            // textBoxNumber_LVA
            // 
            textBoxNumber_LVA.Location = new Point(260, 18);
            textBoxNumber_LVA.Name = "textBoxNumber_LVA";
            textBoxNumber_LVA.Size = new Size(100, 23);
            textBoxNumber_LVA.TabIndex = 3;
            // 
            // labelDate_LVA
            // 
            labelDate_LVA.AutoSize = true;
            labelDate_LVA.Location = new Point(370, 22);
            labelDate_LVA.Name = "labelDate_LVA";
            labelDate_LVA.Size = new Size(35, 15);
            labelDate_LVA.TabIndex = 4;
            labelDate_LVA.Text = "Дата:";
            // 
            // dateTimePickerEditDate_LVA
            // 
            dateTimePickerEditDate_LVA.Format = DateTimePickerFormat.Short;
            dateTimePickerEditDate_LVA.Location = new Point(410, 18);
            dateTimePickerEditDate_LVA.Name = "dateTimePickerEditDate_LVA";
            dateTimePickerEditDate_LVA.Size = new Size(200, 23);
            dateTimePickerEditDate_LVA.TabIndex = 5;
            // 
            // labelStart_LVA
            // 
            labelStart_LVA.AutoSize = true;
            labelStart_LVA.Location = new Point(12, 54);
            labelStart_LVA.Name = "labelStart_LVA";
            labelStart_LVA.Size = new Size(59, 15);
            labelStart_LVA.TabIndex = 6;
            labelStart_LVA.Text = "Нач. ост.:";
            // 
            // textBoxStart_LVA
            // 
            textBoxStart_LVA.Location = new Point(80, 50);
            textBoxStart_LVA.Name = "textBoxStart_LVA";
            textBoxStart_LVA.Size = new Size(180, 23);
            textBoxStart_LVA.TabIndex = 7;
            // 
            // labelEnd_LVA
            // 
            labelEnd_LVA.AutoSize = true;
            labelEnd_LVA.Location = new Point(270, 54);
            labelEnd_LVA.Name = "labelEnd_LVA";
            labelEnd_LVA.Size = new Size(58, 15);
            labelEnd_LVA.TabIndex = 8;
            labelEnd_LVA.Text = "Кон. ост.:";
            // 
            // textBoxEnd_LVA
            // 
            textBoxEnd_LVA.Location = new Point(340, 50);
            textBoxEnd_LVA.Name = "textBoxEnd_LVA";
            textBoxEnd_LVA.Size = new Size(180, 23);
            textBoxEnd_LVA.TabIndex = 9;
            // 
            // labelTime_LVA
            // 
            labelTime_LVA.AutoSize = true;
            labelTime_LVA.Location = new Point(630, 54);
            labelTime_LVA.Name = "labelTime_LVA";
            labelTime_LVA.Size = new Size(79, 15);
            labelTime_LVA.TabIndex = 10;
            labelTime_LVA.Text = "Время (мин):";
            // 
            // numericUpDownTime_LVA
            // 
            numericUpDownTime_LVA.Location = new Point(720, 50);
            numericUpDownTime_LVA.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownTime_LVA.Name = "numericUpDownTime_LVA";
            numericUpDownTime_LVA.Size = new Size(120, 23);
            numericUpDownTime_LVA.TabIndex = 11;
            // 
            // labelNotes_LVA
            // 
            labelNotes_LVA.AutoSize = true;
            labelNotes_LVA.Location = new Point(12, 86);
            labelNotes_LVA.Name = "labelNotes_LVA";
            labelNotes_LVA.Size = new Size(81, 15);
            labelNotes_LVA.TabIndex = 12;
            labelNotes_LVA.Text = "Примечание:";
            // 
            // textBoxNotes_LVA
            // 
            textBoxNotes_LVA.Location = new Point(100, 82);
            textBoxNotes_LVA.Name = "textBoxNotes_LVA";
            textBoxNotes_LVA.Size = new Size(600, 23);
            textBoxNotes_LVA.TabIndex = 13;
            // 
            // buttonAdd_LVA
            // 
            buttonAdd_LVA.Location = new Point(740, 80);
            buttonAdd_LVA.Name = "buttonAdd_LVA";
            buttonAdd_LVA.Size = new Size(75, 23);
            buttonAdd_LVA.TabIndex = 14;
            buttonAdd_LVA.Text = "Добавить";
            buttonAdd_LVA.Click += buttonAdd_LVA_Click;
            // 
            // buttonDelete_LVA
            // 
            buttonDelete_LVA.Location = new Point(830, 80);
            buttonDelete_LVA.Name = "buttonDelete_LVA";
            buttonDelete_LVA.Size = new Size(75, 23);
            buttonDelete_LVA.TabIndex = 15;
            buttonDelete_LVA.Text = "Удалить выбранную";
            buttonDelete_LVA.Click += buttonDelete_LVA_Click;
            // 
            // panelChartTools_LVA
            // 
            panelChartTools_LVA.Dock = DockStyle.Top; // сверху во второй панели сплиттера
            panelChartTools_LVA.Height = 32; // высота панели
            panelChartTools_LVA.Padding = new Padding(4); // отступы
            // 
            // comboBoxChartType_LVA
            // 
            comboBoxChartType_LVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxChartType_LVA.Items.AddRange(new object[] { "Столбики", "Круг", "Линия" });
            comboBoxChartType_LVA.SelectedIndex = 0; // по умолчанию столбики
            comboBoxChartType_LVA.Width = 100;
            comboBoxChartType_LVA.Location = new Point(6, 5);
            comboBoxChartType_LVA.SelectedIndexChanged += comboBoxChartType_LVA_SelectedIndexChanged; // обработчик смены типа
            // 
            // buttonChartColor_LVA
            // 
            buttonChartColor_LVA.Text = "Цвет";
            buttonChartColor_LVA.Location = new Point(112, 4);
            buttonChartColor_LVA.Size = new Size(60, 24);
            buttonChartColor_LVA.Click += buttonChartColor_LVA_Click; // обработчик выбора цвета
            // 
            // buttonChartExport_LVA
            // 
            buttonChartExport_LVA.Text = "PNG";
            buttonChartExport_LVA.Location = new Point(176, 4);
            buttonChartExport_LVA.Size = new Size(60, 24);
            buttonChartExport_LVA.Click += buttonChartExport_LVA_Click; // обработчик экспорта
            // 
            // checkBoxLinkFilter_LVA
            // 
            checkBoxLinkFilter_LVA.Text = "Связать с таблицей";
            checkBoxLinkFilter_LVA.AutoSize = true;
            checkBoxLinkFilter_LVA.Location = new Point(242, 8);
            // 
            // buttonDemoData_LVA
            // 
            buttonDemoData_LVA.Text = "Демо";
            buttonDemoData_LVA.Location = new Point(390, 4);
            buttonDemoData_LVA.Size = new Size(60, 24);
            buttonDemoData_LVA.Click += buttonDemoData_LVA_Click; // обработчик генерации
            // 
            // labelCountAfterFilters_LVA
            // 
            labelCountAfterFilters_LVA.Text = "Записей: 0";
            labelCountAfterFilters_LVA.AutoSize = true;
            labelCountAfterFilters_LVA.Location = new Point(456, 8);
            // 
            // checkBoxHeatmapRows_LVA
            // 
            checkBoxHeatmapRows_LVA.Text = "Тепловая таблица";
            checkBoxHeatmapRows_LVA.AutoSize = true;
            checkBoxHeatmapRows_LVA.Location = new Point(540, 8);
            checkBoxHeatmapRows_LVA.CheckedChanged += checkBoxHeatmapRows_LVA_CheckedChanged; // включение/выключение
            // 
            // panelChartTools_LVA
            // 
            panelChartTools_LVA.Controls.Add(comboBoxChartType_LVA);
            panelChartTools_LVA.Controls.Add(buttonChartColor_LVA);
            panelChartTools_LVA.Controls.Add(buttonChartExport_LVA);
            panelChartTools_LVA.Controls.Add(checkBoxLinkFilter_LVA);
            panelChartTools_LVA.Controls.Add(buttonDemoData_LVA);
            panelChartTools_LVA.Controls.Add(labelCountAfterFilters_LVA);
            panelChartTools_LVA.Controls.Add(checkBoxHeatmapRows_LVA);
            // 
            // splitContainerMain_LVA
            // 
            splitContainerMain_LVA.Panel2.Controls.Add(panelChart_LVA);
            splitContainerMain_LVA.Panel2.Controls.Add(panelChartTools_LVA);
            // 
            // buttonResetFilters_LVA
            // 
            buttonResetFilters_LVA.Location = new Point(1125, 8);
            buttonResetFilters_LVA.Name = "buttonResetFilters_LVA";
            buttonResetFilters_LVA.Size = new Size(70, 23);
            buttonResetFilters_LVA.TabIndex = 12;
            buttonResetFilters_LVA.Text = "Сброс";
            buttonResetFilters_LVA.Click += buttonResetFilters_LVA_Click;
            // 
            // FormMain_LVA
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1195, 461);
            Controls.Add(splitContainerMain_LVA);
            Controls.Add(panelFilters_LVA);
            Controls.Add(groupBoxAddEdit_LVA);
            Controls.Add(toolStripMain_LVA);
            Controls.Add(menuStripMain_LVA);
            Controls.Add(statusStripBottom_LVA);
            KeyPreview = true; // даём форме ловить горячие клавиши
            MainMenuStrip = menuStripMain_LVA;
            MinimumSize = new Size(900, 500);
            Name = "FormMain_LVA";
            Text = "Городской транспорт - Лаврентьев В.А.";
            menuStripMain_LVA.ResumeLayout(false);
            menuStripMain_LVA.PerformLayout();
            toolStripMain_LVA.ResumeLayout(false);
            toolStripMain_LVA.PerformLayout();
            statusStripBottom_LVA.ResumeLayout(false);
            statusStripBottom_LVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_LVA).EndInit();
            panelFilters_LVA.ResumeLayout(false);
            panelFilters_LVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMin_LVA).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMax_LVA).EndInit();
            splitContainerMain_LVA.Panel1.ResumeLayout(false);
            splitContainerMain_LVA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_LVA).EndInit();
            splitContainerMain_LVA.ResumeLayout(false);
            groupBoxAddEdit_LVA.ResumeLayout(false);
            groupBoxAddEdit_LVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTime_LVA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
