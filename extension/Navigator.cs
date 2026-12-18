using System;
using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Playnite.SDK.Controls;

namespace TsukishioCast
{
    // The details template supplies its own list. Never hook another window or enumerate the database.
    public sealed class Navigator : PluginUserControl
    {
        private Window owner;
        private ListBox observed;
        private Key lastKey;

        public Choices Options { get; private set; }

        public Navigator(Choices options)
        {
            Options = options;
            Focusable = false;
            IsVisibleChanged += delegate { lastKey = Key.None; };
            Loaded += delegate
            {
                Detach();
                owner = Window.GetWindow(this);
                if (owner != null)
                    owner.PreviewKeyDown += OnKey;
            };
            Unloaded += delegate { Detach(); };
        }

        private void Detach()
        {
            if (owner != null)
                owner.PreviewKeyDown -= OnKey;
            owner = null;
            Observe(null);
        }

        // A manual selection or a refreshed view starts a new sequence, even at the same index.
        private void Observe(ListBox list)
        {
            if (observed == list)
                return;
            if (observed != null)
            {
                observed.SelectionChanged -= ResetSequence;
                ((INotifyCollectionChanged)observed.Items).CollectionChanged -= ResetSequence;
            }
            lastKey = Key.None;
            observed = list;
            if (observed != null)
            {
                observed.SelectionChanged += ResetSequence;
                ((INotifyCollectionChanged)observed.Items).CollectionChanged += ResetSequence;
            }
        }

        private void ResetSequence(object sender, EventArgs e)
        {
            lastKey = Key.None;
        }

        private static bool Editing(DependencyObject node)
        {
            while (node != null)
            {
                if (node is TextBoxBase || node is PasswordBox || node is ComboBox || node is MenuBase ||
                    node is MenuItem || node is DataGrid || node is DatePicker)
                    return true;
                node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
            }
            return false;
        }

        private static bool IsShortcut(Key key, ModifierKeys modifiers, bool repeat)
        {
            return !repeat && modifiers == ModifierKeys.None && key >= Key.A && key <= Key.Z;
        }

        private void OnKey(object sender, KeyEventArgs e)
        {
            if (e.Handled || !IsVisible || !IsEnabled || Editing(e.OriginalSource as DependencyObject) || Editing(Keyboard.FocusedElement as DependencyObject))
                return;
            if (!IsShortcut(e.Key, Keyboard.Modifiers, e.IsRepeat))
            {
                // Suppress the list's own type-to-search while the matched key is held down.
                if (e.IsRepeat && lastKey != Key.None && e.Key == lastKey && Keyboard.Modifiers == ModifierKeys.None)
                    e.Handled = true;
                return;
            }

            var host = Parent as ContentControl;
            var list = host == null ? null : host.Tag as ListBox;
            if (list == null || !list.IsVisible || !list.IsEnabled || list.Items.Count == 0)
                return;

            Observe(list);
            int previous = lastKey == e.Key && list.SelectedItems.Count == 1 ? list.SelectedIndex : -1;
            lastKey = Key.None;
            CollectionViewGroup group;
            int index = Find(list.Items, e.Key.ToString(), previous, out group);
            if (index < 0 || index >= list.Items.Count)
                return;

            e.Handled = true;
            var item = list.Items[index];
            if (list.SelectedIndex == index && list.SelectedItems.Count > 1)
            {
                foreach (object other in list.SelectedItems.Cast<object>().Where(x => x != item).ToArray())
                    list.SelectedItems.Remove(other);
            }
            else
                list.SetCurrentValue(Selector.SelectedIndexProperty, index);
            lastKey = e.Key;
            list.ScrollIntoView(item);

            // Playnite restores a virtualized group's collapsed state when the expander loads.
            list.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate
            {
                if (owner == null || !list.IsVisible || list.SelectedItem != item)
                    return;
                list.ScrollIntoView(item);
                list.UpdateLayout();
                list.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate
                {
                    if (owner != null && list.IsVisible && list.SelectedItem == item && list.SelectedIndex == index)
                        Reveal(list, group, index, item);
                }));
            }));
        }

        private static void Reveal(ListBox list, CollectionViewGroup group, int index, object item)
        {
            var header = group == null ? null : list.ItemContainerGenerator.ContainerFromItem(group) as GroupItem;
            if (header != null && VisualTreeHelper.GetChildrenCount(header) > 0)
            {
                var expander = VisualTreeHelper.GetChild(header, 0) as Expander;
                if (expander != null && !expander.IsExpanded)
                {
                    expander.SetCurrentValue(Expander.IsExpandedProperty, true);
                    list.UpdateLayout();
                }
            }
            list.ScrollIntoView(item);
            var row = list.ItemContainerGenerator.ContainerFromIndex(index) as ListBoxItem;
            if (row != null && row.Content == item && list.IsKeyboardFocusWithin)
                row.Focus();
            // Pull the heading into view on entry only, never scroll away from a later row.
            if (header != null && header.IsVisible && header.ActualHeight > 0 && group.Items.Count > 0 && group.Items[0] == item)
                header.BringIntoView(new Rect(0, 0, header.ActualWidth, Math.Min(header.ActualHeight, list.ActualHeight * 0.8)));
        }

        private static int Find(ItemCollection items, string letter, int previous, out CollectionViewGroup match)
        {
            match = null;
            var by = items.GroupDescriptions.FirstOrDefault() as PropertyGroupDescription;
            if (by != null && (by.PropertyName == "Developer" || by.PropertyName == "Developers"))
            {
                if (items.Groups == null)
                    return -1;
                // Walk the filtered groups in display order. Wrap only after the final matching group.
                int start = 0, first = -1;
                foreach (CollectionViewGroup group in items.Groups)
                {
                    if (group.ItemCount > 0 && GroupLabel(group.Name).StartsWith(letter, StringComparison.OrdinalIgnoreCase))
                    {
                        if (previous + 1 < start + group.ItemCount)
                        {
                            match = group;
                            return Math.Max(start, previous + 1);
                        }
                        if (first < 0)
                        {
                            match = group;
                            first = start;
                        }
                    }
                    start += group.ItemCount;
                }
                return first;
            }
            else if (items.GroupDescriptions.Count == 0)
            {
                int first = -1, index = 0;
                foreach (object entry in items)
                {
                    if (Source.Text(entry, "DisplayName").StartsWith(letter, StringComparison.OrdinalIgnoreCase))
                    {
                        if (index > previous)
                            return index;
                        if (first < 0)
                            first = index;
                    }
                    index++;
                }
                return first;
            }
            return -1;
        }

        private static string GroupLabel(object key)
        {
            if (!(key is string) && key is IEnumerable)
                key = ((IEnumerable)key).Cast<object>().FirstOrDefault();
            string name = Source.Text(key, "Name");
            return name.Length == 0 ? (Convert.ToString(key) ?? "").Trim() : name;
        }
    }
}
