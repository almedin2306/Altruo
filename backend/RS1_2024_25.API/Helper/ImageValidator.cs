namespace RS1_2024_25.API.Helper
{
    /// <summary>
    /// Centralized image validation for all Base64 image uploads.
    /// Validates size, format (magic bytes), and provides clear error messages.
    /// </summary>
    public static class ImageValidator
    {
        // ── Configurable limits ──
        public const int MaxImageSizeBytes = 5 * 1024 * 1024; // 5 MB after decode
        public const string MaxImageSizeDisplay = "5 MB";

        // ── JPEG magic bytes: FF D8 FF ──
        private static readonly byte[] JpegHeader = { 0xFF, 0xD8, 0xFF };

        // ── PNG magic bytes: 89 50 4E 47 0D 0A 1A 0A ──
        private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        /// <summary>
        /// Validates and decodes a Base64 image string.
        /// Returns (bytes, null) on success, or (null, errorMessage) on failure.
        /// </summary>
        public static (byte[]? imageBytes, string? error) ValidateAndDecode(string? base64String)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                return (null, null); // No image provided — not an error, just skip

            // Strip optional data URI prefix (e.g. "data:image/png;base64,...")
            var base64Data = base64String;
            var commaIndex = base64Data.IndexOf(',');
            if (commaIndex >= 0)
                base64Data = base64Data[(commaIndex + 1)..];

            // ── 1. Quick size estimate BEFORE decoding ──
            // Base64 ratio: every 4 chars = 3 bytes, so decoded ≈ input.Length * 3/4
            long estimatedBytes = (long)(base64Data.Length * 0.75);
            if (estimatedBytes > MaxImageSizeBytes)
                return (null, $"Image is too large. Maximum allowed size is {MaxImageSizeDisplay}.");

            // ── 2. Decode ──
            byte[] imageBytes;
            try
            {
                imageBytes = Convert.FromBase64String(base64Data);
            }
            catch (FormatException)
            {
                return (null, "Invalid Base64 image data.");
            }

            // ── 3. Exact size check after decode ──
            if (imageBytes.Length > MaxImageSizeBytes)
                return (null, $"Image is too large ({imageBytes.Length / (1024 * 1024.0):F1} MB). Maximum allowed size is {MaxImageSizeDisplay}.");

            // ── 4. Validate actual file format via magic bytes ──
            if (!IsJpeg(imageBytes) && !IsPng(imageBytes))
                return (null, "Invalid image format. Only JPEG and PNG are allowed.");

            return (imageBytes, null);
        }

        private static bool IsJpeg(byte[] data)
            => data.Length >= JpegHeader.Length && data.AsSpan(0, JpegHeader.Length).SequenceEqual(JpegHeader);

        private static bool IsPng(byte[] data)
            => data.Length >= PngHeader.Length && data.AsSpan(0, PngHeader.Length).SequenceEqual(PngHeader);
    }
}