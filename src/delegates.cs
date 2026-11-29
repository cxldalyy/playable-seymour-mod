// SPDX-License-Identifier: MIT

namespace Fahrenheit.Mods.Seymour;

public unsafe partial class SeymourModule : FhModule {
    // Delegates that aren't currently upstreamed to Fahrenheit

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_graphicDrawUIElement(graphicDrawUIAbmapElement_param1* param_1, byte* param_2, int param_3, int param_4, int param_5);
    public static FhCallHandle<d_graphicDrawUIElement> graphicDrawUIElement
        => new ( new FhCallLocation("FFX.exe", 0x23EEE0) );
    [StructLayout(LayoutKind.Sequential)]
    public struct graphicDrawUIAbmapElement_param1 {
        public InlineArray4<float> floats0;
        public InlineArray4<int  > ints0;
        public InlineArray4<float> floats1;
        public InlineArray4<int  > ints1;
        public InlineArray4<float> floats2;
        public InlineArray4<int  > ints2;
        public InlineArray4<float> floats3;
        public InlineArray4<int  > ints3;
    }


    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void* d_TkMn2GetExcelData(int req_elem_idx, ExcelDataFile* excel_data_ptr);
    public static FhCallHandle<d_TkMn2GetExcelData> TkMn2GetExcelData
        => new ( new FhCallLocation("FFX.exe", 0x4C1AF0) );
    [StructLayout(LayoutKind.Sequential)]
    public struct ExcelDataFile {
        public ushort chunk_count;
        private byte __0x02;
        private byte __0x03;
        private byte __0x04;
        private byte __0x05;
        private byte __0x06;
        private byte __0x07;
        public ExcelHeader chunk_headers;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct ExcelHeader {
        public ushort first_idx;
        public ushort last_idx;
        public ushort element_size;
        public ushort data_length;
        public nint   data_start;

        public readonly int length => last_idx + 1 - first_idx;
    }


    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate SphereGridPlyParam* d_FUN_003987f0(int chr_id);
    public static FhCallHandle<d_FUN_003987f0> FUN_003987f0
        => new ( new FhCallLocation("FFX.exe", 0x3987F0) );
    [StructLayout(LayoutKind.Sequential, Size = 0x1C)]
    public struct SphereGridPlyParam {
        public uint hp; // in multiples of 50
        public uint mp; // in multiples of 5
        public byte strength;
        public byte defense;
        public byte magic;
        public byte magic_defense;
        public byte agility;
        public byte luck;
        public byte evasion;
        public byte accuracy;
        public AbilityMap abmap;
    }
}