namespace Tempest.Game.Rendering;

public static class PortraitFramePacker
{
	public static byte[] CropRgb24(
		ReadOnlySpan<byte> fullFrame,
		int fullWidth,
		int fullHeight,
		int cropLeft,
		int cropWidth,
		bool sourceIsBottomUp)
	{
		if (fullWidth <= 0 || fullHeight <= 0 || cropWidth <= 0 ||
			cropLeft < 0 || cropLeft + cropWidth > fullWidth)
		{
			throw new ArgumentOutOfRangeException(
				nameof(cropWidth), "The RGB24 crop must be a valid positive rectangle.");
		}
		int expectedLength = checked(fullWidth * fullHeight * 3);
		if (fullFrame.Length != expectedLength)
		{
			throw new ArgumentException(
				$"The source frame has {fullFrame.Length} bytes; expected {expectedLength}.",
				nameof(fullFrame));
		}

		int sourceRowBytes = fullWidth * 3;
		int cropRowBytes = cropWidth * 3;
		byte[] cropped = new byte[checked(cropRowBytes * fullHeight)];
		for (int outputY = 0; outputY < fullHeight; outputY++)
		{
			int sourceY = sourceIsBottomUp
				? fullHeight - outputY - 1
				: outputY;
			int sourceOffset = sourceY * sourceRowBytes + cropLeft * 3;
			fullFrame.Slice(sourceOffset, cropRowBytes).CopyTo(
				cropped.AsSpan(outputY * cropRowBytes, cropRowBytes));
		}
		return cropped;
	}
}
