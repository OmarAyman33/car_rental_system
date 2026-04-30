namespace car_rental_system
{
    internal static class ImageAssets
    {
        public static Image Load(string fileName)
        {
            return Image.FromFile(Path.Combine(AppContext.BaseDirectory, "images", fileName));
        }
    }
}
