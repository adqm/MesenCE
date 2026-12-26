using Mesen.Interop;

namespace Mesen.Debugger.Integration
{
	public class GbDbgImporter : DbgImporter
	{
		public GbDbgImporter(RomFormat romFormat) : base(CpuType.Gameboy, romFormat, new() { MemoryType.GbPrgRom, MemoryType.GbWorkRam, MemoryType.GbCartRam, MemoryType.GbHighRam })
		{
		}

		protected override CdlFlags GetOpFlags(byte opCode, int opSize)
		{
			return CdlFlags.None;
		}

        // see https://www.cpcwiki.eu/index.php/GBZ80
		protected override bool IsBranchInstruction(byte opCode)
		{
			return opCode == 0b00011000// jr
                || opCode == 0b11000011 // jp
                || (opCode & 0b11100111) == 0b00100000 // jr nz/z/nc/c
                || (opCode & 0b11100111) == 0b11000010 // jp nz/z/nc/c
                || IsJumpToSubroutine(opCode);
		}

		protected override bool IsJumpToSubroutine(byte opCode)
		{
			return opCode == 0b11001101 // call
                || (opCode & 0b11100111) == 0b11000100 // call nz/z/nc/c
                || (opCode & 0b11000111) == 0b11000111; // rst
		}
	}
}
