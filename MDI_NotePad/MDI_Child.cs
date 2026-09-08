using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDI_NotePad
{
    public partial class MDI_Child : Form
    {
        public string FilePath = "";
        public MDI_Child()
        {
            InitializeComponent();
        }
    }
}
