using System;
using System.IO;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Collections.Immutable;

class Prov : ISignatureTypeProvider<string, object>
{
    public string GetArrayType(string elementType, ArrayShape shape) => elementType + "[]";
    public string GetByReferenceType(string elementType) => elementType + "&";
    public string GetFunctionPointerType(MethodSignature<string> signature) => "fnptr";
    public string GetGenericInstantiation(string genericType, ImmutableArray<string> typeArguments) => genericType + "<" + string.Join(",", typeArguments) + ">";
    public string GetGenericMethodParameter(object genericContext, int index) => "!!" + index;
    public string GetGenericTypeParameter(object genericContext, int index) => "!" + index;
    public string GetModifiedType(string modifier, string unmodifiedType, bool isRequired) => unmodifiedType;
    public string GetPinnedType(string elementType) => elementType;
    public string GetPointerType(string elementType) => elementType + "*";
    public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();
    public string GetSZArrayType(string elementType) => elementType + "[]";
    public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
    {
        var t = reader.GetTypeDefinition(handle);
        return reader.GetString(t.Namespace) + "." + reader.GetString(t.Name);
    }
    public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
    {
        var t = reader.GetTypeReference(handle);
        return reader.GetString(t.Namespace) + "." + reader.GetString(t.Name);
    }
    public string GetTypeFromSpecification(MetadataReader reader, object genericContext, TypeSpecificationHandle handle, byte rawTypeKind) => "typespec";
}

class RefAudit2
{
    static void Main(string[] args)
    {
        var scopes = new System.Collections.Generic.HashSet<string> { "BmFont", "SkiaSharp", "TextCopy", "System.Data.HashFunction.Interfaces", "System.Data.HashFunction.xxHash", "GalaxyCSharp" };
        foreach (var path in args)
        {
            Console.WriteLine("==== " + path);
            using var fs = File.OpenRead(path);
            using var pe = new PEReader(fs);
            var md = pe.GetMetadataReader();
            var dec = new SignatureDecoder<string, object>(new Prov(), md, null);
            foreach (var h in md.TypeReferences)
            {
                var t = md.GetTypeReference(h);
                var scope = t.ResolutionScope.Kind == HandleKind.AssemblyReference
                    ? md.GetString(md.GetAssemblyReference((AssemblyReferenceHandle)t.ResolutionScope).Name)
                    : "?";
                string parent = "";
                if (t.ResolutionScope.Kind == HandleKind.TypeReference)
                {
                    var pt = md.GetTypeReference((TypeReferenceHandle)t.ResolutionScope);
                    parent = " parent=" + md.GetString(pt.Namespace) + "." + md.GetString(pt.Name);
                }
                Console.WriteLine("TYPEREF kind=" + t.ResolutionScope.Kind + " scope=" + scope + parent + " " + md.GetString(t.Namespace) + "." + md.GetString(t.Name));
            }
            foreach (var h in md.MemberReferences)
            {
                var m = md.GetMemberReference(h);
                if (m.Parent.Kind != HandleKind.TypeReference) continue;
                var t = md.GetTypeReference((TypeReferenceHandle)m.Parent);
                var scope = t.ResolutionScope.Kind == HandleKind.AssemblyReference
                    ? md.GetString(md.GetAssemblyReference((AssemblyReferenceHandle)t.ResolutionScope).Name)
                    : "?";
                if (!scopes.Contains(scope)) continue;
                var tname = md.GetString(t.Namespace) + "." + md.GetString(t.Name);
                string sig;
                try
                {
                    if (m.GetKind() == MemberReferenceKind.Method)
                    {
                        var br = md.GetBlobReader(m.Signature);
                        var s = dec.DecodeMethodSignature(ref br);
                        sig = s.ReturnType + " (" + string.Join(", ", s.ParameterTypes) + ")" + (s.Header.IsInstance ? " instance" : " static");
                    }
                    else if (m.GetKind() == MemberReferenceKind.Field)
                    {
                        var br = md.GetBlobReader(m.Signature);
                        sig = "field " + dec.DecodeFieldSignature(ref br);
                    }
                    else sig = m.GetKind().ToString();
                }
                catch (Exception e) { sig = "ERR " + e.GetType().Name; }
                Console.WriteLine(scope + " :: " + tname + "::" + md.GetString(m.Name) + " => " + sig);
            }
        }
    }
}
