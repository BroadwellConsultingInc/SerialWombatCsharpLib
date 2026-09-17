using System;
using System.Collections.Generic;
using System.Text;

namespace SerialWombat
{
	/// <summary>
	/// A pin mode class that debounces digital inputs such as switches and push buttons.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The <see cref="SerialWombatDebouncedInput"/> class configures and communicates with a
	/// Debounced Input pin mode running on a Serial Wombat chip. The actual debounce algorithm
	/// runs on the Serial Wombat firmware.
	/// </para>
	/// <para>
	/// The firmware polls the input every 1 ms. After the input has differed from the reported
	/// value for the configured number of consecutive milliseconds, the reported value changes
	/// to the new state.
	/// </para>
	/// <para>
	/// The pin mode tracks how long the debounced result has remained in its current state,
	/// up to 65535 ms, and also counts debounced transitions. This allows a host to poll the
	/// input relatively infrequently while still determining how many transitions occurred.
	/// </para>
	/// <para>
	/// The pin mode supports an optional weak pull-up and optional input inversion. The simple
	/// <see cref="begin(byte)"/> overload enables both by default, which is convenient for a
	/// push button connected between the Serial Wombat pin and ground.
	/// </para>
	/// <para>
	/// One <see cref="SerialWombatDebouncedInput"/> instance should be declared for each
	/// debounced input pin.
	/// </para>
	/// <para>
	/// Video tutorial: <see href="https://youtu.be/R1KM0J2Ug-M">Serial Wombat Debounced Input Tutorial</see>.
	/// </para>
	/// </remarks>
	/// <seealso cref="SerialWombatButtonCounter"/>
	public class SerialWombatDebouncedInput: SerialWombatAbstractButton
	{


		/// <summary>
		/// Initializes a new instance of the <see cref="SerialWombatDebouncedInput"/> class.
		/// </summary>
		/// <param name="serialWombatChip">
		/// The Serial Wombat chip on which the Debounced Input pin mode will run.
		/// </param>
		public SerialWombatDebouncedInput(SerialWombatChip serialWombatChip):base(serialWombatChip)
		{
			_sw = serialWombatChip;
		}

		/// <summary>
		/// Initializes a pin as a debounced input using the default debounce settings.
		/// </summary>
		/// <param name="pin">The Serial Wombat pin to configure as a debounced input.</param>
		/// <returns>The result returned by <see cref="SerialWombatChip.sendPacket(byte[])"/>.</returns>
		/// <remarks>
		/// This overload uses a 30 ms debounce period, inverts the input, and enables the weak
		/// pull-up. These defaults are suitable for a normally open push button connected between
		/// the pin and ground.
		/// </remarks>
public Int16 begin(byte pin)
		{
			return begin(pin, 30, true, true);
		}

		/// <summary>
		/// Initializes a pin as a debounced input with the specified debounce, polarity, and pull-up settings.
		/// </summary>
		/// <param name="pin">The Serial Wombat pin to configure as a debounced input.</param>
		/// <param name="debounce_mS">
		/// The number of milliseconds the physical input must remain stable before the debounced state changes.
		/// </param>
		/// <param name="invert">
		/// <see langword="true"/> to invert the physical pin reading before reporting the debounced state;
		/// otherwise <see langword="false"/>.
		/// </param>
		/// <param name="usePullUp">
		/// <see langword="true"/> to enable the pin's weak pull-up resistor; otherwise <see langword="false"/>.
		/// </param>
		/// <returns>The result returned by <see cref="SerialWombatChip.sendPacket(byte[])"/>.</returns>
public 		Int16  begin(byte pin, UInt16 debounce_mS, bool invert, bool usePullUp)
		{
			_pin = pin;
			byte[] tx = { 200, _pin, 10, (byte)(debounce_mS & 0xFF), (byte)((debounce_mS >> 8) & 0xFF), invert?(byte)1:(byte)0, 0, usePullUp ? (byte)1 : (byte)0 };
			return _sw.sendPacket(tx);
		}

		/// <summary>
		/// Reads the current debounced and polarity-adjusted digital state of the input.
		/// </summary>
		/// <returns>
		/// <see langword="true"/> if the pin's public data is nonzero; otherwise <see langword="false"/>.
		/// </returns>
		public 	override	bool  digitalRead()
		{
			return (_sw.readPublicData(_pin) > 0);
		}


		/// <summary>
		/// Returns the number of milliseconds that the debounced input has continuously been in the true state.
		/// </summary>
		/// <returns>
		/// The duration in milliseconds, saturating at 65535. Returns 0 if the debounced input is currently false.
		/// </returns>
		/// <remarks>
		/// The duration begins counting after the debounce interval has completed and the reported state changes,
		/// not when the physical input first changes. This call also accumulates firmware transition counts into
		/// the inherited <c>transitions</c> member.
		/// </remarks>
public 		override UInt16  readDurationInTrueState_mS()
		{

			byte[] tx = { 201, _pin, 10, 0, 0x55, 0x55, 0x55, 0x55 };
			byte[] rx;
			_sw.sendPacket(tx, out rx);

			transitions += (UInt16)(256 * rx[5] + rx[4]);
			if (rx[3] == 0)
			{
				return (0);
			}
			else
			{
				return (UInt16)(256 * rx[7] + rx[6]);
			}
		}

		/// <summary>
		/// Returns the number of milliseconds that the debounced input has continuously been in the false state.
		/// </summary>
		/// <returns>
		/// The duration in milliseconds, saturating at 65535. Returns 0 if the debounced input is currently true.
		/// </returns>
		/// <remarks>
		/// The duration begins counting after the debounce interval has completed and the reported state changes,
		/// not when the physical input first changes. This call also accumulates firmware transition counts into
		/// the inherited <c>transitions</c> member.
		/// </remarks>
public 	override	UInt16  readDurationInFalseState_mS()
		{

			byte[] tx = { 201, _pin, 10, 0, 0x55, 0x55, 0x55, 0x55 };
			byte[] rx;
			_sw.sendPacket(tx, out rx);

			transitions += (UInt16)(256 * rx[5] + rx[4]);

			if (rx[3] == 1)
			{
				return (0);
			}
			else
			{
				return (UInt16)(256 * rx[7] + rx[6]);
			}
		}

		/// <summary>
		/// Reads the current debounced input state and the number of debounced transitions reported by the firmware.
		/// </summary>
		/// <param name="resetTransitions">
		/// <see langword="true"/> to reset the firmware transition count after reading it;
		/// otherwise <see langword="false"/>.
		/// </param>
		/// <returns>
		/// <see langword="true"/> if the current debounced state is true; otherwise <see langword="false"/>.
		/// </returns>
		/// <remarks>
		/// The returned firmware transition count is stored in the inherited <c>transitions</c> member.
		/// </remarks>
		public override bool readTransitionsState(bool resetTransitions = true)
		{
			byte[] tx = { 201, _pin, 10,resetTransitions?(byte)1:(byte)0, 0x55, 0x55, 0x55, 0x55 };
			byte[] rx;
			_sw.sendPacket(tx, out rx);
			transitions = ((ushort)(256 * rx[5] + rx[4]));
			return (rx[3] > 0);
		}

		/// <summary>
		/// Configures the maximum period used to recognize a double click.
		/// </summary>
		/// <param name="doubleClickPeriod_mS">The double-click timing period in milliseconds.</param>
		/// <returns>The result returned by <see cref="SerialWombatChip.sendPacket(byte[])"/>.</returns>
		/// <remarks>
		/// A double click is recognized when two releases occur within this period and no third press occurs
		/// during the following period. The firmware waits for the following period to expire before incrementing
		/// the double-click count. Setting the period to 0 disables double-click detection. Calling this method
		/// also clears any double-click sequence currently in progress.
		/// </remarks>
		public Int16 setDoubleClickPeriod(UInt16 doubleClickPeriod_mS)
		{
			byte[] tx = { 202, _pin, 10, (byte)(doubleClickPeriod_mS & 0xFF), (byte)((doubleClickPeriod_mS >> 8) & 0xFF), 0x55, 0x55, 0x55 };
			return _sw.sendPacket(tx);
		}

		/// <summary>
		/// Configures another Serial Wombat pin to receive public-data values when button events occur.
		/// </summary>
		/// <param name="outputPin">
		/// The Serial Wombat pin whose public data buffer will be written. Use 255 to disable this feature.
		/// </param>
		/// <param name="transitionOutputValue">The value written whenever a debounced transition occurs.</param>
		/// <param name="doubleClickOutputValue">The value written when a double click is recognized.</param>
		/// <returns>The result returned by <see cref="SerialWombatChip.sendPacket(byte[])"/>.</returns>
		/// <remarks>
		/// The output pin's public data buffer is written with <paramref name="transitionOutputValue"/> whenever
		/// a debounced transition occurs. If a double click is subsequently recognized, it is written with
		/// <paramref name="doubleClickOutputValue"/>.
		/// </remarks>
		public Int16 setOutputPin(byte outputPin, UInt16 transitionOutputValue, UInt16 doubleClickOutputValue)
		{
			byte[] tx = { 203, _pin, 10, outputPin,
				(byte)(transitionOutputValue & 0xFF), (byte)((transitionOutputValue >> 8) & 0xFF),
				(byte)(doubleClickOutputValue & 0xFF), (byte)((doubleClickOutputValue >> 8) & 0xFF) };
			return _sw.sendPacket(tx);
		}

		/// <summary>
		/// Reads the number of double clicks detected by the firmware.
		/// </summary>
		/// <param name="resetDoubleClickCount">
		/// <see langword="true"/> to reset the firmware double-click count after reading it;
		/// otherwise <see langword="false"/>.
		/// </param>
		/// <returns>The number of double clicks currently accumulated by the firmware.</returns>
		public UInt16 readDoubleClickCount(bool resetDoubleClickCount = true)
		{
			byte[] tx = { 204, _pin, 10, resetDoubleClickCount ? (byte)1 : (byte)0, 0x55, 0x55, 0x55, 0x55 };
			byte[] rx;
			_sw.sendPacket(tx, out rx);
			return (UInt16)(256 * rx[4] + rx[3]);
		}

		/// <summary>
		/// Enables or disables toggle-switch simulation in the pin's public data.
		/// </summary>
		/// <param name="enabled">
		/// <see langword="true"/> to enable toggle simulation; <see langword="false"/> to use the normal debounced output.
		/// </param>
		/// <param name="transitionCount">The value loaded into the firmware transition counter.</param>
		/// <returns>The result returned by <see cref="SerialWombatChip.sendPacket(byte[])"/>.</returns>
		/// <remarks>
		/// When enabled, the public data output toggles between 0 and 65535 after each complete debounced
		/// press/release cycle. This command also sets the firmware transition counter. A
		/// <paramref name="transitionCount"/> of 0 starts the toggle output low; a value of 2 starts it high.
		/// </remarks>
		public Int16 setToggleSimulation(bool enabled, UInt16 transitionCount = 0)
		{
			byte[] tx = { 205, _pin, 10, enabled ? (byte)1 : (byte)0,
				(byte)(transitionCount & 0xFF), (byte)((transitionCount >> 8) & 0xFF), 0x55, 0x55 };
			return _sw.sendPacket(tx);
		}
	}
}
