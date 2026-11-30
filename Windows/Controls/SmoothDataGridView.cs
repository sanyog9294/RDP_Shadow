using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace RDPShadow.Controls
{
    /// <summary>
    /// High-performance, flicker-free, double-buffered DataGridView that completely
    /// eliminates the native WinForms bug where clicking an item after scrolling down
    /// causes the list to jump back to the top.
    /// </summary>
    public class SmoothDataGridView : DataGridView
    {
        public SmoothDataGridView()
        {
            // Enable all double buffering styles to eliminate painting flicker
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true
            );
            this.DoubleBuffered = true;

            // Also set protected DoubleBuffered property on DataGridView base via reflection
            try
            {
                typeof(DataGridView).InvokeMember(
                    "DoubleBuffered",
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                    null,
                    this,
                    new object[] { true }
                );
            }
            catch { }
        }

        protected override void OnEnter(EventArgs e)
        {
            // Capture scroll position before focus change
            int scrollRow = -1;
            try { scrollRow = this.FirstDisplayedScrollingRowIndex; } catch { }

            base.OnEnter(e);

            // Restore scroll position so OnEnter never jumps back to the top
            if (scrollRow >= 0 && scrollRow < this.RowCount)
            {
                try { this.FirstDisplayedScrollingRowIndex = scrollRow; } catch { }
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            var hit = this.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0 && hit.RowIndex < this.RowCount)
            {
                int scrollRow = -1;
                try { scrollRow = this.FirstDisplayedScrollingRowIndex; } catch { }

                int col = hit.ColumnIndex >= 0 ? hit.ColumnIndex : 1;
                if (this.Columns.Count > col)
                {
                    try
                    {
                        // Ensure CurrentCell matches the row clicked BEFORE base.OnMouseDown or focus fires
                        this.CurrentCell = this.Rows[hit.RowIndex].Cells[col];
                    }
                    catch { }
                }

                base.OnMouseDown(e);

                // Preserve scroll index across mouse down
                if (scrollRow >= 0 && scrollRow < this.RowCount)
                {
                    try { this.FirstDisplayedScrollingRowIndex = scrollRow; } catch { }
                }
                return;
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            // Keep CurrentCell within visible window after mouse wheel scroll so that
            // subsequent focus changes never attempt to scroll back to an off-screen row 0
            if (this.RowCount > 0)
            {
                int first = -1;
                try { first = this.FirstDisplayedScrollingRowIndex; } catch { }
                if (first >= 0 && first < this.RowCount)
                {
                    if (this.CurrentCell == null || this.CurrentCell.RowIndex < first)
                    {
                        int targetCol = Math.Min(1, Math.Max(0, this.ColumnCount - 1));
                        try
                        {
                            this.CurrentCell = this.Rows[first].Cells[targetCol];
                        }
                        catch { }
                    }
                }
            }
        }
    }
}
