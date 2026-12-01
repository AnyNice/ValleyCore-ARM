using System;
using System.IO;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Collections.Generic;

class RefAudit
{
    static void Main(string[] args)
    {
        foreach (var path in args)
        {
            Console.WriteLine("==== " + path);
            using var fs = File.OpenRead(path);
            using var pe = new PEReader(fs);
            var md = pe.GetMetadataReader();
            var refs = new Dictionary<string, string>();
            foreach (var h in md.AssemblyReferences)
            {
                var r = md.GetAssemblyReference(h);
                refs[md.GetString(r.Name)] = r.Version.ToString();
            }
            foreach (var kv in refs)
                Console.WriteLine("REF " + kv.Key + " " + kv.Value);
            // member refs scoped to BmFont
            foreach (var h in md.MemberReferences)
            {
                var m = md.GetMemberReference(h);
                if (m.Parent.Kind != HandleKind.TypeReference) continue;
                var t = md.GetTypeReference((TypeReferenceHandle)m.Parent);
                var scope = t.ResolutionScope.Kind == HandleKind.AssemblyReference
                    ? md.GetString(md.GetAssemblyReference((AssemblyReferenceHandle)t.ResolutionScope).Name)
                    : "?";
                if (scope != "BmFont") continue;
                var tname = md.GetString(t.Namespace) + "." + md.GetString(t.Name);
                Console.WriteLine("BMFONT-MEMBER " + tname + "::" + md.GetString(m.Name));
            }
            foreach (var h in md.TypeReferences)
            {
                var t = md.GetTypeReference(h);
                var scope = t.ResolutionScope.Kind == HandleKind.AssemblyReference
                    ? md.GetString(md.GetAssemblyReference((AssemblyReferenceHandle)t.ResolutionScope).Name)
                    : "?";
                if (scope == "BmFont")
                    Console.WriteLine("BMFONT-TYPE " + md.GetString(t.Namespace) + "." + md.GetString(t.Name));
            }
        }
    }
}
