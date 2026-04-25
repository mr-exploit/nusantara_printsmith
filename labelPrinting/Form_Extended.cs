using labelPrinting.Extensions;
using labelPrinting.Forms;
using labelPrinting.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace labelPrinting
{

    public partial class Form_Extended : Form
    {
        // ── UI Panels ────────────────────────────────────────────────────────
        private Panel toolbox;
        private Panel properties;
        private StatusStrip statusStrip;
        private PrinterProfile currentPrinterProfile = null;

        // ── Ruler ─────────────────────────────────────────────────────────────
        private RulerControl horizontalRuler;
        private RulerControl verticalRuler;
        private RulerSettings rulerSettings;
        private Panel canvasContainer;
        private Panel scrollPanel;
        private ToolStripComboBox rulerUnitComboBox;
        private ToolStripMenuItem showRulerMenuItem;

        // ── Label / Canvas ────────────────────────────────────────────────────
        private LabelSettings currentLabelSettings = LabelSettings.Default;
        private List<LabelElement> elements = new List<LabelElement>();
        private int labelWidth = 500;
        private int labelHeight = 300;

        // ── Element interaction state ─────────────────────────────────────────
        private LabelElement selectedElement = null;
        private Point dragStartPoint;
        private Point elementStartPos;
        private Size elementStartSize;
        private bool isDragging = false;
        private bool isResizing = false;
        private ResizeHandle activeHandle = ResizeHandle.None;

        // ── Printer ───────────────────────────────────────────────────────────
        private string printerName = "";

        // ── Undo / Redo ───────────────────────────────────────────────────────
        private CommandManager commandManager = new CommandManager();

        // ── Template ──────────────────────────────────────────────────────────
        private TemplateLibrary templateLibrary;

        // ── Zoom ──────────────────────────────────────────────────────────────
        private float zoomLevel = 1.0f;

        // ── File ──────────────────────────────────────────────────────────────
        private string currentFileName = "";

        // ── Cut buffer ────────────────────────────────────────────────────────
        private LabelElement elementToCut = null;

        // tambahan field ini di class Form_Extended
        private List<LabelElement> selectedElements = new List<LabelElement>();
        private Dictionary<LabelElement, Point> dragStartPositions = new Dictionary<LabelElement, Point>();

        private bool isMarqueeSelecting = false;
        private Point marqueeStartPoint;
        private Rectangle marqueeRect = Rectangle.Empty;

        // Custom scrollbar (toolbox style)
        private HScrollBar hScrollBarCanvas;
        private VScrollBar vScrollBarCanvas;

        // Base posisi canvas (origin sebelum di-scroll)
        private Point canvasBaseLocation = Point.Empty;

        // Form Data Sources (Nama Field -> Value)
        private readonly Dictionary<string, string> formDataSources =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        //Field ID per datasource
        private readonly Dictionary<string, int> formDataSourceIds =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private int nextDataSourceId = 1;


        private bool _startupNewLabelShown = false;
        // ─────────────────────────────────────────────────────────────────────
        public Form_Extended()
        {
            InitializeComponent();
            InitializeCustomComponents();  // properties panel + status strip
            MenuStripitemLoad();           // menu events + canvas setup
            MenuToolStripItem();           // toolbar events
            LoadPrinters();
            this.Shown += Form_Extended_Shown;
        }
        private void Form_Extended_Shown(object sender, EventArgs e)
        {
            if (_startupNewLabelShown) return;
            _startupNewLabelShown = true;

            NewLabel();
        }
    }
}