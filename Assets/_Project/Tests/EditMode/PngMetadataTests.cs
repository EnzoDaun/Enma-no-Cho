using System.Collections.Generic;
using System.Linq;
using System.Text;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class PngMetadataTests
    {
        static readonly byte[] Signature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        // 1x1 RGBA de 8 bits.
        static readonly byte[] Header = { 0, 0, 0, 1, 0, 0, 0, 1, 8, 6, 0, 0, 0 };

        // zlib de 5 bytes zerados: o filtro da linha e o pixel transparente.
        static readonly byte[] Pixels = { 0x78, 0x9C, 0x63, 0x00, 0x01, 0x00, 0x00, 0x05, 0x00, 0x01 };

        static byte[] Ascii(string text) => Encoding.ASCII.GetBytes(text);

        static byte[] BigEndian(uint value) => new[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value };

        // O CRC-32 do PNG (o mesmo do zip), bit a bit: lento, mas são poucos bytes.
        static uint Crc32(byte[] bytes)
        {
            uint crc = 0xFFFFFFFF;
            foreach (byte b in bytes)
            {
                crc ^= b;
                for (int k = 0; k < 8; k++)
                    crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
            }
            return ~crc;
        }

        // Um bloco: tamanho, tipo, dados e o CRC do tipo com os dados.
        static byte[] Chunk(string type, params byte[] data)
        {
            byte[] typeAndData = Ascii(type).Concat(data).ToArray();
            return BigEndian((uint)data.Length).Concat(typeAndData).Concat(BigEndian(Crc32(typeAndData))).ToArray();
        }

        // Um PNG válido de 1 pixel, com os blocos extras depois do IDAT: a leitura tem de ir até o IEND.
        static byte[] Png(params byte[][] extras)
        {
            var parts = new List<byte[]> { Signature, Chunk("IHDR", Header), Chunk("IDAT", Pixels) };
            parts.AddRange(extras);
            parts.Add(Chunk("IEND"));
            return parts.SelectMany(p => p).ToArray();
        }

        // tEXt: palavra-chave, um zero e o texto.
        static byte[] Text(string keyword, string text) => Chunk("tEXt", Ascii(keyword + "\0" + text));

        [Test]
        public void CleanPng_HasNothingForbidden()
        {
            CollectionAssert.AreEqual(new byte[] { 0xAE, 0x42, 0x60, 0x82 }, Chunk("IEND").Skip(8).ToArray(),
                "o CRC montado no teste é o mesmo do IEND de todo PNG");
            CollectionAssert.IsEmpty(PngMetadata.Forbidden(Png()), "só IHDR, IDAT e IEND");
        }

        [Test]
        public void C2paBlock_IsForbidden()
        {
            CollectionAssert.AreEqual(new[] { "caBX (C2PA)" }, PngMetadata.Forbidden(Png(Chunk("caBX", Ascii("c2pa")))));
        }

        [Test]
        public void JumbfBlock_IsForbidden()
        {
            CollectionAssert.AreEqual(new[] { "jumb (JUMBF)" }, PngMetadata.Forbidden(Png(Chunk("jumb", Ascii("jumd")))));
        }

        [TestCase("Software")]
        [TestCase("Source")]
        [TestCase("Comment")]
        [TestCase("XML:com.adobe.xmp")]
        [TestCase("SOFTWARE")]
        public void TextWithTheProgram_IsForbidden(string keyword)
        {
            CollectionAssert.AreEqual(new[] { "tEXt " + keyword }, PngMetadata.Forbidden(Png(Text(keyword, "Created with GIMP"))));
        }

        [Test]
        public void CompressedTextWithTheProgram_IsForbidden()
        {
            // zTXt: palavra-chave, um zero, o método de compressão (0) e o texto comprimido.
            byte[] data = Ascii("Software\0").Concat(new byte[] { 0 }).Concat(Pixels).ToArray();
            CollectionAssert.AreEqual(new[] { "zTXt Software" }, PngMetadata.Forbidden(Png(Chunk("zTXt", data))));
        }

        [Test]
        public void InternationalTextWithTheProgram_IsForbidden()
        {
            // iTXt: palavra-chave, zero, sem compressão (0 e 0), idioma, zero, palavra traduzida, zero e o texto.
            byte[] data = Ascii("XML:com.adobe.xmp\0").Concat(new byte[] { 0, 0 }).Concat(Ascii("\0\0<xmp:CreatorTool>")).ToArray();
            CollectionAssert.AreEqual(new[] { "iTXt XML:com.adobe.xmp" }, PngMetadata.Forbidden(Png(Chunk("iTXt", data))));
        }

        [Test]
        public void TextWithoutTheProgram_IsAllowed()
        {
            CollectionAssert.IsEmpty(PngMetadata.Forbidden(Png(Text("Title", "Ninja"), Chunk("sRGB", 0))),
                "título e perfil de cor não dizem o programa");
        }

        [Test]
        public void EveryForbiddenBlock_IsListedInOrder()
        {
            var png = Png(Chunk("caBX", Ascii("c2pa")), Text("Software", "x"), Chunk("jumb", Ascii("jumd")));
            CollectionAssert.AreEqual(new[] { "caBX (C2PA)", "tEXt Software", "jumb (JUMBF)" }, PngMetadata.Forbidden(png));
        }

        [Test]
        public void NotAPng_IsReportedWithoutThrowing()
        {
            CollectionAssert.AreEqual(new[] { "não é PNG" }, PngMetadata.Forbidden(new byte[0]), "arquivo vazio");
            CollectionAssert.AreEqual(new[] { "não é PNG" }, PngMetadata.Forbidden(Ascii("GIF89a, outro formato")), "outro formato");
        }

        [Test]
        public void CutPng_IsReportedWithoutThrowing()
        {
            byte[] whole = Png(Text("Title", "Ninja"));
            byte[] withoutEnd = whole.Take(whole.Length - 12).ToArray();
            CollectionAssert.AreEqual(new[] { "PNG cortado" }, PngMetadata.Forbidden(whole.Take(whole.Length - 20).ToArray()), "cortado no meio de um bloco");
            CollectionAssert.AreEqual(new[] { "PNG cortado" }, PngMetadata.Forbidden(withoutEnd), "sem o IEND");
            CollectionAssert.AreEqual(new[] { "PNG cortado" }, PngMetadata.Forbidden(Signature.Concat(new byte[] { 0, 0, 0 }).ToArray()), "só a assinatura e um pedaço");
        }
    }
}
