namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.AdvTree.Display;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Text;

    internal class NodeOperations
    {
        internal static bool keyValidated;
        internal static int keyValidated2;

        internal static bool CheckLicenseKey(string key)
        {
            string[] strArray = key.Split(new char[] { '-' });
            int num = 0;
            for (int i = strArray.Length - 1; i >= 0; i--)
            {
                if (strArray[i] == "CD8F")
                {
                    num += 12;
                }
                else if (strArray[i] == "CAB39962FC1F")
                {
                    num += 2;
                }
                else if (strArray[i] == "A9E9")
                {
                    num += 3;
                }
                else if (strArray[i] == "4911")
                {
                    num += 7;
                }
                else if (strArray[i] == "F962CEC7")
                {
                    num += 13;
                }
            }
            keyValidated2 = num + 0x4d;
            return (num != 0x17);
        }

        public static unsafe void EnsureVisible(Cell cell)
        {
            Node parent = cell.Parent;
            if (parent != null)
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = parent.TreeControl;
                if (treeControl != null)
                {
                    EnsureVisible(parent, false);
                    Rectangle r = NodeDisplay.GetCellRectangle(eCellRectanglePart.CellBounds, cell, treeControl.NodeDisplay.Offset);
                    if ((treeControl != null) && treeControl.AutoScroll)
                    {
                        if (treeControl.Zoom != 1f)
                        {
                            r = treeControl.GetScreenRectangle(r);
                        }
                        Rectangle innerRectangle = treeControl.GetInnerRectangle();
                        if (treeControl.VScrollBar != null)
                        {
                            Rectangle* rectanglePtr1 = &innerRectangle;
                            rectanglePtr1.Width -= treeControl.VScrollBar.Width;
                        }
                        if (treeControl.HScrollBar != null)
                        {
                            Rectangle* rectanglePtr2 = &innerRectangle;
                            rectanglePtr2.Height -= treeControl.HScrollBar.Height;
                        }
                        if (!innerRectangle.Contains(r))
                        {
                            Point offset = treeControl.NodeDisplay.Offset;
                            offset.Y = treeControl.AutoScrollPosition.Y;
                            if (r.X < innerRectangle.X)
                            {
                                Point* pointPtr1 = &offset;
                                pointPtr1.X -= r.X;
                            }
                            else if (r.X > innerRectangle.Right)
                            {
                                Point* pointPtr2 = &offset;
                                pointPtr2.X += r.Right - innerRectangle.Right;
                            }
                            if (!treeControl.IsLayoutPending)
                            {
                                treeControl.AutoScrollPosition = offset;
                            }
                        }
                    }
                }
            }
        }

        public static unsafe void EnsureVisible(Node reference, bool scrollHorizontally)
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = reference.TreeControl;
            if ((treeControl != null) && !treeControl.IsUpdateSuspended)
            {
                treeControl.SuspendPaint = true;
                try
                {
                    Node parent = reference;
                    bool flag = false;
                    while (true)
                    {
                        if (parent.Parent == null)
                        {
                            if (flag || treeControl.IsLayoutPending)
                            {
                                treeControl.RecalcLayoutInternal();
                            }
                            Point offset = treeControl.NodeDisplay.Offset;
                            if ((offset.IsEmpty && treeControl.AutoScroll) && !treeControl.AutoScrollPosition.IsEmpty)
                            {
                                offset = treeControl.GetAutoScrollPositionOffset();
                            }
                            Rectangle r = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, reference, offset);
                            if ((treeControl != null) && treeControl.AutoScroll)
                            {
                                if (treeControl.Zoom != 1f)
                                {
                                    r = treeControl.GetScreenRectangle(r);
                                }
                                Rectangle innerRectangle = treeControl.GetInnerRectangle();
                                if (treeControl.VScrollBar != null)
                                {
                                    Rectangle* rectanglePtr1 = &innerRectangle;
                                    rectanglePtr1.Width -= treeControl.VScrollBar.Width;
                                }
                                if (treeControl.HScrollBar != null)
                                {
                                    Rectangle* rectanglePtr2 = &innerRectangle;
                                    rectanglePtr2.Height -= treeControl.HScrollBar.Height;
                                }
                                int columnHeaderHeight = treeControl.ColumnHeaderHeight;
                                Rectangle* rectanglePtr3 = &innerRectangle;
                                rectanglePtr3.Y += columnHeaderHeight;
                                Rectangle* rectanglePtr4 = &innerRectangle;
                                rectanglePtr4.Height -= columnHeaderHeight;
                                if (!innerRectangle.Contains(r))
                                {
                                    Point autoScrollPosition = treeControl.AutoScrollPosition;
                                    if (scrollHorizontally)
                                    {
                                        if (r.X < innerRectangle.X)
                                        {
                                            Point* pointPtr1 = &autoScrollPosition;
                                            pointPtr1.X -= r.X;
                                        }
                                        if (autoScrollPosition.X > 0)
                                        {
                                            autoScrollPosition.X = -autoScrollPosition.X;
                                        }
                                        if (((autoScrollPosition.X > -10) && (autoScrollPosition.X < 0)) || ((autoScrollPosition.X < 11) && (autoScrollPosition.X > 0)))
                                        {
                                            autoScrollPosition.X = 0;
                                        }
                                    }
                                    if (r.Height > (innerRectangle.Height * 0.8))
                                    {
                                        autoScrollPosition.Y = -Math.Max(0, r.Y - 4);
                                    }
                                    else if (r.Bottom > innerRectangle.Bottom)
                                    {
                                        Point* pointPtr2 = &autoScrollPosition;
                                        pointPtr2.Y -= (r.Bottom - innerRectangle.Bottom) + r.Height;
                                    }
                                    else if (r.Y < innerRectangle.Y)
                                    {
                                        Point* pointPtr3 = &autoScrollPosition;
                                        pointPtr3.Y -= r.Y - columnHeaderHeight;
                                    }
                                    if (((autoScrollPosition.Y > -10) && (autoScrollPosition.Y < 0)) || ((autoScrollPosition.Y < 11) && (autoScrollPosition.Y > 0)))
                                    {
                                        autoScrollPosition.Y = 0;
                                    }
                                    if (!treeControl.IsLayoutPending)
                                    {
                                        treeControl.AutoScrollPosition = autoScrollPosition;
                                    }
                                }
                            }
                            break;
                        }
                        if (!parent.Parent.Expanded)
                        {
                            parent.Parent.Expand();
                            flag = true;
                        }
                        parent = parent.Parent;
                    }
                }
                finally
                {
                    if (treeControl != null)
                    {
                        treeControl.SuspendPaint = false;
                    }
                }
            }
        }

        public static Node FindNodeByBindingIndex(FastReport.DevComponents.AdvTree.AdvTree advTree, int bindingIndex) => 
            FindNodeByBindingIndex(advTree.Nodes, bindingIndex);

        public static Node FindNodeByBindingIndex(NodeCollection col, int bindingIndex)
        {
            Node node3;
            using (IEnumerator enumerator = col.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Node current = (Node) enumerator.Current;
                        if (current.BindingIndex == bindingIndex)
                        {
                            node3 = current;
                        }
                        else
                        {
                            if (!current.HasChildNodes)
                            {
                                continue;
                            }
                            Node node2 = FindNodeByBindingIndex(current.Nodes, bindingIndex);
                            if (node2 == null)
                            {
                                continue;
                            }
                            node3 = node2;
                        }
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return node3;
        }

        internal static Node FindNodeByCellText(FastReport.DevComponents.AdvTree.AdvTree advTree, string text, Node startFromNode, bool ignoreCase)
        {
            if (!string.IsNullOrEmpty(text))
            {
                startFromNode = (startFromNode == null) ? GetFirstVisibleNode(advTree) : GetAnyNextNode(startFromNode);
                if (startFromNode == null)
                {
                    return null;
                }
                string[] s = text.Split(new char[] { ',' });
                for (int i = 0; i < s.Length; i++)
                {
                    s[i] = s[i].Trim();
                }
                Node anyNextNode = startFromNode;
                StringComparison comp = ignoreCase ? StringComparison.CurrentCultureIgnoreCase : StringComparison.CurrentCulture;
                while (anyNextNode != null)
                {
                    if (MatchedCell(anyNextNode, s, comp))
                    {
                        return anyNextNode;
                    }
                    anyNextNode = GetAnyNextNode(anyNextNode);
                }
            }
            return null;
        }

        public static Node FindNodeByDataKey(FastReport.DevComponents.AdvTree.AdvTree advTree, object key) => 
            FindNodeByDataKey(advTree.Nodes, key);

        public static Node FindNodeByDataKey(NodeCollection col, object key)
        {
            Node node3;
            using (IEnumerator enumerator = col.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Node current = (Node) enumerator.Current;
                        if (Equals(current.DataKey, key))
                        {
                            node3 = current;
                        }
                        else
                        {
                            if (!current.HasChildNodes)
                            {
                                continue;
                            }
                            Node node2 = FindNodeByDataKey(current.Nodes, key);
                            if (node2 == null)
                            {
                                continue;
                            }
                            node3 = node2;
                        }
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return node3;
        }

        public static Node FindNodeByName(FastReport.DevComponents.AdvTree.AdvTree advTree, string name) => 
            FindNodeByName(advTree.Nodes, name);

        public static Node FindNodeByName(NodeCollection col, string name)
        {
            Node node3;
            using (IEnumerator enumerator = col.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Node current = (Node) enumerator.Current;
                        if (current.Name == name)
                        {
                            node3 = current;
                        }
                        else
                        {
                            if (!current.HasChildNodes)
                            {
                                continue;
                            }
                            Node node2 = FindNodeByName(current.Nodes, name);
                            if (node2 == null)
                            {
                                continue;
                            }
                            node3 = node2;
                        }
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return node3;
        }

        internal static Node FindNodeByText(FastReport.DevComponents.AdvTree.AdvTree advTree, string text, Node startFromNode, bool ignoreCase)
        {
            startFromNode = (startFromNode != null) ? GetAnyNextNode(startFromNode) : GetFirstVisibleNode(advTree);
            if (startFromNode != null)
            {
                Node anyNextNode = startFromNode;
                StringComparison comparisonType = ignoreCase ? StringComparison.CurrentCultureIgnoreCase : StringComparison.CurrentCulture;
                while (anyNextNode != null)
                {
                    if (anyNextNode.Text.StartsWith(text, comparisonType))
                    {
                        return anyNextNode;
                    }
                    anyNextNode = GetAnyNextNode(anyNextNode);
                }
            }
            return null;
        }

        public static void FindNodesByName(NodeCollection col, string name, bool searchAllChildren, ArrayList listToPopulate)
        {
            foreach (Node node in col)
            {
                if (node.Name == name)
                {
                    listToPopulate.Add(node);
                }
                if (searchAllChildren && node.HasChildNodes)
                {
                    FindNodesByName(node.Nodes, name, true, listToPopulate);
                }
            }
        }

        public static Node GetAnyNextNode(Node node)
        {
            Node nextNode = null;
            if (node.Nodes.Count > 0)
            {
                return node.Nodes[0];
            }
            nextNode = GetNextNode(node);
            if (nextNode == null)
            {
                while ((nextNode == null) && (node != null))
                {
                    node = node.Parent;
                    nextNode = GetNextNode(node);
                }
            }
            return nextNode;
        }

        public static Node GetAnyPreviousNode(Node node)
        {
            Node previousNode = null;
            Node node3 = node;
            if (node3.Parent != null)
            {
                if (node3.Parent.Nodes.IndexOf(node3) <= 0)
                {
                    return node3.Parent;
                }
                previousNode = GetPreviousNode(node3);
            }
            else
            {
                if (node3.TreeControl == null)
                {
                    return null;
                }
                previousNode = GetPreviousNode(node3);
            }
            if (previousNode == null)
            {
                return null;
            }
            while (previousNode.Nodes.Count > 0)
            {
                previousNode = previousNode.Nodes[previousNode.Nodes.Count - 1];
            }
            return previousNode;
        }

        public static bool GetAnyVisibleNodes(Node node)
        {
            bool flag;
            if (!node.HasChildNodes)
            {
                return false;
            }
            using (IEnumerator enumerator = node.Nodes.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Node current = (Node) enumerator.Current;
                        if (!current.Visible)
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        internal static ColumnHeader GetCellColumnHeader(FastReport.DevComponents.AdvTree.AdvTree tree, Cell cell)
        {
            int index = -1;
            if (cell.Parent != null)
            {
                index = cell.Parent.Cells.IndexOf(cell);
            }
            return (((cell.Parent == null) || ((cell.Parent.Parent == null) || ((cell.Parent.Parent.NodesColumns.Count <= 0) || (index >= cell.Parent.Parent.NodesColumns.Count)))) ? (((tree == null) || ((tree.Columns.Count <= 0) || (index >= tree.Columns.Count))) ? null : tree.Columns[index]) : cell.Parent.Parent.NodesColumns[index]);
        }

        public static unsafe Node GetFirstDisplayedNode(FastReport.DevComponents.AdvTree.AdvTree tree)
        {
            Rectangle innerRectangle = tree.GetInnerRectangle();
            Rectangle* rectanglePtr1 = &innerRectangle;
            rectanglePtr1.Y += tree.ColumnHeaderHeight;
            Rectangle* rectanglePtr2 = &innerRectangle;
            rectanglePtr2.Height -= tree.ColumnHeaderHeight;
            Node selectedNode = tree.SelectedNode;
            selectedNode ??= GetFirstVisibleNode(tree);
            Point empty = Point.Empty;
            if (tree.AutoScroll)
            {
                empty = tree.GetAutoScrollPositionOffset();
            }
            Node node2 = null;
            if (innerRectangle.IntersectsWith(selectedNode.Bounds))
            {
                node2 = selectedNode;
            }
            while (true)
            {
                if (selectedNode != null)
                {
                    selectedNode = GetPreviousVisibleNode(selectedNode);
                    if ((selectedNode == null) || !selectedNode.Selectable)
                    {
                        continue;
                    }
                    Rectangle rect = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeContentBounds, selectedNode, empty);
                    if (innerRectangle.IntersectsWith(rect))
                    {
                        node2 = selectedNode;
                        continue;
                    }
                    if (rect.Y >= innerRectangle.Y)
                    {
                        continue;
                    }
                }
                return node2;
            }
        }

        public static Node GetFirstVisibleChildNode(Node parent)
        {
            Node node2;
            using (IEnumerator enumerator = parent.Nodes.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Node current = (Node) enumerator.Current;
                        if (!current.Visible)
                        {
                            continue;
                        }
                        node2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return node2;
        }

        public static Node GetFirstVisibleNode(FastReport.DevComponents.AdvTree.AdvTree tree)
        {
            if (tree.Nodes.Count == 0)
            {
                return null;
            }
            Node node = (tree.DisplayRootNode == null) ? tree.Nodes[0] : tree.DisplayRootNode;
            return (!node.Visible ? GetNextVisibleNode(node) : node);
        }

        public static string GetFullPath(Node node, string pathSeparator)
        {
            if (node == null)
            {
                throw new ArgumentNullException("node");
            }
            StringBuilder builder = new StringBuilder(node.Text);
            node = node.Parent;
            while (node != null)
            {
                builder.Insert(0, node.Text + pathSeparator);
                node = node.Parent;
            }
            return builder.ToString();
        }

        public static bool GetIsNodeDisplayed(Node node)
        {
            if (!node.Visible || !GetIsNodeVisible(node))
            {
                return false;
            }
            FastReport.DevComponents.AdvTree.AdvTree treeControl = node.TreeControl;
            return ((treeControl != null) && treeControl.ClientRectangle.IntersectsWith(NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, node, treeControl.NodeDisplay.Offset)));
        }

        public static bool GetIsNodeVisible(Node node)
        {
            if (!node.Visible)
            {
                return false;
            }
            Node parent = node;
            while (parent.Parent != null)
            {
                parent = parent.Parent;
                if (!parent.Expanded || !parent.Visible)
                {
                    return false;
                }
            }
            return true;
        }

        public static Node GetLastDisplayedNode(FastReport.DevComponents.AdvTree.AdvTree tree)
        {
            Rectangle clientArea = tree.NodeLayout.ClientArea;
            Node selectedNode = tree.SelectedNode;
            selectedNode ??= GetFirstVisibleNode(tree);
            Point empty = Point.Empty;
            if (tree.AutoScroll)
            {
                empty = tree.GetAutoScrollPositionOffset();
            }
            Node node2 = null;
            if (clientArea.IntersectsWith(selectedNode.Bounds))
            {
                node2 = selectedNode;
            }
            while (true)
            {
                if (selectedNode != null)
                {
                    selectedNode = GetNextVisibleNode(selectedNode);
                    if ((selectedNode == null) || !selectedNode.Selectable)
                    {
                        continue;
                    }
                    Rectangle rect = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeContentBounds, selectedNode, empty);
                    if (rect.Bottom <= clientArea.Bottom)
                    {
                        if (!clientArea.IntersectsWith(rect))
                        {
                            continue;
                        }
                        node2 = selectedNode;
                        continue;
                    }
                }
                return node2;
            }
        }

        public static Node GetLastNode(Node node) => 
            (node.Nodes.Count <= 0) ? null : node.Nodes[node.Nodes.Count - 1];

        public static Node GetLastVisibleChildNode(Node parent)
        {
            NodeCollection nodes = parent.Nodes;
            for (int i = nodes.Count - 1; i >= 0; i--)
            {
                Node node = nodes[i];
                if (node.Visible)
                {
                    return node;
                }
            }
            return null;
        }

        public static Node GetLastVisibleNode(FastReport.DevComponents.AdvTree.AdvTree tree)
        {
            if (tree.Nodes.Count == 0)
            {
                return null;
            }
            Node node = (tree.DisplayRootNode == null) ? tree.Nodes[tree.Nodes.Count - 1] : tree.DisplayRootNode;
            if (!node.Visible)
            {
                return GetPreviousVisibleNode(node);
            }
            if ((node.Nodes.Count > 0) && node.Expanded)
            {
                Node lastVisibleChildNode = GetLastVisibleChildNode(node);
                if (lastVisibleChildNode != null)
                {
                    while ((lastVisibleChildNode.Nodes.Count > 0) && lastVisibleChildNode.Expanded)
                    {
                        Node node3 = GetLastVisibleChildNode(lastVisibleChildNode);
                        if (node3 == null)
                        {
                            return lastVisibleChildNode;
                        }
                        lastVisibleChildNode = node3;
                    }
                    return lastVisibleChildNode;
                }
            }
            return node;
        }

        public static Node GetLastVisibleTopLevelNode(FastReport.DevComponents.AdvTree.AdvTree tree)
        {
            if (tree.Nodes.Count != 0)
            {
                NodeCollection nodes = tree.Nodes;
                if (tree.DisplayRootNode != null)
                {
                    nodes = tree.DisplayRootNode.Nodes;
                }
                for (int i = nodes.Count - 1; i >= 0; i--)
                {
                    if (nodes[i].Visible)
                    {
                        return nodes[i];
                    }
                }
            }
            return null;
        }

        public static Node GetNextNode(Node node)
        {
            if (node != null)
            {
                NodeCollection nodes = null;
                if (node.Parent != null)
                {
                    nodes = node.Parent.Nodes;
                }
                else if (node.internalTreeControl != null)
                {
                    nodes = node.internalTreeControl.Nodes;
                }
                if (nodes != null)
                {
                    int index = nodes.IndexOf(node);
                    if (index < (nodes.Count - 1))
                    {
                        return nodes[index + 1];
                    }
                }
            }
            return null;
        }

        public static Cell GetNextVisibleCell(Node node, int startIndex) => 
            GetVisibleCell(node, startIndex, 1);

        public static Node GetNextVisibleNode(Node node)
        {
            Node anyNextNode = null;
            Node parent = node.Parent;
            Node nextNode = null;
            while (true)
            {
                if (parent != null)
                {
                    if (!parent.Expanded)
                    {
                        nextNode = parent;
                    }
                    parent = parent.Parent;
                    continue;
                }
                if (nextNode != null)
                {
                    if (nextNode.Parent != null)
                    {
                        nextNode = nextNode.Parent;
                    }
                    while (nextNode != null)
                    {
                        nextNode = GetNextNode(nextNode);
                        if ((nextNode != null) && nextNode.Visible)
                        {
                            return nextNode;
                        }
                    }
                }
                if (node.Expanded && (node.Nodes.Count > 0))
                {
                    using (IEnumerator enumerator = node.Nodes.GetEnumerator())
                    {
                        while (true)
                        {
                            if (!enumerator.MoveNext())
                            {
                                break;
                            }
                            Node current = (Node) enumerator.Current;
                            if (current.Visible)
                            {
                                return current;
                            }
                        }
                    }
                }
                anyNextNode = GetAnyNextNode(node);
                while (anyNextNode != null)
                {
                    if (anyNextNode.Visible && anyNextNode.IsVisible)
                    {
                        return anyNextNode;
                    }
                    anyNextNode = GetAnyNextNode(anyNextNode);
                }
                return anyNextNode;
            }
        }

        public static Node GetNextVisibleSibling(Node node)
        {
            if (node == null)
            {
                return null;
            }
            Node nextNode = GetNextNode(node);
            while ((nextNode != null) && !nextNode.Visible)
            {
                nextNode = GetNextNode(nextNode);
            }
            return nextNode;
        }

        public static NodeHitTestInfo GetNodeAt(FastReport.DevComponents.AdvTree.AdvTree tree, Point p) => 
            GetNodeAt(tree, p.X, p.Y);

        public static NodeHitTestInfo GetNodeAt(FastReport.DevComponents.AdvTree.AdvTree tree, int y) => 
            GetNodeAt(tree, y, false);

        public static NodeHitTestInfo GetNodeAt(FastReport.DevComponents.AdvTree.AdvTree tree, int y, bool paintedOnly) => 
            GetNodeAt(tree, y, paintedOnly, false);

        public static NodeHitTestInfo GetNodeAt(FastReport.DevComponents.AdvTree.AdvTree tree, int x, int y) => 
            GetNodeAt(tree, x, y, false);

        public static NodeHitTestInfo GetNodeAt(FastReport.DevComponents.AdvTree.AdvTree tree, int y, bool paintedOnly, bool isUserInterfaceHitTest)
        {
            NodeHitTestInfo info = new NodeHitTestInfo();
            if ((tree.Nodes.Count != 0) && (tree.DisplayRectangle.Contains(1, y) || (tree.Zoom != 1f)))
            {
                Point offset = tree.NodeDisplay.Offset;
                if (tree.DisplayRectangle.Contains(1, y))
                {
                    using (IEnumerator enumerator = tree.NodeDisplay.PaintedNodes.GetEnumerator())
                    {
                        while (true)
                        {
                            if (!enumerator.MoveNext())
                            {
                                break;
                            }
                            Node current = (Node) enumerator.Current;
                            if (current.IsDisplayed || (current.Expanded && current.HasColumns))
                            {
                                NodeHitTestInfo info2;
                                Rectangle rectangle = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, current, offset);
                                if ((y >= rectangle.Y) && (y <= rectangle.Bottom))
                                {
                                    info.NodeAt = current;
                                    info2 = info;
                                }
                                else
                                {
                                    if (!NodeDisplay.HasColumnsVisible(current))
                                    {
                                        continue;
                                    }
                                    Rectangle rectangle2 = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.ColumnsBounds, current, offset);
                                    if ((y < rectangle2.Y) || (y > rectangle2.Bottom))
                                    {
                                        continue;
                                    }
                                    info.ColumnsAt = current.NodesColumns;
                                    info2 = info;
                                }
                                return info2;
                            }
                        }
                    }
                }
                if (paintedOnly)
                {
                    return info;
                }
                Node displayRootNode = tree.Nodes[0];
                Node node3 = null;
                if (tree.DisplayRootNode != null)
                {
                    displayRootNode = tree.DisplayRootNode;
                }
                while (displayRootNode != null)
                {
                    Rectangle rectangle3 = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, displayRootNode, offset);
                    if (displayRootNode.Visible && ((y >= rectangle3.Y) && (y <= rectangle3.Bottom)))
                    {
                        node3 = displayRootNode;
                        break;
                    }
                    if (NodeDisplay.HasColumnsVisible(displayRootNode))
                    {
                        Rectangle rectangle4 = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.ColumnsBounds, displayRootNode, offset);
                        if ((y >= rectangle4.Y) && (y <= rectangle4.Bottom))
                        {
                            info.ColumnsAt = displayRootNode.NodesColumns;
                            return info;
                        }
                    }
                    if (isUserInterfaceHitTest && (((rectangle3.Bottom + 0x10) < y) || ((rectangle3.Y + 0x10) > y)))
                    {
                        break;
                    }
                    rectangle3 = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.ChildNodeBounds, displayRootNode, offset);
                    displayRootNode = ((y < rectangle3.Y) || (y > rectangle3.Bottom)) ? GetNextVisibleSibling(displayRootNode) : displayRootNode.NextVisibleNode;
                }
                info.NodeAt = node3;
            }
            return info;
        }

        public static NodeHitTestInfo GetNodeAt(FastReport.DevComponents.AdvTree.AdvTree tree, int x, int y, bool paintedOnly) => 
            GetNodeAt(tree, x, y, paintedOnly, false);

        public static NodeHitTestInfo GetNodeAt(FastReport.DevComponents.AdvTree.AdvTree tree, int x, int y, bool paintedOnly, bool isUserInterfaceHitTest)
        {
            NodeHitTestInfo info = new NodeHitTestInfo();
            if ((tree.Nodes.Count == 0) || (!tree.DisplayRectangle.Contains(x, y) && (tree.Zoom == 1f)))
            {
                return info;
            }
            Node displayRootNode = tree.Nodes[0];
            Node node2 = null;
            bool flag = false;
            if (tree.DisplayRootNode != null)
            {
                displayRootNode = tree.DisplayRootNode;
                flag = true;
            }
            Point offset = tree.NodeDisplay.Offset;
            if (tree.DisplayRectangle.Contains(x, y))
            {
                using (IEnumerator enumerator = tree.NodeDisplay.PaintedNodes.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        Node current = (Node) enumerator.Current;
                        if (current.IsDisplayed)
                        {
                            NodeHitTestInfo info2;
                            if (NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, current, offset).Contains(x, y))
                            {
                                info.NodeAt = current;
                                info2 = info;
                            }
                            else
                            {
                                if (!NodeDisplay.HasColumnsVisible(current) || !NodeDisplay.GetNodeRectangle(eNodeRectanglePart.ColumnsBounds, current, offset).Contains(x, y))
                                {
                                    continue;
                                }
                                info.ColumnsAt = current.NodesColumns;
                                info2 = info;
                            }
                            return info2;
                        }
                    }
                }
            }
            if (paintedOnly)
            {
                return info;
            }
            while (true)
            {
                if (displayRootNode != null)
                {
                    Rectangle rectangle3 = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, displayRootNode, offset);
                    if (rectangle3.Contains(x, y))
                    {
                        node2 = displayRootNode;
                    }
                    else
                    {
                        if (NodeDisplay.HasColumnsVisible(displayRootNode) && NodeDisplay.GetNodeRectangle(eNodeRectanglePart.ColumnsBounds, displayRootNode, offset).Contains(x, y))
                        {
                            info.ColumnsAt = displayRootNode.NodesColumns;
                            return info;
                        }
                        if (rectangle3.Y <= y)
                        {
                            displayRootNode = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.ChildNodeBounds, displayRootNode, offset).Contains(x, y) ? displayRootNode.NextVisibleNode : GetNextVisibleSibling(displayRootNode);
                            if (!flag || IsChildNode(tree.DisplayRootNode, displayRootNode))
                            {
                                continue;
                            }
                        }
                    }
                }
                info.NodeAt = node2;
                return info;
            }
        }

        internal static Node GetNodeByFlatIndex(FastReport.DevComponents.AdvTree.AdvTree advTree, int index)
        {
            if ((index != -1) && (advTree.Nodes.Count != 0))
            {
                Node anyNextNode = advTree.Nodes[0];
                for (int i = 0; anyNextNode != null; i++)
                {
                    if (index == i)
                    {
                        return anyNextNode;
                    }
                    anyNextNode = GetAnyNextNode(anyNextNode);
                }
            }
            return null;
        }

        internal static int GetNodeFlatIndex(FastReport.DevComponents.AdvTree.AdvTree tree, Node node)
        {
            if (node == null)
            {
                throw new NullReferenceException("Parameter node cannot be null");
            }
            int num = 0;
            for (Node node2 = GetAnyPreviousNode(node); node2 != null; node2 = GetAnyPreviousNode(node2))
            {
                num++;
            }
            return num;
        }

        public static int GetNodeIndex(Node node)
        {
            if (node.Parent != null)
            {
                return node.Parent.Nodes.IndexOf(node);
            }
            FastReport.DevComponents.AdvTree.AdvTree treeControl = node.TreeControl;
            return ((treeControl == null) ? -1 : treeControl.Nodes.IndexOf(node));
        }

        public static Node GetPreviousNode(Node node)
        {
            if (node != null)
            {
                NodeCollection nodes = null;
                if (node.Parent != null)
                {
                    nodes = node.Parent.Nodes;
                }
                else if (node.internalTreeControl != null)
                {
                    nodes = node.internalTreeControl.Nodes;
                }
                if (nodes != null)
                {
                    int index = nodes.IndexOf(node);
                    if (index > 0)
                    {
                        return nodes[index - 1];
                    }
                }
            }
            return null;
        }

        public static Cell GetPreviousVisibleCell(Node node, int startIndex) => 
            GetVisibleCell(node, startIndex, -1);

        public static Node GetPreviousVisibleNode(Node node)
        {
            Node previousNode = null;
            Node parent = node.Parent;
            Node node4 = null;
            while (parent != null)
            {
                if (!parent.Expanded)
                {
                    node4 = parent;
                }
                parent = parent.Parent;
            }
            if (node4 == null)
            {
                parent = node;
            }
            else
            {
                if (node4.IsVisible)
                {
                    return node4;
                }
                parent = node4;
            }
            if (parent.Parent == null)
            {
                if (parent.TreeControl == null)
                {
                    return null;
                }
                previousNode = GetPreviousNode(parent);
                if ((previousNode != null) && (!previousNode.Visible || !previousNode.Selectable))
                {
                    while ((previousNode != null) && (!previousNode.Visible && !previousNode.Selectable))
                    {
                        previousNode = GetPreviousNode(previousNode);
                    }
                }
            }
            else if (parent.Parent.Nodes.IndexOf(parent) > 0)
            {
                previousNode = GetAnyPreviousNode(parent);
                while (true)
                {
                    if ((previousNode == null) || previousNode.IsVisible)
                    {
                        if (previousNode == null)
                        {
                            break;
                        }
                        return previousNode;
                    }
                    previousNode = GetAnyPreviousNode(previousNode);
                }
            }
            else
            {
                while (true)
                {
                    if (parent.Parent == null)
                    {
                        if (parent.TreeControl != null)
                        {
                            previousNode = GetAnyPreviousNode(parent);
                        }
                        break;
                    }
                    if (parent.Parent.IsVisible)
                    {
                        return parent.Parent;
                    }
                    parent = parent.Parent;
                }
            }
            if (previousNode == null)
            {
                return null;
            }
            while (previousNode.Expanded && (previousNode.Nodes.Count > 0))
            {
                previousNode = previousNode.Nodes[previousNode.Nodes.Count - 1];
            }
            return previousNode;
        }

        public static TreeAreaInfo GetTreeAreaInfo(FastReport.DevComponents.AdvTree.AdvTree tree, int x, int y)
        {
            TreeAreaInfo info = new TreeAreaInfo();
            if ((tree.Nodes.Count == 0) || (!tree.DisplayRectangle.Contains(x, y) && (tree.Zoom == 1f)))
            {
                return null;
            }
            Node displayRootNode = tree.Nodes[0];
            if (tree.DisplayRootNode != null)
            {
                displayRootNode = tree.DisplayRootNode;
            }
            if (tree.DisplayRootNode != null)
            {
                displayRootNode = tree.DisplayRootNode;
            }
            Node node2 = null;
            Rectangle empty = Rectangle.Empty;
            if (tree.View != eView.Tile)
            {
                while (displayRootNode != null)
                {
                    if (!displayRootNode.IsDisplayed)
                    {
                        displayRootNode = displayRootNode.NextVisibleNode;
                        continue;
                    }
                    Rectangle rectangle3 = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, displayRootNode, tree.NodeDisplay.Offset);
                    if ((y >= rectangle3.Y) && (y <= rectangle3.Bottom))
                    {
                        info.NodeAt = displayRootNode;
                    }
                    else
                    {
                        if ((node2 == null) || ((y <= empty.Bottom) || (y >= rectangle3.Y)))
                        {
                            node2 = displayRootNode;
                            empty = rectangle3;
                            displayRootNode = displayRootNode.NextVisibleNode;
                            continue;
                        }
                        info.NodeAt = node2;
                    }
                    break;
                }
            }
            else
            {
                while (displayRootNode != null)
                {
                    if (!displayRootNode.IsDisplayed)
                    {
                        displayRootNode = displayRootNode.NextVisibleNode;
                        continue;
                    }
                    Rectangle rectangle2 = NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeBounds, displayRootNode, tree.NodeDisplay.Offset);
                    if (rectangle2.Contains(x, y))
                    {
                        info.NodeAt = displayRootNode;
                    }
                    else if ((y >= rectangle2.Y) && ((y <= rectangle2.Bottom) && displayRootNode.HasChildNodes))
                    {
                        info.NodeAt = displayRootNode;
                    }
                    else
                    {
                        if ((node2 == null) || ((y <= empty.Bottom) || (y >= rectangle2.Y)))
                        {
                            node2 = displayRootNode;
                            empty = rectangle2;
                            displayRootNode = displayRootNode.NextVisibleNode;
                            continue;
                        }
                        info.NodeAt = node2;
                    }
                    break;
                }
            }
            return info;
        }

        public static Cell GetVisibleCell(Node node, int startIndex, int direction)
        {
            startIndex += direction;
            if (direction > 0)
            {
                int count = node.Cells.Count;
            }
            int num = startIndex;
            int num2 = 0;
            while (num2 < 2)
            {
                if (num < 0)
                {
                    num = node.Cells.Count - 1;
                    num2++;
                }
                else if (num >= node.Cells.Count)
                {
                    num = 0;
                    num2++;
                }
                if (node.Cells[num].IsVisible)
                {
                    return node.Cells[num];
                }
                num += direction;
            }
            return null;
        }

        public static int GetVisibleChildNodesCount(Node parent)
        {
            int num = 0;
            foreach (Node node in parent.Nodes)
            {
                if (node.Visible)
                {
                    num++;
                }
            }
            return num;
        }

        public static int GetVisibleNodesCount(Node node)
        {
            if (node.Nodes.Count == 0)
            {
                return 0;
            }
            int num = 0;
            foreach (Node node2 in node.Nodes)
            {
                if (node2.Visible)
                {
                    num++;
                }
            }
            return num;
        }

        public static void InvalidateNodeLayout(Node node, bool invalidateChildNodes)
        {
            node.SizeChanged = true;
            if (invalidateChildNodes && node.HasChildNodes)
            {
                foreach (Node node2 in node.Nodes)
                {
                    InvalidateNodeLayout(node2, true);
                }
            }
        }

        public static bool IsChildNode(Node parent, Node[] childNodes)
        {
            foreach (Node node in childNodes)
            {
                if (IsChildNode(parent, node))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsChildNode(Node parent, Node child)
        {
            if (!ReferenceEquals(parent, child) && ((child != null) && (parent != null)))
            {
                while (child.Parent != null)
                {
                    if (ReferenceEquals(child.Parent, parent))
                    {
                        return true;
                    }
                    child = child.Parent;
                }
            }
            return false;
        }

        public static bool IsChildOfAnyParent(Node[] parents, Node child)
        {
            foreach (Node node in parents)
            {
                if (IsChildNode(node, child))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsRootNode(FastReport.DevComponents.AdvTree.AdvTree tree, Node node) => 
            (node.Parent == null) || ReferenceEquals(node, tree.DisplayRootNode);

        private static bool MatchedCell(Node node, string[] s, StringComparison comp)
        {
            for (int i = 0; (i < s.Length) && (i < node.Cells.Count); i++)
            {
                if (!node.Cells[i].Text.StartsWith(s[i], comp))
                {
                    return false;
                }
            }
            return true;
        }

        internal static bool ValidateLicenseKey(string key)
        {
            int num = 10;
            foreach (string str in key.Split(new char[] { '-' }))
            {
                if (str == "88405280")
                {
                    num++;
                }
                else if (str == "D06E")
                {
                    num += 10;
                }
                else if (str == "4617")
                {
                    num += 8;
                }
                else if (str == "8810")
                {
                    num += 12;
                }
                else if (str == "64462F60FA93")
                {
                    num += 3;
                }
            }
            if (num == 0x1d)
            {
                return true;
            }
            keyValidated = true;
            return false;
        }
    }
}

