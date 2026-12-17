namespace EMMS
{
    public static class BrandLogo
    {
        private const string LogoFileName = "nmu-logo.png";
        public static Image? TryLoad()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Resources", LogoFileName);
            if (!File.Exists(path))
                return null;

            try
            {
                using (MemoryStream stream = new MemoryStream(File.ReadAllBytes(path)))
                using (Image original = Image.FromStream(stream))
                {
                    return new Bitmap(original);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
