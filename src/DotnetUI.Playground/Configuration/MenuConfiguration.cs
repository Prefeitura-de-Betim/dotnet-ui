using DotnetUI.Playground.Models;

namespace DotnetUI.Playground.Configuration;

public static class MenuConfiguration
{
    public static MenuConfig GetMenuConfig() => new()
    {
        Sections = new List<MenuSection>
        {
            // Getting Started
            new()
            {
                Id = "getting-started",
                TitleKey = "Menu.GettingStarted",
                Items = new List<MenuItem>
                {
                    new() { TitleKey = "Menu.Introduction", Url = "/" }
                }
            },

            // Components - Atomic Design
            new()
            {
                Id = "components",
                TitleKey = "Menu.Components",
                Categories = new List<MenuCategory>
                {
                    // Atoms - Basic building blocks
                    new()
                    {
                        Id = "atoms",
                        TitleKey = "Category.Atoms",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.AspectRatio", Url = "/aspect-ratio" },
                            new() { TitleKey = "Component.Avatar", Url = "/avatar" },
                            new() { TitleKey = "Component.Badge", Url = "/badge" },
                            new() { TitleKey = "Component.Button", Url = "/button" },
                            new() { TitleKey = "Component.Checkbox", Url = "/checkbox" },
                            new() { TitleKey = "Component.Input", Url = "/input" },
                            new() { TitleKey = "Component.Label", Url = "/label" },
                            new() { TitleKey = "Component.Progress", Url = "/progress" },
                            new() { TitleKey = "Component.ScrollArea", Url = "/scroll-area" },
                            new() { TitleKey = "Component.Separator", Url = "/separator" },
                            new() { TitleKey = "Component.Skeleton", Url = "/skeleton" },
                            new() { TitleKey = "Component.Slider", Url = "/slider" },
                            new() { TitleKey = "Component.Switch", Url = "/switch" },
                            new() { TitleKey = "Component.Textarea", Url = "/textarea" },
                            new() { TitleKey = "Component.Toggle", Url = "/toggle" },
                            new() { TitleKey = "Component.Tooltip", Url = "/tooltip" }
                        }
                    },

                    // Molecules - Simple components that combine atoms
                    new()
                    {
                        Id = "molecules",
                        TitleKey = "Category.Molecules",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Alert", Url = "/alert" },
                            new() { TitleKey = "Component.Breadcrumb", Url = "/breadcrumb" },
                            new() { TitleKey = "Component.Calendar", Url = "/calendar" },
                            new() { TitleKey = "Component.Card", Url = "/card" },
                            new() { TitleKey = "Component.Collapsible", Url = "/collapsible" },
                            new() { TitleKey = "Component.DatePicker", Url = "/date-picker" },
                            new() { TitleKey = "Component.HoverCard", Url = "/hover-card" },
                            new() { TitleKey = "Component.InputOTP", Url = "/input-otp" },
                            new() { TitleKey = "Component.Pagination", Url = "/pagination" },
                            new() { TitleKey = "Component.Popover", Url = "/popover" },
                            new() { TitleKey = "Component.RadioGroup", Url = "/radio-group" },
                            new() { TitleKey = "Component.Resizable", Url = "/resizable" },
                            new() { TitleKey = "Component.Select", Url = "/select" },
                            new() { TitleKey = "Component.Toast", Url = "/toast" }
                        }
                    },

                    // Organisms - Complex components
                    new()
                    {
                        Id = "organisms",
                        TitleKey = "Category.Organisms",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Accordion", Url = "/accordion" },
                            new() { TitleKey = "Component.AlertDialog", Url = "/alert-dialog" },
                            new() { TitleKey = "Component.Carousel", Url = "/carousel" },
                            new() { TitleKey = "Component.Combobox", Url = "/combobox" },
                            new() { TitleKey = "Component.Command", Url = "/command" },
                            new() { TitleKey = "Component.ContextMenu", Url = "/context-menu" },
                            new() { TitleKey = "Component.DataTable", Url = "/data-table" },
                            new() { TitleKey = "Component.Dialog", Url = "/dialog" },
                            new() { TitleKey = "Component.Drawer", Url = "/drawer" },
                            new() { TitleKey = "Component.DropdownMenu", Url = "/dropdown-menu" },
                            new() { TitleKey = "Component.Form", Url = "/form" },
                            new() { TitleKey = "Component.Menubar", Url = "/menubar" },
                            new() { TitleKey = "Component.NavigationMenu", Url = "/navigation-menu" },
                            new() { TitleKey = "Component.Sheet", Url = "/sheet" },
                            new() { TitleKey = "Component.Sonner", Url = "/sonner" },
                            new() { TitleKey = "Component.Table", Url = "/table" },
                            new() { TitleKey = "Component.Tabs", Url = "/tabs" }
                        }
                    },

                    // Layout - Page structure components
                    new()
                    {
                        Id = "layout",
                        TitleKey = "Category.Layout",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Footer", Url = "/footer" },
                            new() { TitleKey = "Component.Header", Url = "/header" },
                            new() { TitleKey = "Component.Sidebar", Url = "/sidebar" }
                        }
                    },

                    // Layout & Structure
                    new()
                    {
                        Id = "layout-structure",
                        TitleKey = "Category.LayoutStructure",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.AspectRatio", Url = "/aspect-ratio" },
                            new() { TitleKey = "Component.Card", Url = "/card" },
                            new() { TitleKey = "Component.Resizable", Url = "/resizable" },
                            new() { TitleKey = "Component.ScrollArea", Url = "/scroll-area" },
                            new() { TitleKey = "Component.Separator", Url = "/separator" }
                        }
                    },

                    // Navigation
                    new()
                    {
                        Id = "navigation",
                        TitleKey = "Category.Navigation",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Breadcrumb", Url = "/breadcrumb" },
                            new() { TitleKey = "Component.Menubar", Url = "/menubar" },
                            new() { TitleKey = "Component.NavigationMenu", Url = "/navigation-menu" },
                            new() { TitleKey = "Component.Pagination", Url = "/pagination" },
                            new() { TitleKey = "Component.Tabs", Url = "/tabs" }
                        }
                    },

                    // Forms & Inputs
                    new()
                    {
                        Id = "forms-inputs",
                        TitleKey = "Category.FormsInputs",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Calendar", Url = "/calendar" },
                            new() { TitleKey = "Component.Checkbox", Url = "/checkbox" },
                            new() { TitleKey = "Component.Combobox", Url = "/combobox" },
                            new() { TitleKey = "Component.DatePicker", Url = "/date-picker" },
                            new() { TitleKey = "Component.Form", Url = "/form" },
                            new() { TitleKey = "Component.Input", Url = "/input" },
                            new() { TitleKey = "Component.InputOTP", Url = "/input-otp" },
                            new() { TitleKey = "Component.Label", Url = "/label" },
                            new() { TitleKey = "Component.RadioGroup", Url = "/radio-group" },
                            new() { TitleKey = "Component.Select", Url = "/select" },
                            new() { TitleKey = "Component.Slider", Url = "/slider" },
                            new() { TitleKey = "Component.Switch", Url = "/switch" },
                            new() { TitleKey = "Component.Textarea", Url = "/textarea" }
                        }
                    },

                    // Feedback & Overlays
                    new()
                    {
                        Id = "feedback-overlays",
                        TitleKey = "Category.FeedbackOverlays",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Alert", Url = "/alert" },
                            new() { TitleKey = "Component.AlertDialog", Url = "/alert-dialog" },
                            new() { TitleKey = "Component.ContextMenu", Url = "/context-menu" },
                            new() { TitleKey = "Component.Dialog", Url = "/dialog" },
                            new() { TitleKey = "Component.Drawer", Url = "/drawer" },
                            new() { TitleKey = "Component.DropdownMenu", Url = "/dropdown-menu" },
                            new() { TitleKey = "Component.HoverCard", Url = "/hover-card" },
                            new() { TitleKey = "Component.Popover", Url = "/popover" },
                            new() { TitleKey = "Component.Sheet", Url = "/sheet" },
                            new() { TitleKey = "Component.Sonner", Url = "/sonner" },
                            new() { TitleKey = "Component.Toast", Url = "/toast" },
                            new() { TitleKey = "Component.Tooltip", Url = "/tooltip" }
                        }
                    },

                    // Data Display
                    new()
                    {
                        Id = "data-display",
                        TitleKey = "Category.DataDisplay",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Accordion", Url = "/accordion" },
                            new() { TitleKey = "Component.Avatar", Url = "/avatar" },
                            new() { TitleKey = "Component.Badge", Url = "/badge" },
                            new() { TitleKey = "Component.Carousel", Url = "/carousel" },
                            new() { TitleKey = "Component.Collapsible", Url = "/collapsible" },
                            new() { TitleKey = "Component.DataTable", Url = "/data-table" },
                            new() { TitleKey = "Component.Progress", Url = "/progress" },
                            new() { TitleKey = "Component.Skeleton", Url = "/skeleton" },
                            new() { TitleKey = "Component.Table", Url = "/table" }
                        }
                    },

                    // Actions
                    new()
                    {
                        Id = "actions",
                        TitleKey = "Category.Actions",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Component.Button", Url = "/button" },
                            new() { TitleKey = "Component.Command", Url = "/command" },
                            new() { TitleKey = "Component.Toggle", Url = "/toggle" }
                        }
                    },

                    // Charts
                    new()
                    {
                        Id = "charts",
                        TitleKey = "Category.Charts",
                        Items = new List<MenuItem>
                        {
                            new() { TitleKey = "Chart.Area", Url = "/charts/area" },
                            new() { TitleKey = "Chart.Bar", Url = "/charts/bar" },
                            new() { TitleKey = "Chart.Bubble", Url = "/charts/bubble" },
                            new() { TitleKey = "Chart.Column", Url = "/charts/column" },
                            new() { TitleKey = "Chart.ConfusionMatrix", Url = "/charts/confusion-matrix" },
                            new() { TitleKey = "Chart.Donut", Url = "/charts/donut" },
                            new() { TitleKey = "Chart.ErrorBar", Url = "/charts/error-bar" },
                            new() { TitleKey = "Chart.Gain", Url = "/charts/gain" },
                            new() { TitleKey = "Chart.GroupedBar", Url = "/charts/grouped-bar" },
                            new() { TitleKey = "Chart.Lift", Url = "/charts/lift" },
                            new() { TitleKey = "Chart.Line", Url = "/charts/line" },
                            new() { TitleKey = "Chart.Pie", Url = "/charts/pie" },
                            new() { TitleKey = "Chart.Radar", Url = "/charts/radar" },
                            new() { TitleKey = "Chart.Scatter", Url = "/charts/scatter" },
                            new() { TitleKey = "Chart.StackedBar", Url = "/charts/stacked-bar" }
                        }
                    }
                }
            },

            // Blocks
            new()
            {
                Id = "blocks",
                TitleKey = "Menu.Blocks",
                Items = new List<MenuItem>
                {
                    new() { TitleKey = "Menu.Overview", Url = "/blocks" },
                    new() { TitleKey = "Block.Authentication", Url = "/blocks/authentication" },
                    new() { TitleKey = "Block.Dashboard", Url = "/blocks/dashboard" },
                    new() { TitleKey = "Block.Settings", Url = "/blocks/settings" },
                    new() { TitleKey = "Block.Pricing", Url = "/blocks/pricing" },
                    new() { TitleKey = "Block.EmailList", Url = "/blocks/email-list" }
                }
            }
        }
    };
}
