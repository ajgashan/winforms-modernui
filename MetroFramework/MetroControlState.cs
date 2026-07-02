/**
 * MetroFramework - Modern UI for WinForms
 * 
 * The MIT License (MIT)
 * Copyright (c) 2011 Sven Walter, http://github.com/viperneo
 * 
 * Permission is hereby granted, free of charge, to any person obtaining a copy of 
 * this software and associated documentation files (the "Software"), to deal in the 
 * Software without restriction, including without limitation the rights to use, copy, 
 * modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, 
 * and to permit persons to whom the Software is furnished to do so, subject to the 
 * following conditions:
 * 
 * The above copyright notice and this permission notice shall be included in 
 * all copies or substantial portions of the Software.
 * 
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, 
 * INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A 
 * PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT 
 * HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF 
 * CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE 
 * OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
 */
using System.Windows.Forms;

namespace MetroFramework
{
    internal class MetroControlState
    {
        public bool IsHovered { get; set; }
        public bool IsPressed { get; set; }
        public bool IsFocused { get; set; }

        public void OnGotFocus(Control ctrl)
        {
            IsFocused = true;
            IsHovered = true;
            ctrl.Invalidate();
        }

        public void OnLostFocus(Control ctrl)
        {
            IsFocused = false;
            IsHovered = false;
            IsPressed = false;
            ctrl.Invalidate();
        }

        public void OnEnter(Control ctrl)
        {
            IsFocused = true;
            IsHovered = true;
            ctrl.Invalidate();
        }

        public void OnLeave(Control ctrl)
        {
            IsFocused = false;
            IsHovered = false;
            IsPressed = false;
            ctrl.Invalidate();
        }

        public void OnKeyDown(Control ctrl, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                IsHovered = true;
                IsPressed = true;
                ctrl.Invalidate();
            }
        }

        public void OnKeyUp(Control ctrl)
        {
            ctrl.Invalidate();
        }

        public void OnMouseEnter(Control ctrl)
        {
            IsHovered = true;
            ctrl.Invalidate();
        }

        public void OnMouseDown(Control ctrl, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                IsPressed = true;
                ctrl.Invalidate();
            }
        }

        public void OnMouseUp(Control ctrl)
        {
            IsPressed = false;
            ctrl.Invalidate();
        }

        public void OnMouseLeave(Control ctrl)
        {
            if (!IsFocused)
            {
                IsHovered = false;
            }
            ctrl.Invalidate();
        }

        public void OnEnabledChanged(Control ctrl)
        {
            ctrl.Invalidate();
        }
    }
}
