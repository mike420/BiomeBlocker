using System;

namespace BiomeBlocker;

/// <summary>
/// Stops something moving at the edge of a sealed cell. The cells are squares in line with the axes, so stopping each axis by
/// itself leaves the movement along the wall as it was. (No Unity types, so it can be tested outside the game.)
/// </summary>
internal static class BarrierSlide
{
	/// <summary>
	/// Takes the part of the velocity that would bring anything within <paramref name="radius"/> of an open place into a sealed
	/// cell out of it. True when it did; then the hit is where on the wall.
	/// </summary>
	public static bool Slide(float x, float z, ref float vx, ref float vz, float dt, float radius, Func<int, int, bool> isSealed, Func<float, int> cellOf, out float hitX, out float hitZ)
	{
		int cx = cellOf(x), cz = cellOf(z);
		float aheadX = Ahead(x, vx, dt, radius), aheadZ = Ahead(z, vz, dt, radius);
		int nx = cellOf(aheadX), nz = cellOf(aheadZ);
		bool stopX = nx != cx && isSealed(nx, cz);
		bool stopZ = nz != cz && isSealed(cx, nz);
		if (!stopX && !stopZ && nx != cx && nz != cz && isSealed(nx, nz))
		{
			// Straight at an outside corner: give up the slower direction and pass along the other side of it
			stopX = Math.Abs(vx) <= Math.Abs(vz);
			stopZ = !stopX;
		}
		hitX = stopX ? x + Math.Sign(vx) * radius : x;
		hitZ = stopZ ? z + Math.Sign(vz) * radius : z;
		if (stopX)
		{
			vx = 0f;
		}
		if (stopZ)
		{
			vz = 0f;
		}
		return stopX || stopZ;
	}

	private static float Ahead(float at, float speed, float dt, float radius)
	{
		return speed == 0f ? at : at + speed * dt + Math.Sign(speed) * radius;
	}
}
