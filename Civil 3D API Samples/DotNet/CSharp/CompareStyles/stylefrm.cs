using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace CompareStyles {
    public partial class StyleFrm : Form {
        private ArrayList styleList1;
        private ArrayList styleList2;

        public StyleFrm () {
            InitializeComponent();
        }

        /// <summary>
        /// Get the styles from the currently opened document, and populate
        /// a treeview with the style info.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click ( object sender, EventArgs e ) {
            String docName = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name;
            if ( styleList1 == null ) {
                styleList1 = CompareStyles.GetStyles();
                label1.Text = "Styles for: " + docName;
                populateTreeView(styleList1, treeView1);
            } else {
                styleList2 = CompareStyles.GetStyles();
                label2.Text = "Styles for: " + docName;
                populateTreeView(styleList2, treeView2);
                compare();
            }

        }

        /// <summary>
        /// Take an arraylist of StyleInfo objects, and populate a TreeView with it
        /// </summary>
        /// <param name="al">ArrayList of StyleInfo objects</param>
        /// <param name="tv">Treeview to populate</param>
        private void populateTreeView ( ArrayList al, TreeView tv ) {
            foreach ( StyleInfo si in al ) {
                TreeNode tn;

                // Look for a pre-existing top-level node.  Create a
                // new one if it doesn't exist
                TreeNode[] tn_arr = tv.Nodes.Find(si.parent, false);
                if ( tn_arr.Length > 0 ) {
                    tn = tn_arr[0];
                } else {
                    tn = new TreeNode(si.parent);
                    tn.Name = si.parent;
                    tv.Nodes.Add(tn);
                }

                // Create a TreeNode for the style, and add each style parameter
                // to its Nodes collection
                TreeNode styleNode = new TreeNode();
                styleNode.Name = si.name;
                styleNode.Text = si.name;
                foreach ( KeyValuePair<String, String> param in si.paramValues ) {
                    styleNode.Nodes.Add(param.Key + "=" + param.Value);
                }

                tn.Nodes.Add(styleNode);

            }

            tv.Sort();
        }

        private void compare () {
            // compare the two lists
            compareLists(styleList1, styleList2, treeView1, Color.Red);
            compareLists(styleList2, styleList1, treeView2, Color.Blue);
        }

        /// <summary>
        /// Compare two array lists of styles, and mark unique nodes with a specified color
        /// </summary>
        private void compareLists ( ArrayList l1, ArrayList l2, TreeView tv, Color col ) {
            // Check that we have two style lists
            if ( l1 != null && l2 != null ) {
                // Check for styles in list 1 not in list 2:
                foreach ( StyleInfo si1 in l1 ) {
                    bool match = false;
                    foreach ( StyleInfo si2 in l2 ) {
                        if ( si1.parent == si2.parent && si1.name == si2.name ) {
                            match = true;
                            break;
                        }
                    }

                    // if we don't have a match...
                    if ( !match ) {
                        // make the style the specified color
                        TreeNode[] tn_arr = tv.Nodes.Find(si1.parent, false);
                        tn_arr[0].ForeColor = col;
                        TreeNode[] tn_arr2 = tn_arr[0].Nodes.Find(si1.name, false);
                        tn_arr2[0].ForeColor = col;

                    }
                }
            }
        }
    }
}
