namespace PlanManager.Services
{
    public class ThemeService
    {
        private const string ThemeKey = "app_theme";

        public ThemeService()
        {
            LoadTheme();
        }

        public void SetTheme(string theme)
        {
            Preferences.Set(ThemeKey, theme);
            ApplyTheme(theme);
        }

        public string GetCurrentTheme()
        {
            return Preferences.Get(ThemeKey, "Constructivism");
        }

        public void LoadTheme()
        {
            var theme = GetCurrentTheme();
            ApplyTheme(theme);
        }

        private void ApplyTheme(string theme)
        {
            if (Application.Current == null)
                return;

            
            Application.Current.UserAppTheme = theme switch
            {
                "Bauhaus" => AppTheme.Light,
                "Constructivism" => AppTheme.Light,
                "DeStijl" => AppTheme.Light,
                "SwissDesign" => AppTheme.Light,
                "DarkMode" => AppTheme.Dark,
                _ => AppTheme.Light
            };
        }

 
        public ThemeColors GetCurrentThemeColors()
        {
            var theme = GetCurrentTheme();
            return GetThemeColors(theme);
        }

        public static ThemeColors GetThemeColors(string themeName)
        {
            return themeName switch
            {
                "Bauhaus" => new ThemeColors
                {
                    Primary = Color.FromRgb(255, 204, 0),      
                    Secondary = Color.FromRgb(0, 119, 181),     
                    Background = Color.FromRgb(245, 245, 245), 
                    Surface = Color.FromRgb(255, 255, 255),     
                    Text = Color.FromRgb(0, 0, 0),              
                    TextSecondary = Color.FromRgb(100, 100, 100),
                    Accent = Color.FromRgb(220, 38, 38),       
                    Border = Color.FromRgb(0, 0, 0),
                    CardBackground = Color.FromRgb(255, 255, 255)
                },

                "Constructivism" => new ThemeColors
                {
                    Primary = Color.FromRgb(255, 0, 0),         
                    Secondary = Color.FromRgb(0, 0, 0),         
                    Background = Color.FromRgb(255, 255, 255), 
                    Surface = Color.FromRgb(240, 240, 240),     
                    Text = Color.FromRgb(0, 0, 0),              
                    TextSecondary = Color.FromRgb(102, 102, 102),
                    Accent = Color.FromRgb(255, 0, 0),
                    Border = Color.FromRgb(0, 0, 0),
                    CardBackground = Color.FromRgb(245, 245, 245)
                },

                "DeStijl" => new ThemeColors
                {
                    Primary = Color.FromRgb(255, 0, 0),         
                    Secondary = Color.FromRgb(0, 68, 204),     
                    Background = Color.FromRgb(255, 255, 255),  
                    Surface = Color.FromRgb(255, 204, 0),      
                    Text = Color.FromRgb(0, 0, 0),              
                    TextSecondary = Color.FromRgb(80, 80, 80),
                    Accent = Color.FromRgb(255, 204, 0),
                    Border = Color.FromRgb(0, 0, 0),
                    CardBackground = Color.FromRgb(250, 250, 250)
                },

                "SwissDesign" => new ThemeColors
                {
                    Primary = Color.FromRgb(255, 0, 0),         
                    Secondary = Color.FromRgb(0, 0, 0),       
                    Background = Color.FromRgb(255, 255, 255), 
                    Surface = Color.FromRgb(240, 240, 240),    
                    Text = Color.FromRgb(0, 0, 0),              
                    TextSecondary = Color.FromRgb(120, 120, 120),
                    Accent = Color.FromRgb(255, 0, 0),
                    Border = Color.FromRgb(200, 200, 200),
                    CardBackground = Color.FromRgb(255, 255, 255)
                },

                "DarkMode" => new ThemeColors
                {
                    Primary = Color.FromRgb(255, 82, 82),      
                    Secondary = Color.FromRgb(255, 255, 255),  
                    Background = Color.FromRgb(18, 18, 18),    
                    Surface = Color.FromRgb(30, 30, 30),        
                    Text = Color.FromRgb(255, 255, 255),        
                    TextSecondary = Color.FromRgb(180, 180, 180),
                    Accent = Color.FromRgb(255, 82, 82),
                    Border = Color.FromRgb(60, 60, 60),
                    CardBackground = Color.FromRgb(40, 40, 40)
                },

                _ => GetThemeColors("Constructivism")
            };
        }
    }

    public class ThemeColors
    {
        public Color Primary { get; set; } = Colors.Red;
        public Color Secondary { get; set; } = Colors.Black;
        public Color Background { get; set; } = Colors.White;
        public Color Surface { get; set; } = Colors.White;
        public Color Text { get; set; } = Colors.Black;
        public Color TextSecondary { get; set; } = Colors.Gray;
        public Color Accent { get; set; } = Colors.Red;
        public Color Border { get; set; } = Colors.Black;
        public Color CardBackground { get; set; } = Colors.White;
    }
}