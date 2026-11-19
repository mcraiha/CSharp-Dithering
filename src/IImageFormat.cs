using System.Numerics;

namespace Dithering;

/// <summary>
/// Interface for our custom image formats
/// </summary>
public interface IImageFormat<T> where T : INumber<T>
{
	/// <summary>
	/// Get width
	/// </summary>
	/// <returns>Width of image</returns>
	public int GetWidth();

	/// <summary>
	/// Get height
	/// </summary>
	/// <returns>Height of image</returns>
	public int GetHeight();

	/// <summary>
	/// Get channels per pixel
	/// </summary>
	/// <returns>Channels per pixel</returns>
	public int GetChannelsPerPixel();

	/// <summary>
	/// Get raw content as array
	/// </summary>
	/// <returns>Array</returns>
	public T[] GetRawContent();

	/// <summary>
	/// Set pixel channels of certain coordinate
	/// </summary>
	/// <param name="x">X coordinate</param>
	/// <param name="y">Y coordinate</param>
	/// <param name="newValues">New values</param>
	public void SetPixelChannels(int x, int y, T[] newValues);

	/// <summary>
	/// Get pixel channels of certain coordinate
	/// </summary>
	/// <param name="x">X coordinate</param>
	/// <param name="y">Y coordinate</param>
	/// <returns>Values as array</returns>
	public T[] GetPixelChannels(int x, int y);

	/// <summary>
	/// Get pixel channels of certain coordinate
	/// </summary>
	/// <param name="x">X coordinate</param>
	/// <param name="y">Y coordinate</param>
	/// <param name="pixelStorage">Array where pixel channels values will be written</param>
	public void GetPixelChannels(int x, int y, ref T[] pixelStorage);

	/// <summary>
	/// Get quantization errors per channel
	/// </summary>
	/// <param name="originalPixel">Original pixels</param>
	/// <param name="newPixel">New pixels</param>
	/// <param name="errorValues">Error values as double array</param>
	public void GetQuantErrorsPerChannel(in T[] originalPixel, in T[] newPixel, ref double[] errorValues);

	/// <summary>
	/// Modify existing values with quantization errors
	/// </summary>
	/// <param name="modifyValues">Values to modify</param>
	/// <param name="quantErrors">Quantization errors</param>
	/// <param name="multiplier">Multiplier</param>
	public void ModifyPixelChannelsWithQuantError(ref T[] modifyValues, double[] quantErrors, double multiplier);

	/// <summary>
	/// Get clamped value
	/// </summary>
	/// <param name="input">Double value input</param>
	/// <returns>Clamped value</returns>
	public T GetClamped(double input);
}