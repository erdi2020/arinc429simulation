namespace Core.Models
{
    public class ArincWord
    {
        public byte Label { get; set; }      // Bits 1–8
        public byte SDI { get; set; }        // Bits 9–10
        public int Data { get; set; }        // Bits 11–29
        public byte SSM { get; set; }        // Bits 30–31
        public bool Parity { get; set; }     // Bit 32

        public override string ToString()
        {
            return $"Label: {Label:X2}, SDI: {SDI}, Data: {Data}, SSM: {SSM}, Parity: {Parity}";
        }
    }
}