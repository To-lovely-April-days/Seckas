
// Type: Sagian.Controls.Grid.Tests.EventTesting




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Grid.Tests
{
  [TestOwner("CRF")]
  internal class EventTesting : TestSet
  {
    private string LastEventFired = "";
    private string ValidateFailReason = "";
    private bool CancelEvent = false;
    private string CoreEventsFired = "";

    protected internal override void Setup()
    {
      base.Setup();
      this.CoreEventsFired = "";
    }

    public void CellEventTests()
    {
      CellInternals cellInternals = new CellInternals(new GridCore()
      {
        RowCount = 1,
        ColumnCount = 1
      }, 0, 0);
      cellInternals.TextChanged += new CellTextEventHandler(this.cell_TextChanged);
      cellInternals.TextChanging += new CellTextChangingEventHandler(this.cell_TextChanging);
      cellInternals.ValidatorChanged += new CellValidatorChangedEventHandler(this.cell_ValidatorChanged);
      cellInternals.ValidatorChanging += new CellValidatorChangingEventHandler(this.cell_ValidatorChanging);
      cellInternals.ValidateSucceeded += new CellTextEventHandler(this.cell_ValidateSucceeded);
      cellInternals.ValidateFailed += new CellValidateFailedEventHandler(this.cell_ValidateFailed);
      this.CancelEvent = true;
      cellInternals.Text = "foo";
      TestSet.Assert(this.LastEventFired == "TextChanging");
      this.CancelEvent = false;
      cellInternals.Text = "foo";
      TestSet.Assert(this.LastEventFired == "TextChanged");
      this.CancelEvent = true;
      cellInternals.Validator = (CellValidator) new EventTesting.TestingValidator();
      TestSet.Assert(this.LastEventFired == "ValidatorChanging");
      this.CancelEvent = false;
      cellInternals.Validator = (CellValidator) new EventTesting.TestingValidator();
      TestSet.Assert(this.LastEventFired == "ValidatorChanged");
      this.LastEventFired = "";
      ((EventTesting.TestingValidator) cellInternals.Validator).Foo = 5;
      TestSet.Assert(this.LastEventFired == "ValidateSucceeded");
      cellInternals.Validator = (CellValidator) new IntegerCellValidator(0, 100);
      cellInternals.Text = "10";
      TestSet.Assert(this.ValidateFailReason == "");
      cellInternals.Text = "aaa";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be an integer");
      TestSet.Assert(cellInternals.Text == "10");
      cellInternals.Text = "1000";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be between 0 and 100");
      TestSet.Assert(cellInternals.Text == "10");
      cellInternals.Text = "-10";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be between 0 and 100");
      TestSet.Assert(cellInternals.Text == "10");
      cellInternals.Text = "0";
      TestSet.Assert(this.ValidateFailReason == "");
      TestSet.Assert(cellInternals.Text == "0");
      cellInternals.Text = "100";
      TestSet.Assert(this.ValidateFailReason == "");
      TestSet.Assert(cellInternals.Text == "100");
      cellInternals.Validator = (CellValidator) new DoubleCellValidator(1.0, 2.0);
      cellInternals.Text = "1.5";
      TestSet.Assert(this.ValidateFailReason == "");
      cellInternals.Text = "aaa";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be a number");
      TestSet.Assert(cellInternals.Text == "1.5");
      cellInternals.Text = "2.1";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be between 1 and 2");
      TestSet.Assert(cellInternals.Text == "1.5");
      cellInternals.Text = "-10";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be between 1 and 2");
      TestSet.Assert(cellInternals.Text == "1.5");
      cellInternals.Text = "1";
      TestSet.Assert(this.ValidateFailReason == "");
      TestSet.Assert(cellInternals.Text == "1");
      cellInternals.Text = "2";
      TestSet.Assert(this.ValidateFailReason == "");
      TestSet.Assert(cellInternals.Text == "2");
      cellInternals.Text = "NaN";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be a number");
      cellInternals.Text = "Infinity";
      TestSet.Assert(this.ValidateFailReason == "The cell value must be a number");
    }

    private void cell_TextChanged(object sender, CellTextEventArgs e) => this.LastEventFired = "TextChanged";

    private void cell_TextChanging(object sender, CellTextChangingEventArgs e)
    {
      this.LastEventFired = "TextChanging";
      e.Cancel = this.CancelEvent;
    }

    private void cell_ValidatorChanged(object sender, CellValidatorChangedEventArgs e)
    {
      TestSet.Assert(e.NewValidator != DefaultCellValidator.Value);
      this.LastEventFired = "ValidatorChanged";
    }

    private void cell_ValidatorChanging(object sender, CellValidatorChangingEventArgs e)
    {
      TestSet.Assert(e.NewValidator != DefaultCellValidator.Value);
      this.LastEventFired = "ValidatorChanging";
      e.Cancel = this.CancelEvent;
    }

    private void cell_ValidateSucceeded(object sender, CellTextEventArgs e)
    {
      this.ValidateFailReason = "";
      this.LastEventFired = "ValidateSucceeded";
    }

    private void cell_ValidateFailed(object sender, CellValidateFailedEventArgs e)
    {
      this.ValidateFailReason = e.Error;
      this.LastEventFired = "ValidateFailed";
    }

    protected GridCore CreateCoreAndHookEvents()
    {
      GridCore coreAndHookEvents = new GridCore();
      coreAndHookEvents.RowCount = 5;
      coreAndHookEvents.ColumnCount = 5;
      coreAndHookEvents.HasRowHeader = true;
      coreAndHookEvents.HasColumnHeader = true;
      coreAndHookEvents.ActiveCellChanged += new CellEventHandler(this.core_ActiveCellChanged);
      coreAndHookEvents.ActiveCellChanging += new CancelCellEventHandler(this.core_ActiveCellChanging);
      coreAndHookEvents.BeforeActiveCellChanged += new CellEventHandler(this.core_BeforeActiveCellChanged);
      coreAndHookEvents.ColumnInserted += new GridIndexEventHandler(this.core_ColumnInserted);
      coreAndHookEvents.ColumnRemoved += new GridIndexEventHandler(this.core_ColumnRemoved);
      coreAndHookEvents.ColumnSelectionChanged += new GridIndexEventHandler(this.core_ColumnSelectionChanged);
      coreAndHookEvents.ColumnSelectionChanging += new GridIndexCancelEventHandler(this.core_ColumnSelectionChanging);
      coreAndHookEvents.ColumnVisibleChanged += new GridIndexEventHandler(this.core_ColumnVisibleChanged);
      coreAndHookEvents.ColumnWidthChanged += new ColumnWidthChangedEventHandler(this.core_ColumnWidthChanged);
      coreAndHookEvents.ColumnWidthChanging += new ColumnWidthChangingEventHandler(this.core_ColumnWidthChanging);
      coreAndHookEvents.HeaderStyleChanged += new EventHandler(this.core_HeaderStyleChanged);
      coreAndHookEvents.RowHeightChanged += new RowHeightChangedEventHandler(this.core_RowHeightChanged);
      coreAndHookEvents.RowHeightChanging += new RowHeightChangingEventHandler(this.core_RowHeightChanging);
      coreAndHookEvents.RowInserted += new GridIndexEventHandler(this.core_RowInserted);
      coreAndHookEvents.RowRemoved += new GridIndexEventHandler(this.core_RowRemoved);
      coreAndHookEvents.RowSelectionChanged += new GridIndexEventHandler(this.core_RowSelectionChanged);
      coreAndHookEvents.RowSelectionChanging += new GridIndexCancelEventHandler(this.core_RowSelectionChanging);
      coreAndHookEvents.RowVisibleChanged += new GridIndexEventHandler(this.core_RowVisibleChanged);
      coreAndHookEvents.SelectionStyleChanged += new EventHandler(this.core_SelectionStyleChanged);
      coreAndHookEvents.WholeGridSelectedChanged += new EventHandler(this.core_WholeGridSelectedChanged);
      return coreAndHookEvents;
    }

    protected void UnhookCoreEvents(GridCore core)
    {
      core.ActiveCellChanged -= new CellEventHandler(this.core_ActiveCellChanged);
      core.ActiveCellChanging -= new CancelCellEventHandler(this.core_ActiveCellChanging);
      core.BeforeActiveCellChanged -= new CellEventHandler(this.core_BeforeActiveCellChanged);
      core.ColumnInserted -= new GridIndexEventHandler(this.core_ColumnInserted);
      core.ColumnRemoved -= new GridIndexEventHandler(this.core_ColumnRemoved);
      core.ColumnSelectionChanged -= new GridIndexEventHandler(this.core_ColumnSelectionChanged);
      core.ColumnSelectionChanging -= new GridIndexCancelEventHandler(this.core_ColumnSelectionChanging);
      core.ColumnVisibleChanged -= new GridIndexEventHandler(this.core_ColumnVisibleChanged);
      core.ColumnWidthChanged -= new ColumnWidthChangedEventHandler(this.core_ColumnWidthChanged);
      core.ColumnWidthChanging -= new ColumnWidthChangingEventHandler(this.core_ColumnWidthChanging);
      core.HeaderStyleChanged -= new EventHandler(this.core_HeaderStyleChanged);
      core.RowHeightChanged -= new RowHeightChangedEventHandler(this.core_RowHeightChanged);
      core.RowHeightChanging -= new RowHeightChangingEventHandler(this.core_RowHeightChanging);
      core.RowInserted -= new GridIndexEventHandler(this.core_RowInserted);
      core.RowRemoved -= new GridIndexEventHandler(this.core_RowRemoved);
      core.RowSelectionChanged -= new GridIndexEventHandler(this.core_RowSelectionChanged);
      core.RowSelectionChanging -= new GridIndexCancelEventHandler(this.core_RowSelectionChanging);
      core.RowVisibleChanged -= new GridIndexEventHandler(this.core_RowVisibleChanged);
      core.SelectionStyleChanged -= new EventHandler(this.core_SelectionStyleChanged);
      core.WholeGridSelectedChanged -= new EventHandler(this.core_WholeGridSelectedChanged);
    }

    public void TestCoreActiveCellChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.ActiveCell = coreAndHookEvents.Cells[2, 2];
        TestSet.Assert(this.CoreEventsFired == "ActiveCellChanging;BeforeActiveCellChanged;ActiveCellChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.ActiveCell = coreAndHookEvents.Cells[2, 2];
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_ActiveCellChanged(object sender, CellEventArgs e) => this.CoreEventsFired += "ActiveCellChanged;";

    private void core_ActiveCellChanging(object sender, CancelCellEventArgs e) => this.CoreEventsFired += "ActiveCellChanging;";

    private void core_BeforeActiveCellChanged(object sender, CellEventArgs e) => this.CoreEventsFired += "BeforeActiveCellChanged;";

    public void TestCoreColumnInserted() => this.UnhookCoreEvents(this.CreateCoreAndHookEvents());

    public void TestCoreColumnRemoved()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.RemoveColumn(3);
        TestSet.Assert(this.CoreEventsFired == "ColumnRemoved;");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_ColumnInserted(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "ColumnInserted;";

    private void core_ColumnRemoved(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "ColumnRemoved;";

    public void TestCoreColumnSelectionChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.Columns[3].Selected = true;
        TestSet.Assert(this.CoreEventsFired == "ColumnSelectionChanging;ColumnSelectionChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.Columns[3].Selected = true;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_ColumnSelectionChanged(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "ColumnSelectionChanged;";

    private void core_ColumnSelectionChanging(object sender, GridIndexCancelEventArgs e) => this.CoreEventsFired += "ColumnSelectionChanging;";

    public void TestCoreColumnVisibleChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.Columns[2].Visible = false;
        TestSet.Assert(this.CoreEventsFired == "ColumnVisibleChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.Columns[2].Visible = false;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_ColumnVisibleChanged(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "ColumnVisibleChanged;";

    public void TestCoreColumnWidthChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.Columns[2].Width = 123;
        TestSet.Assert(this.CoreEventsFired == "ColumnWidthChanging;ColumnWidthChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.Columns[2].Width = 123;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_ColumnWidthChanged(object sender, ColumnWidthChangedEventArgs e) => this.CoreEventsFired += "ColumnWidthChanged;";

    private void core_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e) => this.CoreEventsFired += "ColumnWidthChanging;";

    public void TestCoreHeaderStyleChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.HasRowHeader = false;
        TestSet.Assert(this.CoreEventsFired == "HeaderStyleChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.HasColumnHeader = false;
        TestSet.Assert(this.CoreEventsFired == "HeaderStyleChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.HasRowHeader = false;
        coreAndHookEvents.HasColumnHeader = false;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_HeaderStyleChanged(object sender, EventArgs e) => this.CoreEventsFired += "HeaderStyleChanged;";

    public void TestCoreRowHeightChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.Rows[1].Height = 123;
        TestSet.Assert(this.CoreEventsFired == "RowHeightChanging;RowHeightChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.Rows[1].Height = 123;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_RowHeightChanged(object sender, RowHeightChangedEventArgs e) => this.CoreEventsFired += "RowHeightChanged;";

    private void core_RowHeightChanging(object sender, RowHeightChangingEventArgs e) => this.CoreEventsFired += "RowHeightChanging;";

    public void TestCoreRowInserted() => this.UnhookCoreEvents(this.CreateCoreAndHookEvents());

    public void TestCoreRowRemoved()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.RemoveRow(2);
        TestSet.Assert(this.CoreEventsFired == "RowRemoved;");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_RowInserted(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "RowInserted;";

    private void core_RowRemoved(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "RowRemoved;";

    public void TestCoreRowSelectionChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.Rows[3].Selected = true;
        TestSet.Assert(this.CoreEventsFired == "RowSelectionChanging;RowSelectionChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.Rows[3].Selected = true;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_RowSelectionChanged(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "RowSelectionChanged;";

    private void core_RowSelectionChanging(object sender, GridIndexCancelEventArgs e) => this.CoreEventsFired += "RowSelectionChanging;";

    public void TestCoreRowVisibleChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.Rows[2].Visible = false;
        TestSet.Assert(this.CoreEventsFired == "RowVisibleChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.Rows[2].Visible = false;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_RowVisibleChanged(object sender, GridIndexEventArgs e) => this.CoreEventsFired += "RowVisibleChanged;";

    public void TestCoreSelectionStyleChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.SelectionStyle = SelectionStyle.None;
        TestSet.Assert(this.CoreEventsFired == "SelectionStyleChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.SelectionStyle = SelectionStyle.None;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_SelectionStyleChanged(object sender, EventArgs e) => this.CoreEventsFired += "SelectionStyleChanged;";

    public void TestCoreWholeGridSelectedChanged()
    {
      GridCore coreAndHookEvents = this.CreateCoreAndHookEvents();
      try
      {
        coreAndHookEvents.WholeGridSelected = true;
        TestSet.Assert(this.CoreEventsFired == "WholeGridSelectionChanged;");
        this.CoreEventsFired = "";
        coreAndHookEvents.WholeGridSelected = true;
        TestSet.Assert(this.CoreEventsFired == "");
      }
      finally
      {
        this.UnhookCoreEvents(coreAndHookEvents);
      }
    }

    private void core_WholeGridSelectedChanged(object sender, EventArgs e) => this.CoreEventsFired += "WholeGridSelectionChanged;";

    private class TestingValidator : DefaultCellValidator
    {
      private int _Foo = 0;

      public int Foo
      {
        get => this._Foo;
        set
        {
          this._Foo = value;
          this.OnChanged(EventArgs.Empty);
        }
      }
    }
  }
}
