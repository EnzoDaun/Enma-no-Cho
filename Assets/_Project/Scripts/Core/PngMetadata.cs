using System;
using System.Collections.Generic;
using System.Text;

namespace Game.Core
{
    // A barreira de metadados das imagens: lê os blocos de um PNG e diz quais trazem procedência embutida (C2PA, JUMBF)
    // ou o nome do programa que gravou a imagem. Arquivo que não dá para ler até o IEND também entra na
    // lista, sem exceção: a barreira não aprova o que não conseguiu ler.
    public static class PngMetadata
    {
        static readonly byte[] Signature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        // As palavras-chave de texto que guardam o programa ou o aparelho que gravou a imagem: Software e
        // Source pela especificação do PNG, Comment porque o GIMP grava "Created with GIMP" nela, e o XMP
        // porque traz o xmp:CreatorTool. Sem diferenciar maiúsculas: quem grava nem sempre segue a regra.
        static readonly HashSet<string> ProgramKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Software", "Source", "Comment", "XML:com.adobe.xmp",
        };

        public static IReadOnlyList<string> Forbidden(byte[] png)
        {
            var found = new List<string>();
            if (!StartsWithSignature(png))
            {
                found.Add("não é PNG");
                return found;
            }

            // Cada bloco: 4 bytes de tamanho, 4 de tipo, os dados e 4 de CRC.
            int at = Signature.Length;
            while (true)
            {
                long room = png.Length - at - 12;
                if (room < 0 || ReadLength(png, at) > room)
                {
                    found.Add("PNG cortado");
                    return found;
                }

                int length = (int)ReadLength(png, at);
                string type = Encoding.ASCII.GetString(png, at + 4, 4);
                if (type == "IEND")
                    return found;
                if (type == "caBX")
                    found.Add("caBX (C2PA)");
                else if (type == "jumb")
                    found.Add("jumb (JUMBF)");
                else if (type == "tEXt" || type == "zTXt" || type == "iTXt")
                {
                    string keyword = Keyword(png, at + 8, length);
                    if (ProgramKeywords.Contains(keyword))
                        found.Add(type + " " + keyword);
                }

                at += 12 + length;
            }
        }

        static bool StartsWithSignature(byte[] png)
        {
            if (png.Length < Signature.Length)
                return false;
            for (int i = 0; i < Signature.Length; i++)
                if (png[i] != Signature[i])
                    return false;
            return true;
        }

        static long ReadLength(byte[] png, int at) =>
            (long)png[at] << 24 | (long)png[at + 1] << 16 | (long)png[at + 2] << 8 | png[at + 3];

        // A palavra-chave vai até o primeiro zero dos dados; ela é Latin-1, que casa byte a byte com o char.
        static string Keyword(byte[] png, int start, int length)
        {
            var keyword = new StringBuilder();
            for (int i = start; i < start + length && png[i] != 0; i++)
                keyword.Append((char)png[i]);
            return keyword.ToString();
        }
    }
}
