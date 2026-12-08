namespace Game.Core
{
    // O save não pode sumir numa queda no meio da gravação (achado no SF-01): grava num arquivo ao lado e só troca
    // pelo save quando o texto inteiro já está no disco.
    public static class AtomicFile
    {
        public static void Write(string path, string text)
        {
            string temporary = path + ".tmp";
            System.IO.File.WriteAllText(temporary, text);
            if (System.IO.File.Exists(path))
                System.IO.File.Replace(temporary, path, null);
            else
                System.IO.File.Move(temporary, path);
        }
    }
}
